namespace GrammarChecker
{
    internal class GrammarError
    {
        public int Line { get; }
        public int Column { get; }
        public string Message { get; }
        public string Correction { get; set; }
        public GrammarError(int line, int column, string message, string corrected)
        {
            Line = line;
            Column = column;
            Message = message;
            Correction = corrected;
        }
    }
}