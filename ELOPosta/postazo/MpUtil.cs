using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ELOPosta.postazo
{
    public enum ValidationErrorLevel { INFO, WARNING, ERROR, CRITICAL }

    public class EfjValidationError
    {
        public ValidationErrorLevel Lvl { get; set; }
        public string Message { get; set; }
    }

    public static class MpUtil
    {
        public static readonly string IDOPONTFORMAT = "yyMMdd_HHmmss";
        public static readonly string IDOPONTFORMAT6 = "yyMMdd";
        private static string inlandsPattern = @"^(RL|EL|KR|RB|RU|KA)(\d{4})(\d{9})(\d)$";
        private static string identifiedPattern = @"^(KA)(\d{4})(\d{9})(\d)$";
        private static string internationalPattern = @"^(RR|VV)(\d{8})(\d)(HU)$";

        /// <summary>
        /// Quick hash function for a set of really small integers (int values of 0..63)
        /// NO multisets!
        /// </summary>
        /// <param name="idset"></param>
        /// <returns>ulong hash value</returns>
        public static ulong QuickIdSetHash(IEnumerable<int> idset)
        {
            ulong res = 0;
            foreach (int id in idset)
                res += (ulong)(1L << id);
            return res;
        }

        /// <summary>
        /// Prepare a "yyMMdd_HHmmss" formatted string
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static string FormatIdopont(DateTime dt)
        {
            if (dt != null)
            {
                return dt.ToString(IDOPONTFORMAT);
            }
            return null;
        }

        /// <summary>
        /// Prepare a "yyMMdd_HHmmss" formatted string
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static string FormatIdopont6(DateTime? dt)
        {
            if (dt != null)
            {
                return ((DateTime)dt).ToString(IDOPONTFORMAT6);
            }
            return null;
        }

        public static bool TestInlandsTracknoCdv(string trackno, out string msg)
        {
            MatchCollection matches = Regex.Matches(trackno, inlandsPattern,
                                              RegexOptions.CultureInvariant);
            //Supposed result:
            // Single Match
            // Group 0: Function code (KA, RL, etc..)
            // Group 1: Post office
            // Group 2: trackno serial part
            // Group 3: CDV
            if (matches.Count != 1 || matches[0].Groups.Count != 5)
            {
                msg = $"A küldeményazonosító ({trackno}) formátuma nem megfelelő";
                return false;
            }
            string CdvCalc = genPostaCdv(matches[0].Groups[3].Value);
            if (matches[0].Groups[4].Value.Equals(CdvCalc))
            {
                msg = null;
                return true;
            }
            msg = $"Hibás küldeményazonosító {trackno}";
            return false;
        }

        public static bool TestInternationalTracknoCdv(string trackno, out string msg)
        {
            string CdvCalc = null;
            MatchCollection matches1 = Regex.Matches(trackno, identifiedPattern,
                                              RegexOptions.CultureInvariant);
            //Supposed result:
            // Single Match
            // Group 0: Function code (KA)
            // Group 1: Post office
            // Group 2: trackno serial part
            // Group 3: CDV
            if (matches1.Count == 1 && matches1[0].Groups.Count == 5)
            {
                CdvCalc = genPostaCdv(matches1[0].Groups[3].Value);
                if (matches1[0].Groups[4].Value.Equals(CdvCalc))
                {
                    msg = null;
                    return true;
                }
            }
            else
            {
                MatchCollection matches2 = Regex.Matches(trackno, internationalPattern,
                                              RegexOptions.CultureInvariant);
                //Supposed result:
                // Single Match
                // Group 0: Function code (RR|VV)
                // Group 1: trackno serial part
                // Group 2: CDV
                // Group 3: "HU"
                if (matches2.Count == 1 && matches2[0].Groups.Count == 5)
                {
                    CdvCalc = genInternationalCdv(matches2[0].Groups[2].Value);
                    if (matches2[0].Groups[3].Value.Equals(CdvCalc))
                    {
                        msg = null;
                        return true;
                    }
                }
            }
            msg = $"Hibás küldeményazonosító {trackno}";
            return false;
        }
        
        /// <summary>
                 /// Calculate the CDV digit for inlands tracking numbers
                 /// </summary>
                 /// <param name="src">The numbers part of tracknig number</param>
                 /// <returns>CDV char</returns>
        public static string genPostaCdv(string src)
        {
            if (string.IsNullOrWhiteSpace(src)) throw new FormatException();
            long res;
            if (!long.TryParse(src, out res)) throw new FormatException();
            int s = 0;
            for (int i = 0; i < src.Length; i++)
            {
                int szjegy = int.Parse(src.Substring(i, 1));
                s += i % 2 == 0 ? szjegy * 3 : szjegy;
            }
            return (s % 10).ToString();
        }

        /// <summary>
        /// Calculate the CDV digit for international tracking numbers
        /// </summary>
        /// <param name="src">The numbers part of tracknig number</param>
        /// <returns>CDV char</returns>
        public static string genInternationalCdv(string src)
        {
            int[] intNmask = new int[] { 8, 6, 4, 2, 3, 5, 9, 7 };
            if (string.IsNullOrWhiteSpace(src)) throw new FormatException();
            long res;
            if (!long.TryParse(src, out res)) throw new FormatException();
            int s = 0;
            for (int i = 0; i < src.Length; i++)
            {
                int szjegy = int.Parse(src.Substring(i, 1));
                s += szjegy * intNmask[i];
            }
            s = s % 11;
            if (s == 0)
            {
                return "5";
            }
            if (s == 1)
            {
                return "0";
            }
            return (11 - s).ToString();
        }
    }
}
