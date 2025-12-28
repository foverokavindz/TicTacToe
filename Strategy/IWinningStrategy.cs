using TicTacToe.Entities;

namespace TicTacToe.Strategy
{
    interface IWinningStrategy
    {
        bool CheckWinner(Board board, Player player);
    }
}
