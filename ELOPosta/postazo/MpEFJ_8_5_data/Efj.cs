using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.postazo.MpEFJ_8_5_data
{
    /// <summary>
    /// root element
    /// </summary>
    class Efj : IMpXmlExport
    {
        public Efj()
        {
            Manifests = new HashSet<EfjManifest>();
        }

        public EfjHead EfjHead { get; set; }
        public ICollection<EfjManifest> Manifests { get; set; }

        public override StringBuilder SerializeXml(StringBuilder builder, List<EfjValidationError> validation_errors)
        {
            /// Egy feladójegyzékben azonos aljegyzéken belül a közönséges tétel szekcióban és a közönséges azonosított 
            /// tétel szekcióban egyszerre nem lehet küldeményt rögzíteni. Abban az esetben, ha mindkét adatmegadási 
            /// móddal kell közönséges küldeményt megadni, azt külön aljegyzékben kell rögzíteni.
            ///
            ICollection<EfjManifest> copy_manifest = new HashSet<EfjManifest>();
            foreach(EfjManifest m in Manifests)
            {
                if (m.Kozonseges_tetelek.Count > 0 && m.Kozonseges_azon_tetelek.Count > 0)
                {
                    EfjManifest n = new EfjManifest(m.Ugyfel_adatok);
                    n.Kozonseges_tetelek.AddRange(m.Kozonseges_tetelek);
                    m.Kozonseges_tetelek.Clear();
                    copy_manifest.Add(n);
                }
                copy_manifest.Add(m);
            }
            Manifests = copy_manifest;

            builder.Append("<?xml version=\"1.0\" encoding=\"Windows-1250\"?>\n");
            builder.Append("<jegyzek_adatok>\n");
            try
            {
                builder.Append("<efj_adatok>\n");
                builder = EfjHead.SerializeXml(builder, validation_errors);
                builder.Append("</efj_adatok>\n");
            }
            catch (EfjAttributeException ex)
            {
                log.Error("Hiba az efj_adatok szekcióban", ex);
                validation_errors.Add(new EfjValidationError() { Lvl=ValidationErrorLevel.CRITICAL, Message="Hiba az efj_adatok szekcióban"});
                throw new EfjAttributeException("Hiba az efj_adatok szekcióban", ex);
            }
            foreach(EfjManifest efjManifest in Manifests)
            {
                try
                {
                    builder.Append("<jegyzek_adat>\n");
                    builder = efjManifest.SerializeXml(builder, validation_errors);
                    builder.Append("</jegyzek_adat>\n");
                }
                catch (Exception ex)
                {
                    log.Error("Hiba a jegyzék_adato szekcióban", ex);
                    validation_errors.Add(new EfjValidationError() { Lvl = ValidationErrorLevel.CRITICAL, Message = "Hiba az efj_adatok szekcióban" });
                    throw new EfjAttributeException("Hiba az efj_adatok szekcióban", ex);
                }
            }
            builder.Append("</jegyzek_adatok>\n");
            return builder;
        }
    }
}
