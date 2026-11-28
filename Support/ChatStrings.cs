namespace ola_gabi.Support;

internal static class ChatStrings
{
    public static string Get(string language, string key)
    {
        var (portuguese, english, spanish) = key switch
        {
            "Title" => ("Olá, Gabi | Apoio emocional", "Olá, Gabi | Emotional support", "Olá, Gabi | Apoyo emocional"),
            "Language" => ("Idioma", "Language", "Idioma"),
            "DarkMode" => ("Modo escuro", "Dark mode", "Modo oscuro"),
            "Urgent" => ("Ajuda imediata", "Immediate help", "Ayuda inmediata"),
            "Eyebrow" => ("APOIO EMOCIONAL", "EMOTIONAL SUPPORT", "APOYO EMOCIONAL"),
            "Headline" => ("Como você está se sentindo hoje?", "How are you feeling today?", "¿Cómo te sientes hoy?"),
            "Intro" => ("Use a conversa para colocar em palavras o que sente e pensar em um próximo passo.", "Use this chat to put your feelings into words and think about a next step.", "Usa el chat para poner en palabras lo que sientes y pensar en un próximo paso."),
            "Help" => ("Precisa de ajuda agora?", "Need help now?", "¿Necesitas ayuda ahora?"),
            "Emergency" => ("No Brasil, chame o SAMU se houver risco imediato. Em outro país, ligue para o serviço de emergência local.", "In Brazil, call SAMU if there is immediate danger. Elsewhere, call your local emergency service.", "En Brasil, llama al SAMU si hay peligro inmediato. En otro país, llama al servicio de emergencias local."),
            "Cvv" => ("No Brasil, o CVV oferece apoio emocional gratuito 24 horas por dia.", "In Brazil, CVV provides free emotional support around the clock.", "En Brasil, el CVV ofrece apoyo emocional gratuito las 24 horas."),
            "Chat" => ("Conversa com Gabi", "Chat with Gabi", "Conversación con Gabi"),
            "Gemini" => ("Gemini ativado", "Gemini enabled", "Gemini activado"),
            "Guided" => ("Respostas guiadas", "Guided replies", "Respuestas guiadas"),
            "Clear" => ("Limpar", "Clear", "Borrar"),
            "Messages" => ("Mensagens", "Messages", "Mensajes"),
            "Welcome" => ("Oi, eu sou a Gabi. Podemos ir no seu ritmo. O que está pesando para você hoje?", "Hi, I’m Gabi. We can go at your pace. What’s weighing on you today?", "Hola, soy Gabi. Podemos ir a tu ritmo. ¿Qué te preocupa hoy?"),
            "You" => ("Você", "You", "Tú"),
            "Privacy" => ("O texto original fica nesta aba. O Gemini responde com base no tema da conversa.", "Your words stay in this tab. Gemini replies based on the topic of the conversation.", "Tu texto original permanece en esta pestaña. Gemini responde según el tema de la conversación."),
            "Thinking" => ("Gabi está preparando uma resposta…", "Gabi is preparing a reply…", "Gabi está preparando una respuesta…"),
            "Topics" => ("Sugestões de assunto", "Suggested topics", "Temas sugeridos"),
            "Message" => ("Sua mensagem", "Your message", "Tu mensaje"),
            "Placeholder" => ("Escreva como se sente…", "Write how you feel…", "Escribe cómo te sientes…"),
            "Send" => ("Enviar", "Send", "Enviar"),
            "Footer" => ("O histórico fica nesta aba. Para acompanhamento psicológico, procure um profissional.", "The chat history stays in this tab. For mental health care, reach out to a qualified professional.", "El historial permanece en esta pestaña. Para recibir atención psicológica, consulta a un profesional."),
            "Repeat" => ("Podemos ir devagar. Conte só o que se sentir à vontade para dividir.", "We can take it slowly. Share only what you feel comfortable sharing.", "Podemos ir despacio. Comparte solo lo que te sientas a gusto contando."),
            "Timeout" => ("O Gemini demorou demais. Esta resposta foi guiada. O chat tentará novamente na próxima mensagem.", "Gemini took too long. This was a guided reply. The chat will try again on your next message.", "Gemini tardó demasiado. Esta fue una respuesta guiada. El chat volverá a intentarlo con tu próximo mensaje."),
            "Error" => ("O Gemini falhou nesta mensagem. Esta resposta foi guiada. O chat tentará novamente na próxima mensagem.", "Gemini couldn’t answer this message. This was a guided reply. The chat will try again on your next message.", "Gemini no pudo responder este mensaje. Esta fue una respuesta guiada. El chat volverá a intentarlo con tu próximo mensaje."),
            "Crisis" => ("Se você corre risco de se machucar ou já se machucou, procure ajuda de emergência agora. Se puder, peça a alguém de confiança para ficar com você. Veja os contatos na seção de ajuda imediata.", "If you might hurt yourself or already have, contact emergency services now. If you can, ask someone you trust to stay with you. See Immediate help for contact information.", "Si corres riesgo de hacerte daño o ya te has hecho daño, llama a emergencias ahora. Si puedes, pide a alguien de confianza que se quede contigo. Consulta Ayuda inmediata para ver los contactos."),
            "Anxiety" => ("Sinto ansiedade", "I feel anxious", "Siento ansiedad"),
            "Sadness" => ("Estou triste", "I feel sad", "Estoy triste"),
            "Loneliness" => ("Sinto solidão", "I feel lonely", "Me siento solo"),
            "AnxietyReply" => ("O que intensificou a ansiedade?", "What made the anxiety stronger?", "¿Qué hizo que aumentara la ansiedad?"),
            "SadnessReply" => ("O que deixou seu dia mais pesado?", "What made today feel harder?", "¿Qué hizo que tu día fuera más difícil?"),
            "LonelinessReply" => ("Tem alguém de confiança a quem você gostaria de escrever hoje?", "Is there someone you trust you’d like to message today?", "¿Hay alguien de confianza a quien te gustaría escribir hoy?"),
            "WorkReply" => ("Em que momento do trabalho você sente mais pressão?", "When do you feel the most pressure at work?", "¿En qué momento sientes más presión en el trabajo?"),
            "PublicReply" => ("O que mais desgasta você ao lidar com o público?", "What feels hardest about dealing with the public?", "¿Qué te cuesta más al tratar con el público?"),
            "StressReply" => ("Entre as coisas que estão pesando, o que pode esperar?", "Of the things weighing on you, what can wait?", "De todo lo que te preocupa, ¿qué puede esperar?"),
            "GeneralReply" => ("O que mais pesou para você hoje?", "What weighed on you most today?", "¿Qué te pesó más hoy?"),
            _ => throw new ArgumentOutOfRangeException(nameof(key))
        };

        return language switch
        {
            "en" => english,
            "es" => spanish,
            _ => portuguese
        };
    }
}
