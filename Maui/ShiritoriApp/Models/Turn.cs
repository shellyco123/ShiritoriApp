namespace ShiritoriApp.Models
{
    // One turn in the game: one word that one player said
    public class Turn
    {
        private int _number;
        private string _word = "";
        private string _explanation = "";
        private string _player = "";

        // The number of the turn: 1, 2, 3...
        public int Number
        {
            get { return _number; }
            set { _number = value; }
        }

        // The word that was said
        public string Word
        {
            get { return _word; }
            set { _word = value; }
        }

        // A short meaning of the word
        public string Explanation
        {
            get { return _explanation; }
            set { _explanation = value; }
        }

        // Who said the word: "You" or "Gemini"
        public string Player
        {
            get { return _player; }
            set { _player = value; }
        }
    }
}
