using ELOPosta.db.own;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.postazo.MpEFJ_8_5_data
{
    /// <summary>
    /// 3.3.	Belföldi tételek / Közönséges tétel szekció
    ///         Amennyiben a feladójegyzékben a közönséges tétel szekcióban szerepel küldemény, 
    ///         azonos aljegyzéken belül a közönséges azonosított tétel szekcióban nem lehet 
    ///         küldeményt rögzíteni.
    /// </summary>
    public class AggregatedInlandsEnvelope : IMpXmlExport, IEnvelope
    {
        public AggregatedInlandsEnvelope()
        {
            Darab = 1;
            Kulonszolgok = new List<EnvelopeAttribute>();
            Vakok_irasa = false;
        }

        public string Ugyfel_adatok { get; set; }
        /// <summary>
        /// Mezőnév:		sorszam
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		max. 6 db karakter
        /// Felépítése:		1.-n.pozíció: számjegyek(0…9)
        /// Értelmezése: 	Feladási tétel sorszáma, feladási tételenként 1-től kezdődően szigorúan egyesével növekvő
        /// </summary>
        [Efj(Required = true, MaxLength = 6)]
        public int Sorszam { get; set; }

        /// <summary>
        /// Mezőnév:		alapszolg
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		min. 7 db, max. 9 db karakter
        /// Felépítése:		Előre definiált, lásd melléklet
        /// Értelmezése: 		Küldeményfajta kódja
        /// </summary>
        [JsonIgnore]
        [Efj(Required = true, MinLength = 7, MaxLength = 9)]
        public EnvelopeAttribute Alapszolg { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_irsz
        /// Kötelezőség: 		Opcionális - csak területei alapú díjazásnál használható, a verzióban nem támogatott
        /// Adathossz: 		4 karakter
        /// Felépítése:		1-4. Pozíció: számjegyek, pl.: 1035
        /// Értelmezése: 		Irányítószám(területi alapú díjazás esetén kötelező)
        /// </summary>
        //[Efj(Required = false, MaxLength = 4)]
        //public string Cimzett_irsz { get; set; }

        /// <summary>
        /// Mezőnév:		suly
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		max. 5 db karakter
        /// Felépítése:		1-n.pozíció: számjegyek
        /// Értelmezése: 	A küldeményfajtára vonatkozó mindenkori díjszabás szerinti tömegtartományok felső határa grammban.
        /// </summary>
        [JsonIgnore]
        [Efj(Required = true, MaxLength = 5)]
        public EnvelopeAttribute Suly { get; set; }

        /// <summary>
        /// Mezőnév:		darab
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		1- 6 db karakter
        /// Felépítése:		1-n.pozíció: számjegyek
        /// Értelmezése: 		Küldemény darabszám
        /// </summary>
        [Efj(Required = true, MaxLength = 6)]
        public int Darab { get; set; }

        /// <summary>
        /// Mezőnév:		kulonszolgok
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		5 db karakter többletszolgáltatásonként
        /// Felépítése:		Előre definiált, lásd melléklet
        /// Értelmezése: 	Többletszolgáltatás esetén az adathossz legkevesebb 5 karakter
        /// (1 többletszolgáltatás kódja), több kód esetén egymástól vesszővel kell elválasztani.
        /// </summary>
        [Efj(Required = false)]
        [JsonIgnore] public List<EnvelopeAttribute> Kulonszolgok { get; set; }
        [JsonIgnore] public ulong? KulonszolgHash { get; set; }

        /// <summary>
        /// Mezőnév:		vakok_irasa
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		1 karakter
        /// Felépítése:		0 vagy 1
        /// Értelmezése: 	"1": vakok írása esetén kötelező, "0": nem vakok írása opcionális.
        /// </summary>
        [Efj(Required = false, MaxLength = 1)]
        public bool Vakok_irasa { get; set; }

        /// <summary>
        /// Mezőnév:		meret
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		1 karakter
        /// Felépítése:		Előre definiált
        /// Értelmezése: 		Küldeményméret jelzése: 0, 1 vagy L.Lásd melléklet
        /// </summary>
        [Efj(Required = false, MaxLength = 1)]
        [JsonIgnore] public EnvelopeAttribute Meret { get; set; }

        /// <summary>
        /// Mezőnév:		dij
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 9 db karakter
        /// Felépítése:		1-n.pozíció: számjegyek
        /// Értelmezése: 		Feladási díj
        /// </summary>
        [Efj(Required = false, MaxLength = 9)]
        public Int32? Dij { get; set; }

        /// <summary>
        /// Mezőnév:		gepre_alkalmassag
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		1 karakter
        /// Felépítése:		Előre definiált: G
        /// Értelmezése: 	Gépi feldolgozásra alkalmas küldemények jelölésére.
        ///                 K_FEL többletszolgáltatás esetén kötelező.
        ///                 Ha a többletszolgáltatások között szerepel a K_FEL, de a 
        ///                 „gepre_alkalmassag” mező nincs megadva, akkor a rendszer 
        ///                 a küldeményt hibásnak jelöli.Üzleti levél esetén 
        ///                 (A_117_ULV) a sor tiltott.
        /// </summary>
        [Efj(Required = false, MaxLength = 1)]
        public bool Gepre_alkalmassag { get; set; }

        [JsonIgnore]
        public ICollection<EnvelopeAttribute> AllAttributes
        {
            get
            {
                HashSet<EnvelopeAttribute> res = new HashSet<EnvelopeAttribute>(Kulonszolgok);
                if (Alapszolg != null) res.Add(Alapszolg);
                if (Meret != null) res.Add(Meret);
                if (Suly != null) res.Add(Suly);
                return res;
            }
        }

        public override StringBuilder SerializeXml(StringBuilder builder, List<EfjValidationError> validation_errors)
        {
            builder = AppendXmlData("sorszam", "Sorszam", builder, validation_errors);
            builder = AppendXmlData("alapszolg", "Alapszolg", builder, validation_errors);
            //builder = AppendXmlData("cimzett_irsz", "Cimzett_irsz", builder, validation_errors);
            builder = AppendXmlData("suly", "Suly", builder, validation_errors);
            builder = AppendXmlData("darab", "Darab", builder, validation_errors);
            if (Kulonszolgok != null && Kulonszolgok.Count > 0)
            {
                string kulonszolgok_str = string.Join(",",
                    Kulonszolgok.Where(x => x != null && x.MPValue != null).Select(x => x.MPValue).Distinct());
                builder = builder.Append($"<kulonszolgok>{kulonszolgok_str}</kulonszolgok>");
            }
            if (Vakok_irasa)
                builder.Append($"<vakok_irasa>1</vakok_irasa>");
            builder = AppendXmlData("meret", "Meret", builder, validation_errors);
            if (Dij > 0)
                builder = AppendXmlData("dij", "Dij", builder, validation_errors);
            if (Gepre_alkalmassag)
                builder.Append($"<gepre_alkalmassag>G</gepre_alkalmassag>");
            return builder;
        }

        public bool Validate(List<EfjValidationError> errors)
        {
            Kulonszolgok = new List<EnvelopeAttribute>(Kulonszolgok.Where(x => x != null && x.MPValue != null).Distinct());
            return true;
        }
    }
}
