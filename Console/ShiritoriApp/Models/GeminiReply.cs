namespace ShiritoriApp.Models
{
    // The answer that Gemini sends back for one move
    public class GeminiReply
    {
        private bool _isRealWord;
        private string _playerExplanation = "";
        private string _word = "";
        private string _explanation = "";

        // True when Gemini says the player's word is a real English word
        public bool IsRealWord
        {
            get { return _isRealWord; }
            set { _isRealWord = value; }
        }

        // A short meaning of the player's word
        public string PlayerExplanation
        {
            get { return _playerExplanation; }
            set { _playerExplanation = value; }
        }

        // The word that Gemini plays
        public string Word
        {
            get { return _word; }
            set { _word = value; }
        }

        // A short meaning of Gemini's word
        public string Explanation
        {
            get { return _explanation; }
            set { _explanation = value; }
        }
    }
}
