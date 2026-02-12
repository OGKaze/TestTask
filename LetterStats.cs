namespace TestTask
{
    public struct LetterStats
    {
        public string Letter { get; set; }
        public int Count { get; set; }

        public LetterStats(string letter, int count)
        {
            Letter = letter;
            Count = count;
        }
    }
}