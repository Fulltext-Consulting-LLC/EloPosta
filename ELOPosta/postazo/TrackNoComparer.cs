using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.postazo.MpEFJ_8_5_data
{
    class TrackNoComparer : IComparer<String>
    {
        public int Compare(string x, string y)
        {
            if (string.IsNullOrWhiteSpace(x) || string.IsNullOrWhiteSpace(y))
                return String.Compare(x, y);
            string xOrd = MkOrder(x);
            string yOrd = MkOrder(y);
            return String.Compare(xOrd, yOrd);
        }

        private string MkOrder(string p)
        {
            if (p.StartsWith("EL")) return p.Replace("EL", "10");
            if (p.StartsWith("VV")) return p.Replace("VV", "20");
            if (p.StartsWith("RB")) return p.Replace("RB", "30");
            if (p.StartsWith("RL")) return p.Replace("RL", "40");
            if (p.StartsWith("RU")) return p.Replace("RU", "50");
            if (p.StartsWith("KR")) return p.Replace("KR", "60");
            if (p.StartsWith("RR")) return p.Replace("RR", "70");
            return p;
        }
    }
}
