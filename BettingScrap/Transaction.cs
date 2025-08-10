using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BettingScrap
{
    class Transaction
    {
        public int race;
        public int runner;
        public double win = 0;
        public double plc = 0;
        public double transaction;
        public string limit;
        public string type;
        public string GetTransactions()
        {
            return " " + race + "     " + runner + "     " + win + "     "
                + plc + "     " + transaction + "     " + limit + "     ";
            
        }
        

    }
}
