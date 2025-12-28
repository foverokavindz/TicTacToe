using TicTacToe.Entities;
using TicTacToe.Enums;

namespace TicTacToe
{
    public class TicTacToeDemo
    {
        public static void Main()
        {
            // Create Game instance
            TicTacToeSystem ticTacToeGame = TicTacToeSystem.GetInstance();

            // Create players for the game
            Player alice = new Player("Alice", Symbol.X);
            Player bob = new Player("Bob", Symbol.O);

            // --- GAME 1: Alice wins ---
            Console.WriteLine("--- GAME 1: Alice (X) vs. Bob (O) ---");

            //Creates the game
            ticTacToeGame.CreateGame(alice, bob);

            //Prints the initial empty board
            ticTacToeGame.PrintBoard();

            // DO the game movements
            ticTacToeGame.MakeMove(alice, 0, 0);
            ticTacToeGame.MakeMove(bob, 1, 0);
            ticTacToeGame.MakeMove(alice, 0, 1);
            ticTacToeGame.MakeMove(bob, 1, 1);
            ticTacToeGame.MakeMove(alice, 0, 2); // Alice wins, scoreboard is notified
            Console.WriteLine("----------------------------------------\n");





            // --- GAME 2: Bob wins ---
            Console.WriteLine("--- GAME 2: Alice (X) vs. Bob (O) ---");
            ticTacToeGame.CreateGame(alice, bob); // A new game instance
            ticTacToeGame.PrintBoard();

            ticTacToeGame.MakeMove(alice, 0, 0);
            ticTacToeGame.MakeMove(bob, 1, 0);
            ticTacToeGame.MakeMove(alice, 0, 1);
            ticTacToeGame.MakeMove(bob, 1, 1);
            ticTacToeGame.MakeMove(alice, 2, 2);
            ticTacToeGame.MakeMove(bob, 1, 2); // Bob wins, scoreboard is notified
            Console.WriteLine("----------------------------------------\n");

            // --- GAME 3: A Draw ---
            Console.WriteLine("--- GAME 3: Alice (X) vs. Bob (O) - Draw ---");
            ticTacToeGame.CreateGame(alice, bob);
            ticTacToeGame.PrintBoard();

            ticTacToeGame.MakeMove(alice, 0, 0);
            ticTacToeGame.MakeMove(bob, 0, 1);
            ticTacToeGame.MakeMove(alice, 0, 2);
            ticTacToeGame.MakeMove(bob, 1, 1);
            ticTacToeGame.MakeMove(alice, 1, 0);
            ticTacToeGame.MakeMove(bob, 1, 2);
            ticTacToeGame.MakeMove(alice, 2, 1);
            ticTacToeGame.MakeMove(bob, 2, 0);
            ticTacToeGame.MakeMove(alice, 2, 2); // Draw, scoreboard is not notified of a winner
            Console.WriteLine("----------------------------------------\n");

            // --- Final Scoreboard ---
            // We get the scoreboard from the system and print its final state
            ticTacToeGame.PrintScoreBoard();
        }
    }
}
