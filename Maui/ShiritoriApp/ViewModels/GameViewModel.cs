using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using ShiritoriApp.Models;

namespace ShiritoriApp.ViewModels
{
    // The middle layer: the pages talk to this class, and this class talks to the game rules.
    // One object of this class is shared by all the pages (see MauiProgram.cs)
    public class GameViewModel : INotifyPropertyChanged
    {
        // The screen listens to this event to know when to update itself
        public event PropertyChangedEventHandler? PropertyChanged;

        private ShiritoriGame _game;
        private ICommand _playCommand;
        private ICommand _newGameCommand;

        // The history shown on the screen. It is created once and never replaced:
        // the CollectionView listens to this object, so we only Add, Insert and Clear
        private ObservableCollection<Turn> _turns = new ObservableCollection<Turn>();

        private string _wordInput = "";
        private string _currentWord = "";
        private string _nextLetterText = "";
        private string _statusMessage = "";
        private string _errorMessage = "";
        private bool _isBusy;
        private int _turnCount;
        private string _longestWord = "";

        public GameViewModel()
        {
            _game = new ShiritoriGame();
            _playCommand = new PlayButtonCommand(this);
            _newGameCommand = new NewGameButtonCommand(this);

            ShowGameInfo();
            _statusMessage = "Type any word to start.";
        }

        // All the turns of the game, newest first
        public ObservableCollection<Turn> Turns
        {
            get { return _turns; }
        }

        // The text in the word box
        public string WordInput
        {
            get { return _wordInput; }
            set
            {
                _wordInput = value;
                OnPropertyChanged("WordInput");
            }
        }

        // The last word that was said
        public string CurrentWord
        {
            get { return _currentWord; }
            set
            {
                _currentWord = value;
                OnPropertyChanged("CurrentWord");
            }
        }

        // Tells the player which letter the next word must start with
        public string NextLetterText
        {
            get { return _nextLetterText; }
            set
            {
                _nextLetterText = value;
                OnPropertyChanged("NextLetterText");
            }
        }

        // What happened in the last move
        public string StatusMessage
        {
            get { return _statusMessage; }
            set
            {
                _statusMessage = value;
                OnPropertyChanged("StatusMessage");
            }
        }

        // The error text. Empty means there is no error
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set
            {
                _errorMessage = value;
                OnPropertyChanged("ErrorMessage");
                OnPropertyChanged("HasError");
            }
        }

        // True when the error message should be visible
        public bool HasError
        {
            get { return _errorMessage != ""; }
        }

        // True while we wait for Gemini's answer
        public bool IsBusy
        {
            get { return _isBusy; }
            set
            {
                _isBusy = value;
                OnPropertyChanged("IsBusy");
                OnPropertyChanged("IsNotBusy");
            }
        }

        // True when the player can type and tap the buttons
        public bool IsNotBusy
        {
            get { return _isBusy == false; }
        }

        // How many turns were played
        public int TurnCount
        {
            get { return _turnCount; }
            set
            {
                _turnCount = value;
                OnPropertyChanged("TurnCount");
            }
        }

        // The longest word in the game so far
        public string LongestWord
        {
            get { return _longestWord; }
            set
            {
                _longestWord = value;
                OnPropertyChanged("LongestWord");
            }
        }

        // Runs when Play is tapped
        public ICommand PlayCommand
        {
            get { return _playCommand; }
        }

        // Runs when New game is tapped
        public ICommand NewGameCommand
        {
            get { return _newGameCommand; }
        }

        // Sends the word to the game, waits for Gemini and updates the screen
        public async Task PlayAsync()
        {
            if (IsBusy)
            {
                return;
            }

            ErrorMessage = "";
            IsBusy = true;

            // await: the screen keeps working while we wait for the answer
            MoveResult result = await _game.PlayAsync(WordInput);

            IsBusy = false;

            if (result.IsError)
            {
                ErrorMessage = result.Message;
                return;
            }

            // Copy the new turns from the result into the list on the screen.
            // Insert(0, ...) puts the newest turn at the top
            if (result.PlayerTurn != null)
            {
                Turns.Insert(0, result.PlayerTurn);
            }

            if (result.GeminiTurn != null)
            {
                Turns.Insert(0, result.GeminiTurn);
            }

            WordInput = "";
            StatusMessage = result.Message;
            ShowGameInfo();
        }

        // Starts a new game and clears the screen
        public void StartNewGame()
        {
            if (IsBusy)
            {
                return;
            }

            _game.StartNewGame();
            Turns.Clear();

            ErrorMessage = "";
            WordInput = "";
            StatusMessage = "New game started. Type any word.";
            ShowGameInfo();
        }

        // Updates the properties that describe the state of the game
        private void ShowGameInfo()
        {
            TurnCount = _game.TurnCount;

            if (Turns.Count == 0)
            {
                CurrentWord = "";
            }
            else
            {
                CurrentWord = Turns[0].Word;
            }

            if (_game.IsGameOver)
            {
                NextLetterText = "Game over";
            }
            else if (_game.NextLetter == "")
            {
                NextLetterText = "Start with any word";
            }
            else
            {
                NextLetterText = "Next letter: " + _game.NextLetter;
            }

            string longest = "";
            foreach (Turn turn in Turns)
            {
                if (turn.Word.Length > longest.Length)
                {
                    longest = turn.Word;
                }
            }
            LongestWord = longest;
        }

        // Tells the screen that a property has a new value
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }

    // The command of the Play button
    public class PlayButtonCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        private GameViewModel _viewModel;

        public PlayButtonCommand(GameViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        // The button is always enabled. The page disables it while we wait for Gemini
        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public async void Execute(object? parameter)
        {
            await _viewModel.PlayAsync();
        }
    }

    // The command of the New game button
    public class NewGameButtonCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        private GameViewModel _viewModel;

        public NewGameButtonCommand(GameViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        // The button is always enabled
        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            _viewModel.StartNewGame();
        }
    }
}
