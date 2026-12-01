using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.postazo.MpEFJ_8_5_data
{
    class AggregateEnvelopeComparer : IComparer<AggregatedInlandsEnvelope>
    {
        public int Compare(AggregatedInlandsEnvelope x, AggregatedInlandsEnvelope y)
        {
            if (x == null) return -1;
            if (y == null) return 1;
            //alapszolg//kulonszolgok//viszonylat//orszagkod//suly
            int res = String.Compare(x.Alapszolg.MPValue, y.Alapszolg.MPValue);
            if (res != 0) return res;
            if (x.KulonszolgHash == null && x.Kulonszolgok != null)
                x.KulonszolgHash = MpUtil.QuickIdSetHash(x.Kulonszolgok.Where(a => a != null).Select(a => a.Id).Distinct());
            if (y.KulonszolgHash == null && y.Kulonszolgok != null)
                y.KulonszolgHash = MpUtil.QuickIdSetHash(y.Kulonszolgok.Where(a => a != null).Select(a => a.Id).Distinct());
            if (x.KulonszolgHash > y.KulonszolgHash) return 1;
            if (y.KulonszolgHash > x.KulonszolgHash) return -1;
            // területi alapú díjazásnál
            //if (!(x.Cimzett_irsz == null && y.Cimzett_irsz == null))
            //{
            //    res = string.Compare(x.Cimzett_irsz, y.Cimzett_irsz);
            //    if (res != 0) return res;
            //}
            if (!(x.Suly != null && y.Suly != null))
            {
                res = string.Compare(x.Suly.MPValue, y.Suly.MPValue);
                if (res != 0) return res;
            }
            res = x.Vakok_irasa == y.Vakok_irasa ? 0 : (x.Vakok_irasa ? 1 : -1);
            return res;
        }
    }

    class AggregatedInternationalEnvelopeComparer : IComparer<AggregatedInternationalEnvelope>
    {
        public int Compare(AggregatedInternationalEnvelope x, AggregatedInternationalEnvelope y)
        {
            if (x == null) return -1;
            if (y == null) return 1;
            //alapszolg//kulonszolgok//viszonylat//orszagkod//suly
            int res = String.Compare(x.Alapszolg.MPValue, y.Alapszolg.MPValue);
            if (res != 0) return res;
            if (x.KulonszolgHash == null && x.Kulonszolgok != null)
                x.KulonszolgHash = MpUtil.QuickIdSetHash(x.Kulonszolgok.Where(a => a != null).Select(a => a.Id).Distinct());
            if (y.KulonszolgHash == null && y.Kulonszolgok != null)
                y.KulonszolgHash = MpUtil.QuickIdSetHash(y.Kulonszolgok.Where(a => a != null).Select(a => a.Id).Distinct());
            if (x.KulonszolgHash > y.KulonszolgHash) return 1;
            if (y.KulonszolgHash > x.KulonszolgHash) return -1;
            if (!(x.Orszagkod == null && y.Orszagkod == null))
            {
                res = string.Compare(x.Orszagkod, y.Orszagkod);
                if (res != 0) return res;
            }
            if (!(x.Viszonylat == null && y.Viszonylat == null))
            {
                res = string.Compare(x.Viszonylat.MPValue, y.Viszonylat.MPValue);
                if (res != 0) return res;
            }
            if (!(x.Suly != null && y.Suly != null))
            {
                res = string.Compare(x.Suly.MPValue, y.Suly.MPValue);
                if (res != 0) return res;
            }
            res = x.Vakok_irasa == y.Vakok_irasa ? 0 : (x.Vakok_irasa ? 1 : -1);
            return res;
        }
    }
}
