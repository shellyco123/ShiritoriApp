namespace ShiritoriApp.Models
{
    // What happened in one move: the player's turn, Gemini's turn and a message
    public class MoveResult
    {
        private Turn? _playerTurn;
        private Turn? _geminiTurn;
        private string _message = "";
        private bool _isError;

        // The player's turn. null when the word was not accepted
        public Turn? PlayerTurn
        {
            get { return _playerTurn; }
            set { _playerTurn = value; }
        }

        // Gemini's turn. null when Gemini did not answer with a valid word
        public Turn? GeminiTurn
        {
            get { return _geminiTurn; }
            set { _geminiTurn = value; }
        }

        // A message for the player
        public string Message
        {
            get { return _message; }
            set { _message = value; }
        }

        // True when the move was not accepted and Message explains why
        public bool IsError
        {
            get { return _isError; }
            set { _isError = value; }
        }
    }
}
