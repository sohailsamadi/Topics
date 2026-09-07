namespace Topics.View
{
    [Serializable]
    internal class SQLException : Exception
    {
        public SQLException()
        {
        }

        public SQLException(string? message) : base(message)
        {
        }

        public SQLException(string? message, Exception? innerException) : base(message, innerException)
        {
        }

        public int Number { get; internal set; }
    }
}