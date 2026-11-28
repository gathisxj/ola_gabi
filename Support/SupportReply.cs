using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ola_gabi.Support;

internal static class SupportReply
{
    public static IReadOnlyList<string> Examples { get; } =
        Array.AsReadOnly(new[] { "Sinto ansiedade", "Estou triste", "Sinto solidão" });

    private const string Work = "Estou tendo um momento difícil no trabalho.";
    private const string PublicFacingWork = "No trabalho, o que mais pesa para mim é lidar com o público.";
    private const string PublicInteraction = "Tenho dificuldade em lidar com o público.";
    private const string Mistreatment = "Sinto que algumas pessoas me tratam mal.";
    private const string Stress = "Sinto que estou lidando com muita pressão.";
    private const string General = "Estou passando por um momento difícil e gostaria de apoio.";

    public static bool IsGeminiPrompt(string message) =>
        Examples.Contains(message, StringComparer.Ordinal) || message is Work or PublicFacingWork or PublicInteraction or Mistreatment or Stress or General;

    public static string GeminiPromptFor(string message, string? previousTopic)
    {
        var text = Normalize(message);

        if (Matches(text, "me trata mal", "me tratam mal", "me tratou mal", "humilhado", "humilhada", "bullying", "treat me badly", "mistreat", "me tratan mal", "me trata mal", "humillan"))
            return Mistreatment;

        if (Matches(text, "lidar com o publico", "atender o publico", "atender clientes", "atendimento ao cliente", "atendimento ao publico", "clientes", "dealing with the public", "dealing with customers", "customers", "customer service", "tratar con el publico", "atender al publico"))
            return previousTopic is Work or PublicFacingWork || Matches(text, "trabalho", "emprego", "servico", "work", "trabajo")
                ? PublicFacingWork
                : PublicInteraction;

        if (Matches(text, "trabalho", "emprego", "chefe", "colegas de trabalho", "servico", "work", "job", "boss", "coworkers", "trabajo", "empleo", "jefe"))
            return Work;

        if (Matches(text, "ansiedade", "ansioso", "ansiosa", "panico", "nervoso", "nervosa", "anxious", "anxiety", "panic", "nervous", "ansiedad", "ansioso", "ansiosa"))
            return Examples[0];

        if (Matches(text, "triste", "tristeza", "desanimado", "desanimada", "choro", "chorar", "sad", "sadness", "crying", "llorar", "llorando"))
            return Examples[1];

        if (Matches(text, "solidao", "sozinho", "sozinha", "isolado", "isolada", "lonely", "loneliness", "alone", "soledad", "solo", "sola"))
            return Examples[2];

        if (Matches(text, "estresse", "estressado", "estressada", "sobrecarga", "sobrecarregado", "sobrecarregada", "cansado", "cansada", "stress", "stressed", "overwhelmed", "tired", "estres", "estresado", "estresada", "agobiado", "agobiada"))
            return Stress;

        return previousTopic ?? General;
    }

    public const string Crisis = "Sinto muito que isso esteja tão difícil. Se você corre risco de se machucar agora ou já se machucou, ligue para o SAMU pelo botão em Ajuda imediata. Se puder, chame alguém de confiança para ficar com você. O CVV também está disponível para apoio emocional.";

    private static string Normalize(string message)
    {
        var normalized = string.Concat(message.ToLowerInvariant().Normalize(NormalizationForm.FormD)
            .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark));
        return " " + Regex.Replace(normalized, @"[^\p{L}\p{N}]+", " ").Trim() + " ";
    }

    public static bool MentionsCrisis(string message) =>
        Matches(Normalize(message), "suicidio", "suicidar", "me matar", "me mato", "tirar minha vida",
            "acabar com minha vida", "quero morrer", "vou morrer", "nao quero viver", "nao quero mais viver",
            "me machucar", "me machuquei", "automutilacao", "me cortar", "me cortei", "tomar todos os remedios",
            "quero sumir", "morrer", "suicida", "acabar com tudo", "dar fim a minha vida",
            "suicide", "suicidal", "self harm", "kill myself", "end my life", "take my life", "hurt myself",
            "want to die", "don t want to live", "don t want to be alive", "cut myself",
            "suicidarme", "matarme", "quitarme la vida", "acabar con mi vida", "quiero morir",
            "no quiero vivir", "hacerme dano", "me hice dano", "autolesion", "cortarme");

    public static string For(string message, string language)
    {
        var text = Normalize(message);

        if (language is "en" or "es")
        {
            var localizedTopic = GeminiPromptFor(message, null);
            var key = localizedTopic switch
            {
                PublicFacingWork or PublicInteraction => "PublicReply",
                Work => "WorkReply",
                Stress => "StressReply",
                _ when localizedTopic == Examples[0] => "AnxietyReply",
                _ when localizedTopic == Examples[1] => "SadnessReply",
                _ when localizedTopic == Examples[2] => "LonelinessReply",
                _ => "GeneralReply"
            };
            return ChatStrings.Get(language, key);
        }

        if (text is " oi " or " ola " or " bom dia " or " boa tarde " or " boa noite ")
            return "Oi! Como você está hoje?";

        var topic = GeminiPromptFor(message, null);
        if (topic is PublicFacingWork or PublicInteraction)
            return "O que mais desgasta você ao lidar com o público?";

        if (topic == Work)
            return "Em que momento do trabalho você sente mais pressão?";

        if (Matches(text, "ansiedade", "ansioso", "ansiosa", "panico", "nervoso", "nervosa", "anxious", "anxiety", "panic", "nervous", "ansiedad", "ansioso", "ansiosa"))
            return "Se for confortável, apoie os pés no chão. O que disparou a ansiedade?";

        if (Matches(text, "triste", "tristeza", "desanimado", "desanimada", "choro", "chorar", "sad", "sadness", "crying", "llorar", "llorando"))
            return "O que deixou seu dia mais pesado?";

        if (Matches(text, "solidao", "sozinho", "sozinha", "isolado", "isolada", "lonely", "loneliness", "alone", "soledad", "solo", "sola"))
            return "Tem alguém de confiança a quem você gostaria de escrever hoje?";

        if (Matches(text, "estresse", "estressado", "estressada", "sobrecarga", "sobrecarregado", "sobrecarregada", "cansado", "cansada", "stress", "stressed", "overwhelmed", "tired", "estres", "estresado", "estresada", "agobiado", "agobiada"))
            return "Entre as coisas que estão pesando, o que pode esperar?";

        return "O que mais pesou para você hoje?";
    }

    private static bool Matches(string text, params string[] phrases) =>
        phrases.Any(phrase => text.Contains($" {phrase} ", StringComparison.Ordinal));
}
