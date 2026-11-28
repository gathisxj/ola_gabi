# Olá, Gabi

Chat web de apoio emocional em português, escrito em C# com Blazor WebAssembly e .NET 10. As respostas automáticas seguem regras para alguns temas, como ansiedade, tristeza, solidão e estresse. O histórico fica na memória da aba e é descartado ao recarregar. A interface oferece acesso direto a serviços de ajuda no Brasil. [SAMU](https://www.gov.br/saude/pt-br/composicao/saes/samu-192/samu-192)

## Executar no Visual Studio Code

1. Instale o SDK .NET 10 e abra esta pasta no Visual Studio Code.
2. No terminal integrado, execute `dotnet run`.
3. Abra o endereço local exibido no terminal.

## Publicar no GitHub Pages

Envie o código para a branch `main` de um repositório no GitHub. Em **Settings → Pages → Build and deployment**, selecione **GitHub Actions** como origem. Depois, em **Actions**, execute **Publicar no GitHub Pages**. O workflow publica automaticamente as próximas alterações enviadas à branch `main`. O endereço publicado aparece na execução do workflow. [Documentação do GitHub Pages](https://docs.github.com/en/pages/getting-started-with-github-pages/configuring-a-publishing-source-for-your-github-pages-site)

## Estrutura

- `Pages/Home.razor` contém a interface da conversa.
- `Support/SupportReply.cs` contém as regras de resposta.
- `wwwroot/css/app.css` contém os estilos.
- `.github/workflows/pages.yml` contém a compilação e o deploy.


## API de IA

A API ASP.NET Core no projeto separado `ola_gabi_api` chama o Google Gemini 3.1 Flash-Lite. Para testar com a cota gratuita, escreva uma mensagem ou escolha uma sugestão. O Gemini fica ativado automaticamente quando a URL da API está configurada. O navegador identifica o tema do texto e usa uma frase genérica de uma lista fixa. O servidor aceita somente frases dessa lista para envio ao Google. Situações de crise reconhecidas recebem a orientação de ajuda no navegador. [Chave no Google AI Studio](https://aistudio.google.com/apikey) · [Preços](https://ai.google.dev/gemini-api/docs/pricing) · [Termos de dados](https://ai.google.dev/gemini-api/docs/terms)

Para testar no VS Code, crie `../ola_gabi_api/appsettings.Local.json` com a configuração abaixo. Cole a sua chave entre as aspas. O arquivo é ignorado pelo Git e fica fora do pacote de publicação.

```json
{
  "GEMINI_API_KEY": ""
}
```

Execute em um terminal:

```powershell
dotnet run --project ../ola_gabi_api/ola_gabi_api.csproj
```

A API inicia em `http://localhost:5280`. Em um segundo terminal, execute `dotnet run` na raiz e abra `http://localhost:5215`. Escreva uma mensagem ou escolha uma sugestão.

Para deploy, hospede o projeto `../ola_gabi_api/ola_gabi_api.csproj` em um servidor com .NET 10 e HTTPS. Configure `GEMINI_API_KEY` como segredo desse servidor e `SITE_ORIGIN` como a origem do site, por exemplo `https://seu-usuario.github.io`. No repositório, em **Settings → Secrets and variables → Actions → Variables**, crie `CHAT_API_URL` com a URL pública completa do endpoint, por exemplo `https://sua-api.example/api/chat`. Execute o workflow do Pages. Sem essa variável, o site publicado usa o endereço do Render definido em `wwwroot/appsettings.json`.

