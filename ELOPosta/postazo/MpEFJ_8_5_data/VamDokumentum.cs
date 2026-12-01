using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.postazo.MpEFJ_8_5_data
{
    public class VamDokumentum : IMpXmlExport
    {
        /// <summary>
        /// Mezőnév:		engedely_szama
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		1-100 karakter
        /// Felépítése:		
        /// Értelmezése: 	Számla, egyéb dokumentum azonosítója(export engedély csak egyes árufajtáknál szükséges)
        /// </summary>
        [Efj(Required = false, MinLength = 1, MaxLength = 100)]
        public string Engedely_szama { get; set; }

        /// <summary>
        /// Mezőnév:		dok_nev
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		1-100 karakter
        /// Felépítése:		
        /// Értelmezése: 	Dokumentum szöveges leírása
        /// </summary>
        [Efj(Required = false, MinLength = 1, MaxLength = 100)]
        public string Dok_nev { get; set; }

        public override StringBuilder SerializeXml(StringBuilder builder, List<EfjValidationError> validation_errors)
        {
            builder = AppendXmlData("engedely_szama", "Engedely_szama", builder, validation_errors);
            builder = AppendXmlData("dok_nev", "Dok_nev", builder, validation_errors);
            return builder;
        }
    }
}
