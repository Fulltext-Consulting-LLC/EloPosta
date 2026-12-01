using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ELOPosta
{
    class SummaryGroupPrototype : ICloneable
    {
        public List<String> list;

        public Object Clone() 
        {
            return new SummaryGroupPrototype();
        }

        public SummaryGroupPrototype()
        {
            list = new List<string>();
        }

        public override String ToString()
        {
            String ret = "";
            foreach (String e in list)
            {
                ret += e + " ";
            }
            ret = ret.Trim();
            return ret;
        }

        public override bool Equals(object obj)
        {
            bool ret = false;
            if (obj is SummaryGroupPrototype)
            {
                SummaryGroupPrototype otherList = (SummaryGroupPrototype)obj;
                foreach (String e in list)
                {
                    if (otherList.list.IndexOf((e)) >= 0)
                    {
                        ret = true;
                    }
                    else
                    {
                        return false;
                    }
                }
                ret &= (list.Count == otherList.list.Count);
            }
            return ret;
        }

        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }
    }
}
