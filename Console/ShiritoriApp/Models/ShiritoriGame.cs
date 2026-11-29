namespace ShiritoriApp.Models
{
    // The rules of Shiritori and the history of the game.
    // Nothing here knows about the screen
    public class ShiritoriGame
    {
        private const string PlayerName = "You";
        private const string GeminiName = "Gemini";

        private List<Turn> _turns = new List<Turn>();
        private GeminiClient _gemini = new GeminiClient();
        private bool _isGameOver;

        // True after Gemini failed to answer with a valid word
        public bool IsGameOver
        {
            get { return _isGameOver; }
            private set { _isGameOver = value; }
        }

        // How many turns were played so far
        public int TurnCount
        {
            get { return _turns.Count; }
        }

        // The letter the next word must start with. "" before the first word
        public string NextLetter
        {
            get
            {
                if (_turns.Count == 0)
                {
                    return "";
                }

                string lastWord = _turns[_turns.Count - 1].Word;
                return lastWord.Substring(lastWord.Length - 1);
            }
        }

        // Clears the history and starts again
        public void StartNewGame()
        {
            _turns.Clear();
            IsGameOver = false;
        }

        // Checks a word against the rules of the game.
        // The word must already be trimmed and in lowercase
        public bool IsValidWord(string word, out string errorMessage)
        {
            errorMessage = "";

            if (word == "")
            {
                errorMessage = "Please type a word.";
                return false;
            }

            if (word.Length < 2)
            {
                errorMessage = "The word must have at least 2 letters.";
                return false;
            }

            foreach (char c in word)
            {
                if (c < 'a' || c > 'z')
                {
                    errorMessage = "Use English letters only.";
                    return false;
                }
            }

            if (NextLetter != "" && word.StartsWith(NextLetter) == false)
            {
                errorMessage = "Your word must start with the letter \"" + NextLetter + "\".";
                return false;
            }

            foreach (Turn turn in _turns)
            {
                if (turn.Word == word)
                {
                    errorMessage = "The word \"" + word + "\" was already used.";
                    return false;
                }
            }

            return true;
        }

        // Plays one move: checks the player's word, asks Gemini for its word
        // and returns the new turns
        public async Task<MoveResult> PlayAsync(string word)
        {
            MoveResult result = new MoveResult();

            if (IsGameOver)
            {
                result.IsError = true;
                result.Message = "This game is over. Tap New game to play again.";
                return result;
            }

            string playerWord = CleanWord(word);

            string errorMessage;
            if (IsValidWord(playerWord, out errorMessage) == false)
            {
                result.IsError = true;
                result.Message = errorMessage;
                return result;
            }

            GeminiReply reply;
            try
            {
                reply = await _gemini.AskAsync(playerWord, GetUsedWords());
            }
            catch (InvalidOperationException ex)
            {
                result.IsError = true;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception)
            {
                result.IsError = true;
                result.Message = "Could not reach Gemini. Check your internet connection.";
                return result;
            }

            if (reply.IsRealWord == false)
            {
                result.IsError = true;
                result.Message = "\"" + playerWord + "\" is not a word I know. Try another word.";
                return result;
            }

            // The player's word is accepted
            result.PlayerTurn = AddTurn(playerWord, reply.PlayerExplanation, PlayerName);

            // Gemini's word must follow the same rules as the player's word
            string geminiWord = CleanWord(reply.Word);

            if (IsValidWord(geminiWord, out errorMessage) == false)
            {
                IsGameOver = true;
                result.Message = "Gemini could not find a valid word. You win!";
                return result;
            }

            result.GeminiTurn = AddTurn(geminiWord, reply.Explanation, GeminiName);
            result.Message = "Gemini said \"" + geminiWord + "\". Your turn.";

            return result;
        }

        // Creates a turn, saves it in the history and returns it
        private Turn AddTurn(string word, string explanation, string player)
        {
            Turn turn = new Turn();
            turn.Number = _turns.Count + 1;
            turn.Word = word;
            turn.Explanation = explanation;
            turn.Player = player;

            _turns.Add(turn);

            return turn;
        }

        // Returns all the words that were said so far
        private List<string> GetUsedWords()
        {
            List<string> words = new List<string>();

            foreach (Turn turn in _turns)
            {
                words.Add(turn.Word);
            }

            return words;
        }

        // Removes spaces around the word and changes it to lowercase
        private static string CleanWord(string word)
        {
            if (word == null)
            {
                return "";
            }

            return word.Trim().ToLower();
        }
    }
}
