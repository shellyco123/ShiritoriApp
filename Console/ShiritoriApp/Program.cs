using ShiritoriApp.Models;

namespace ShiritoriApp
{
    // The console version of the game. It uses the same Model classes as the MAUI app
    public class Program
    {
        public static async Task Main(string[] args)
        {
            ShiritoriGame game = new ShiritoriGame();

            Console.WriteLine("Shiritori: you against Gemini.");
            Console.WriteLine("Each word must start with the last letter of the word before it.");
            Console.WriteLine("Type any word to start. Type \"new\" for a new game or \"quit\" to stop.");

            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine();

                if (game.IsGameOver)
                {
                    Console.Write("Game over. Type \"new\" or \"quit\": ");
                }
                else if (game.NextLetter == "")
                {
                    Console.Write("Your word: ");
                }
                else
                {
                    Console.Write("Your word (starts with \"" + game.NextLetter + "\"): ");
                }

                string? input = Console.ReadLine();

                if (input == null || input.Trim().ToLower() == "quit")
                {
                    isRunning = false;
                }
                else if (input.Trim().ToLower() == "new")
                {
                    game.StartNewGame();
                    Console.WriteLine("New game started.");
                }
                else
                {
                    MoveResult result = await game.PlayAsync(input);

                    if (result.PlayerTurn != null)
                    {
                        PrintTurn(result.PlayerTurn);
                    }

                    if (result.GeminiTurn != null)
                    {
                        PrintTurn(result.GeminiTurn);
                    }

                    Console.WriteLine(result.Message);
                }
            }

            Console.WriteLine("Bye! Turns played: " + game.TurnCount);
        }

        // Prints one turn in one line
        private static void PrintTurn(Turn turn)
        {
            Console.WriteLine(turn.Number + ". " + turn.Player + ": " + turn.Word + " (" + turn.Explanation + ")");
        }
    }
}
