namespace BettingScrap
{
    internal class Runner
    {
        public int Index { get; set; }
        public string Horse_name { get; set; }
        public double win;
        public double place;
        public string GetRunnerInfo()
        {
            return Index + ". " + Horse_name ;
        }
    
    }
}