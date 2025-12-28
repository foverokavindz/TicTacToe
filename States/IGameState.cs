using TicTacToe.Entities;

namespace TicTacToe.States
{
    interface IGameState
    {
        void HandleMove(Game game, Player player, int row, int col);
    }
}
