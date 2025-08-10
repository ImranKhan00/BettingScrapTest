namespace BettingScrap
{
    internal class CBMarket
    {
        public int index;
        public string remain_time;
        public string country;
        public string location;
        public string icon;
        public string link;
        public string GetMarketInfo()
        {
            return remain_time + " min " + country + " " + location;
        }
    }
}