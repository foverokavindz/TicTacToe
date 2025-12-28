using TicTacToe.Entities;

namespace TicTacToe.Observer
{
    interface IGameObserver
    {
        void Update(Game game);
    }
}
