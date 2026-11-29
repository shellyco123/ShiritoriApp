using System.Text;
using System.Text.Json;

namespace ShiritoriApp.Models
{
    // Sends one move to Gemini over the internet and reads the answer
    public class GeminiClient
    {
        // The Gemini model to use. Change the name here if your teacher says so
        private const string ModelName = "gemini-3.8-flash";

        private const string Url =
            "https://generativelanguage.googleapis.com/v1beta/models/" + ModelName + ":generateContent";

        // The name of the environment variable that holds the API key
        private const string ApiKeyVariable = "GEMINI_API_KEY";

        private HttpClient _http = new HttpClient();

        // Reads the API key from the computer's environment variables.
        // The key is not written in the code, so it is never uploaded with the project
        public static string GetApiKey()
        {
            string? key = Environment.GetEnvironmentVariable(ApiKeyVariable);

            if (key == null)
            {
                return "";
            }

            return key.Trim();
        }

        // Sends the player's word to Gemini and returns Gemini's answer
        public async Task<GeminiReply> AskAsync(string playerWord, List<string> usedWords)
        {
            string apiKey = GetApiKey();

            if (apiKey == "")
            {
                throw new InvalidOperationException(
                    "The Gemini API key is missing. Set the " + ApiKeyVariable + " environment variable.");
            }

            string prompt = BuildPrompt(playerWord, usedWords);
            string requestJson = BuildRequestJson(prompt);

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, Url);
            request.Headers.Add("x-goog-api-key", apiKey);
            request.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _http.SendAsync(request);
            string responseJson = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode == false)
            {
                int code = (int)response.StatusCode;
                throw new InvalidOperationException("Gemini returned an error (code " + code + ").");
            }

            return ParseReply(responseJson);
        }

        // Writes the instructions for Gemini
        public static string BuildPrompt(string playerWord, List<string> usedWords)
        {
            string lastLetter = playerWord.Substring(playerWord.Length - 1);
            string used = string.Join(", ", usedWords);

            if (used == "")
            {
                used = "(none)";
            }

            string prompt = "We are playing the word game Shiritori in English.\n";
            prompt = prompt + "The player said the word \"" + playerWord + "\".\n";
            prompt = prompt + "Words that were already used: " + used + ".\n";
            prompt = prompt + "1. Decide if \"" + playerWord + "\" is a real English word. Names of people and places do not count.\n";
            prompt = prompt + "2. If it is real, choose a new English word that starts with the letter \"" + lastLetter + "\". ";
            prompt = prompt + "It must not be \"" + playerWord + "\" and must not be one of the used words.\n";
            prompt = prompt + "Reply with JSON only, in this exact form:\n";
            prompt = prompt + "{\"realWord\": true, \"playerExplanation\": \"...\", \"word\": \"...\", \"explanation\": \"...\"}\n";
            prompt = prompt + "playerExplanation is a short meaning of the player's word, up to 8 words.\n";
            prompt = prompt + "word is your word, in lowercase letters only.\n";
            prompt = prompt + "explanation is a short meaning of your word, up to 8 words.\n";
            prompt = prompt + "If the player's word is not real, use realWord false and empty strings.";

            return prompt;
        }

        // Wraps the prompt in the JSON that the Gemini API expects
        private static string BuildRequestJson(string prompt)
        {
            // JsonSerializer.Serialize adds the quotes and escapes special characters
            string promptAsJson = JsonSerializer.Serialize(prompt);

            string json = "{\"contents\":[{\"parts\":[{\"text\":" + promptAsJson + "}]}],";
            json = json + "\"generationConfig\":{\"responseMimeType\":\"application/json\"}}";

            return json;
        }

        // Reads Gemini's answer. The answer text is itself a small JSON object
        public static GeminiReply ParseReply(string responseJson)
        {
            try
            {
                JsonDocument response = JsonDocument.Parse(responseJson);

                JsonElement firstCandidate = response.RootElement.GetProperty("candidates")[0];
                JsonElement firstPart = firstCandidate.GetProperty("content").GetProperty("parts")[0];
                string answerText = ReadText(firstPart, "text");

                JsonDocument answer = JsonDocument.Parse(answerText);
                JsonElement root = answer.RootElement;

                GeminiReply reply = new GeminiReply();
                reply.IsRealWord = root.GetProperty("realWord").GetBoolean();
                reply.PlayerExplanation = ReadText(root, "playerExplanation");
                reply.Word = ReadText(root, "word");
                reply.Explanation = ReadText(root, "explanation");

                return reply;
            }
            catch (Exception)
            {
                throw new InvalidOperationException("Could not understand Gemini's answer. Try again.");
            }
        }

        // Returns the text of one JSON property, or "" when it is missing
        private static string ReadText(JsonElement element, string name)
        {
            JsonElement property;

            if (element.TryGetProperty(name, out property) == false)
            {
                return "";
            }

            string? text = property.GetString();

            if (text == null)
            {
                return "";
            }

            return text;
        }
    }
}
