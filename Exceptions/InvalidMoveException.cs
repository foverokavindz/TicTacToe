namespace TicTacToe.Exceptions
{
    class InvalidMoveException : Exception
    {
        public InvalidMoveException(string message) : base(message) { }
    }
}
