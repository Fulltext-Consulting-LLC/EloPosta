using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.postazo.MpEFJ_8_5_data
{
    /// <summary>
    /// jegyzek_adat XML element
    /// 
    /// Az „efj_adatok” szekción belül több „jegyzek_adat” szekció szerepelhet, a
    /// „jegyzek_adat” szekción belüli feladást a továbbiakban aljegyzéknek nevezzük.Több
    /// aljegyzék létrehozását, pl.a feladó eltérő adatai vagy a közönséges küldemények
    /// eltérő adatmegadása indokolhat
    /// </summary>
    class EfjManifest : IMpXmlExport
    {
        public EfjCustomer Ugyfel_adatok { get; set; }
        //public object Tomeges_adatok { get; set; }
        public List<AggregatedInlandsEnvelope> Kozonseges_tetelek { get; set; }
        public List<AggregatedInternationalEnvelope> Nemz_kozonseges_tetelek { get; set; }
        public List<IdentifiedInlandsEnvelope> Kozonseges_azon_tetelek { get; set; }
        public List<IdentifiedInternationalEnvelope> Nemz_kozonseges_azon_tetelek { get; set; }
        public List<RegisteredInlandsEnvelope> Nyilvantartott_tetelek { get; set; }
        public List<RegisteredInternationalEnvelope> Nemz_nyilvantartott_tetelek { get; set; }
         

        public EfjManifest(EfjCustomer efjCustomer)
        {
            Ugyfel_adatok = efjCustomer;
            Kozonseges_tetelek = new List<AggregatedInlandsEnvelope>();
            Nemz_kozonseges_tetelek = new List<AggregatedInternationalEnvelope>();
            Kozonseges_azon_tetelek = new List<IdentifiedInlandsEnvelope>();
            Nemz_kozonseges_azon_tetelek = new List<IdentifiedInternationalEnvelope>();
            Nyilvantartott_tetelek = new List<RegisteredInlandsEnvelope>();
            Nemz_nyilvantartott_tetelek = new List<RegisteredInternationalEnvelope>();
        }

        public override StringBuilder SerializeXml(StringBuilder builder, List<EfjValidationError> validation_errors)
        {
            TrackNoComparer trackNoComparer = new TrackNoComparer();

            builder = builder.Append("<ugyfel_adatok>");
            builder = Ugyfel_adatok.SerializeXml(builder, validation_errors);
            builder = builder.Append("</ugyfel_adatok>\n");
            builder = builder.Append("<tomeges_adatok>\n");
            if (Kozonseges_tetelek.Count + Kozonseges_azon_tetelek.Count + Nyilvantartott_tetelek.Count > 0)
            {
                builder = builder.Append("<belf_tetelek>\n");
                if (Kozonseges_tetelek.Count + Kozonseges_azon_tetelek.Count> 0)
                {
                    builder = builder.Append("<kozonseges_tetelek>\n");
                    int i = 0;
                    AggregateEnvelopeComparer comparer = new AggregateEnvelopeComparer();
                    List<AggregatedInlandsEnvelope> targetlist = new List<AggregatedInlandsEnvelope>();
                    AggregatedInlandsEnvelope last = null;
                    foreach (AggregatedInlandsEnvelope e in Kozonseges_tetelek.OrderBy(x=>x, comparer))
                    {
                        if (comparer.Compare(last,e) == 0)
                        {
                            last.Darab++;
                        }
                        else
                        {
                            if (last != null)
                            {
                                last.Sorszam = ++i;
                                targetlist.Add(last);
                            }
                            last = e;
                        }
                    }
                    if (last != null)
                    {
                        last.Sorszam = ++i;
                        targetlist.Add(last);
                    }
                    foreach (var envelope in targetlist)
                    {
                        try
                        {
                            var b = new StringBuilder();
                            b = b.Append("<kozonseges_tetel>");
                            b = envelope.SerializeXml(b, validation_errors);
                            b = b.Append("</kozonseges_tetel>\n");
                            builder.Append(b.ToString());
                        }
                        catch (Exception e)
                        {
                            validation_errors.Add(new EfjValidationError()
                            {
                                Lvl = ValidationErrorLevel.CRITICAL,
                                Message = $"{e.Message} {envelope.AllAttributes.FirstOrDefault(x => !String.IsNullOrWhiteSpace(x.Description))}"
                            });
                        }
                    }
                    builder = builder.Append("</kozonseges_tetelek>\n");
                }
                if (Nyilvantartott_tetelek.Count > 0)
                {
                    builder = builder.Append("<nyilvantartott_tetelek>\n");
                    int sorszam = 0;
                    foreach (RegisteredInlandsEnvelope registeredInlandsEnvelope 
                        in Nyilvantartott_tetelek.OrderBy<RegisteredInlandsEnvelope, string>(x => x.Azonosito, trackNoComparer ))
                    {
                        try
                        {
                            var b = new StringBuilder();
                            registeredInlandsEnvelope.Sorszam = ++sorszam;
                            b = b.Append("<nyilvantartott_tetel>");
                            b = registeredInlandsEnvelope.SerializeXml(b, validation_errors);
                            b = b.Append("</nyilvantartott_tetel>");
                            builder.Append(b.ToString());
                        }
                        catch (Exception ex)
                        {
                            sorszam--;
                            validation_errors.Add(new EfjValidationError()
                            {
                                Lvl = ValidationErrorLevel.CRITICAL,
                                Message = $"{ex.Message} {registeredInlandsEnvelope.Azonosito}"
                            });
                        }
                    }
                    builder = builder.Append("</nyilvantartott_tetelek>\n");
                }
                builder = builder.Append("</belf_tetelek>\n");
            }
            if(Nemz_kozonseges_tetelek.Count + Nemz_kozonseges_azon_tetelek.Count + Nemz_nyilvantartott_tetelek.Count > 0)
            {
                builder = builder.Append("<nemz_tetelek>\n");
                if(Nemz_kozonseges_tetelek.Count>0)
                {
                    builder = builder.Append("<nemz_kozonseges_tetelek>\n");
                    int sorszam = 0;
                    AggregatedInternationalEnvelopeComparer comparer = new AggregatedInternationalEnvelopeComparer();
                    List<AggregatedInternationalEnvelope> targetlist = new List<AggregatedInternationalEnvelope>();
                    AggregatedInternationalEnvelope last = null;
                    foreach (AggregatedInternationalEnvelope e in Nemz_kozonseges_tetelek.OrderBy(x => x, comparer))
                    {
                        if (comparer.Compare(last, e) == 0)
                        {
                            last.Darab++;
                        }
                        else
                        {
                            if (last != null)
                            {
                                last.Sorszam = ++sorszam;
                                targetlist.Add(last);
                            }
                            last = e;
                        }
                    }
                    if (last != null)
                    {
                        last.Sorszam = ++sorszam;
                        targetlist.Add(last);
                    }
                    foreach (var envelope in targetlist)
                    {
                        try
                        {
                            var b = new StringBuilder();
                            b = b.Append("<nemz_kozonseges_tetel>");
                            b = envelope.SerializeXml(b, validation_errors);
                            b = b.Append("</nemz_kozonseges_tetel>\n");
                            builder.Append(b.ToString());
                        }
                        catch (Exception e)
                        {
                            validation_errors.Add(new EfjValidationError()
                            {
                                Lvl = ValidationErrorLevel.CRITICAL,
                                Message = $"{e.Message} {envelope.AllAttributes.FirstOrDefault(x => !String.IsNullOrWhiteSpace(x.Description))}"
                            });

                        }
                    }
                    builder = builder.Append("</nemz_kozonseges_tetelek>\n");
                }
                //
                if (Nemz_kozonseges_azon_tetelek.Count > 0)
                {
                    builder = builder.Append("<nemz_kozonseges_azon_tetelek>\n");
                    int sorszam = 0;
                    foreach(IdentifiedInternationalEnvelope envelope in Nemz_kozonseges_azon_tetelek.OrderBy(x=>x.Azonosito))
                    {
                        try
                        {
                            StringBuilder b = new StringBuilder();
                            b = b.Append("<nemz_kozonseges_azon_tetel>");
                            envelope.Sorszam = ++sorszam;
                            b = envelope.SerializeXml(b, validation_errors);
                            b = b.Append("</nemz_kozonseges_azon_tetel>\n");
                            builder = builder.Append(b.ToString());
                        }
                        catch (Exception ex)
                        {
                            sorszam--;
                            validation_errors.Add(new EfjValidationError()
                            {
                                Lvl = ValidationErrorLevel.CRITICAL,
                                Message = $"{ex.Message} {envelope.Azonosito}"
                            });

                        }

                    }
                    builder = builder.Append("</nemz_kozonseges_azon_tetelek>\n");
                }
                if (Nemz_nyilvantartott_tetelek.Count > 0)
                {
                    builder = builder.Append("<nemz_nyilvantartott_tetelek>\n");
                    int sorszam = 0;
                    foreach (RegisteredInternationalEnvelope registeredInternationalEnvelope 
                        in Nemz_nyilvantartott_tetelek.OrderBy<RegisteredInternationalEnvelope, string>(x => x.Azonosito, trackNoComparer))
                    {
                        try
                        {
                            StringBuilder b = new StringBuilder();
                            registeredInternationalEnvelope.Sorszam = ++sorszam;
                            b = b.Append("<nemz_nyilvantartott_tetel>");
                            b = registeredInternationalEnvelope.SerializeXml(b, validation_errors);
                            b = b.Append("</nemz_nyilvantartott_tetel>");
                            builder = builder.Append(b.ToString());

                        }
                        catch (Exception ex) 
                        {
                            sorszam--;
                            validation_errors.Add(new EfjValidationError()
                            {
                                Lvl = ValidationErrorLevel.CRITICAL,
                                Message = $"{ex.Message} {registeredInternationalEnvelope.Azonosito}"
                            });
                        }
                    }
                    builder = builder.Append("</nemz_nyilvantartott_tetelek>\n");
                }
                builder = builder.Append("</nemz_tetelek>\n");
                builder = builder.Append("</tomeges_adatok>\n");
            }
            return builder;
        }
    }
}
