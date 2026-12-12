# YMH219 Translator

**Student:** Mustafa Alkhattab  
**Student number:** 250541607  
**Course:** YMH 219 — Object-Oriented Programming

YMH219 Translator is a Windows Forms application that translates short text between multiple languages using the MyMemory translation API. It demonstrates asynchronous HTTP requests, JSON deserialization, an object-oriented service layer, and user-friendly input and network error handling.

## Technologies

- C# and .NET 8
- Windows Forms
- `HttpClient` with `async`/`await`
- `System.Text.Json`
- MyMemory API (free endpoint; no API key required)

## Features

- Translate between 13 selectable languages, including Turkish, English, German, French, Spanish, Arabic, Italian, Russian, Dutch, Portuguese, Japanese, Korean, and Simplified Chinese.
- Keep the interface responsive while an API request is in progress.
- Swap source and target languages, copy a result, and clear either text box.
- Show understandable messages for empty input, service errors, timeouts, and network failures without closing the application.
- Decode HTML entities returned by the API.
- Save the latest 20 translations locally as JSON and reload them when the app starts. The history file is stored at `%LOCALAPPDATA%\YMH219-Translator\history.json` and can be cleared from the app.
- Limit each request to 500 characters.

## Requirements

- Windows 10 or later
- .NET 8 SDK (or a compatible Visual Studio installation)
- Internet connection for translation requests

## Build and run

Open PowerShell in the repository folder and run:

```powershell
dotnet restore .\src\YMH219Translator\YMH219Translator.csproj
dotnet run --project .\src\YMH219Translator\YMH219Translator.csproj
```

To build a Release version:

```powershell
dotnet build .\src\YMH219Translator\YMH219Translator.csproj --configuration Release
```

No API key or secret configuration is needed. Translation text is sent to MyMemory over HTTPS. Avoid entering confidential or personal information. The free service can enforce usage limits and its machine translations should be reviewed for important documents.

## Screenshots

### Turkish to English translation

![Translator showing a Turkish sentence and its English result](screenshots/translation-tr-en.png)

### Translation history

![Translator with saved translations in the history list](screenshots/translation-history.png)

## Project structure

```text
src/YMH219Translator/
  MainForm.cs                  Windows Forms interface and event handling
  TranslationService.cs        Async MyMemory API client and JSON parsing
  TranslationHistoryStore.cs   Local JSON history persistence
  Program.cs                   Application entry point
```

## Limitations

- Translation quality depends on the external MyMemory service and available language-pair data.
- The application requires an internet connection for new translations.
- The free API endpoint may apply request or daily usage limits.
- Translation history is local to the current Windows user and is not synchronized between devices.
