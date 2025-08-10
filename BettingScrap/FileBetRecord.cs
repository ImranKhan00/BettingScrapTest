using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BettingScrap
{
    class FileBetRecord
    {
        public string reference;
        public string code;
        public string race_number;
        public string amount;
        public string bet_pool;
        public string runner_number;
        public string GetRecord()
        {
            return reference + "|" + code + "|" + race_number + "|" + amount + "|" + bet_pool + "|" + runner_number;
        }
    }
}
