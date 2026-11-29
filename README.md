# Shiritori

A word game against Gemini: each word must start with the last letter of the word before it.

- `Console`: the command-line game. Open `Console/ShiritoriApp.slnx`.
- `Maui`: the .NET MAUI app that uses MVVM, with two pages. Open `Maui/ShiritoriApp.slnx`, choose Windows Machine and press F5.

Both use the same Model classes. Requires Visual Studio 2026 and .NET 10.

## Before the first run: the Gemini API key

The game reads the key from an environment variable named `GEMINI_API_KEY`. The key is not written in the code.

1. Create a key in Google AI Studio.
2. On Windows, open a Command Prompt and run `setx GEMINI_API_KEY "your-key"`.
3. Close Visual Studio and open it again, so it sees the new variable.

Without the key the app shows: "The Gemini API key is missing."

The model name is the constant `ModelName` at the top of `Models/GeminiClient.cs`.

## The rules

- The first word can start with any letter.
- Every next word must start with the last letter of the word before it.
- A word can be used only once.
- Only English letters, at least 2 letters.
- Gemini decides if your word is a real English word. A word that is not accepted does not count as a turn.
- If Gemini answers with a word that breaks the rules, you win.

## Structure of the MAUI app

```
ShiritoriApp
  Models
    Turn.cs            one turn: Number, Word, Explanation, Player
    MoveResult.cs      the result of one move: PlayerTurn, GeminiTurn, Message
    GeminiReply.cs     the answer that Gemini sends back
    GeminiClient.cs    sends a move to Gemini and reads the answer
    ShiritoriGame.cs   the rules and the history (a List of Turn)
  ViewModels
    GameViewModel.cs   properties, the ObservableCollection of Turn, and the commands
  Views
    PlayPage.xaml      word box, Play button, history (CollectionView), New game
    StatsPage.xaml     turns played, last word, longest word
  AppShell.xaml        the two tabs
  App.xaml.cs          opens AppShell
  MauiProgram.cs       dependency injection: the ViewModel is a singleton, the pages are transient
```

Both pages receive the same `GameViewModel` in their constructor, so the Stats page always shows the game that is played on the Play page.
