using ELOPosta.db.own;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.postazo.MpEFJ_8_5_data
{
    /// <summary>
    /// 3.1.	efj_adatok szekció
    /// </summary>
    class EfjHead : IMpXmlExport
    {
        public EfjHead()
        {
            Xsd_verzio = "8.5";
        }

        /// <summary>
        /// Mezőnév:		efj_zaras
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		13 karakter
        /// Felépítése:		ééhhnn_óóppmm
        /// Értelmezése: 		EFJ zárás dátuma és időpontja
        /// </summary>
        [Efj(Required = true, MinLength = 13, MaxLength = 13)]
        public DateTime Efj_zaras { get; set; }

        /// <summary>
        /// Mezőnév:		efj_szoftver
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		max. 50 karakter
        /// Felépítése:		alfanumerikus karakter
        /// Értelmezése: 		Az elektronikus feladójegyzéket készítő neve, a szoftver neve és verziószáma
        /// </summary>
        [Efj(Required = true, MinLength = 1, MaxLength = 50)]
        public String Efj_szoftver { get; set; }
        /// <summary>
        /// Mezőnév:		efj_tipus
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		1 karakter
        /// Felépítése:		Előre definiált: E vagy F(üres esetén F)
        /// Értelmezése: 		Feladás vagy előrejelzés típusú jegyzék beazonosítására szolgáló mező.
        /// </summary>
        [Efj(Required = false, MaxLength = 1)]
        public EnvelopeAttribute Efj_tipus { get; set; }
        /// <summary>
        /// Mezőnév:		efj_gyartokod
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 4 karakter
        /// Felépítése:		1.-n.pozíció: számjegyek(0…9)
        /// Értelmezése: 		Pl.nyomdák kódja, ha több megállapodásra is szállít.
        /// </summary>
        [Efj(Required = false, MaxLength = 4)]
        public string Efj_gyartokod { get; set; }
        /// <summary>
        ///  Mezőnév:		efj_pre_id
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 30 karakter
        /// Felépítése:		alfanumerikus karakter
        /// Értelmezése: 	efj_tipus „E” értéke esetén töltendő, értéke az előrejelzéses állomány beküldésekor visszakapott IKR-es EFJ-azonosító.
        /// </summary>
        [Efj(Required = false, MaxLength = 30)]
        public string Efj_pre_id { get; set; }
        /// <summary>
        /// Mezőnév:		xsd_verzio
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		min 3, max 7 karakter
        /// Felépítése:		szánjegyek „.” karakterrel elválasztva
        /// Értelmezése: 	EFJ műszaki specifikáció verziószáma.pl: „8.0”. 
        /// </summary>
        [Efj(Required = true, MinLength = 3, MaxLength = 7)]
        public string Xsd_verzio { get; set; }

        [Efj(Required = true, MinLength = 13, MaxLength = 13)]
        public string Efj_zaras_xml
        {
            get
            {
                return MpUtil.FormatIdopont(Efj_zaras);
            }
        }

        public override StringBuilder SerializeXml(StringBuilder builder, List<EfjValidationError> validation_errors)
        {
            builder = AppendXmlData("efj_zaras", "Efj_zaras_xml", builder, validation_errors);
            builder = AppendXmlData("efj_szoftver", "Efj_szoftver", builder, validation_errors);
            builder = AppendXmlData("efj_tipus", "Efj_tipus", builder, validation_errors);
            builder = AppendXmlData("efj_gyartokod", "Efj_gyartokod", builder, validation_errors);
            builder = AppendXmlData("efj_pre_id", "Efj_pre_id", builder, validation_errors);
            builder = AppendXmlData("xsd_verzio", "Xsd_verzio", builder, validation_errors);
            return builder;
        }

    }
}
