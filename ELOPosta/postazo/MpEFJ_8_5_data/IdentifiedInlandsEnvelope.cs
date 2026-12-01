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
    /// 3.4.	Belföldi tételek / Közönséges azonosított tétel szekció
    /// Amennyiben a feladójegyzékben a közönséges azonosított tétel szekcióban szerepel küldemény, 
    /// azonos aljegyzéken belül a közönséges tétel szekcióban nem lehet küldeményt rögzíteni.
    /// </summary>
    public class IdentifiedInlandsEnvelope : IMpXmlExport, IEnvelope
    {
        public IdentifiedInlandsEnvelope()
        {
            Kulonszolgok = new List<EnvelopeAttribute>();
        }

        public string Ugyfel_adatok { get; set; }

        /// <summary>
        /// Mezőnév:		sorszam
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		max. 6 db karakter
        /// Felépítése:		1-n.pozíció: számjegyek(0…9)
        /// Értelmezése: 		Feladási tétel sorszáma.
        /// </summary>
        [Efj(Required = true, MaxLength = 6)]
        public int Sorszam { get; set; }

        /// <summary>
        /// Mezőnév:		alapszolg
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		min. 7 db, max. 9 db karakter
        /// Felépítése:		Előre definiált, lásd melléklet
        /// Értelmezése: 	Küldeményfajta kódja.
        /// </summary>
        [Efj(Required = true, MinLength = 7, MaxLength = 9)]
        [JsonIgnore] public EnvelopeAttribute Alapszolg { get; set; }

        /// <summary>
        /// Mezőnév:		azonosito
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		16 db karakter
        /// Felépítése:		Előre definiált, lásd melléklet
        /// Értelmezése:  		Az azonosító töltése szerződéses ügyfelelek esetén kötelező.
        /// </summary>
        [Efj(Required = true, MaxLength = 16, MinLength = 16)]
        public string Azonosito { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_nev
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		min.2, max.150 karakter
        /// Felépítése:		
        /// Értelmezése: 		Címzett neve
        /// </summary>
        [Efj(Required = true, MaxLength = 150, MinLength = 2)]
        public string Cimzett_nev { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_irsz
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		4 karakter
        /// Felépítése:		1-4. Pozíció: számjegyek, Pl.: 1122
        /// Értelmezése: 		Címzett postai irányítószáma
        /// </summary>
        [Efj(Required = true, MaxLength = 4, MinLength = 4)]
        public string Cimzett_irsz { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_hely
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		min. 2 db, max. 35 db karakter
        /// Felépítése:		
        /// Értelmezése: 		Település neve, pl.: Budapest
        /// </summary>
        [Efj(Required = true, MaxLength = 35, MinLength = 2)]
        public string Cimzett_hely { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_kozelebbi_cim
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		min. 3 db - max. 60 db karakter
        /// Felépítése:		
        /// Értelmezése: 	Vagy a közelebbi cím egyben(pl.Kossuth tér 2), vagy a bontott cím megadása kötelező.
        /// </summary>
        [Efj(Required = false, MaxLength = 60, MinLength = 3)]
        public string Cimzett_kozelebbi_cim { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_kozterulet_nev
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 80 db karakter
        /// Felépítése:		
        /// Értelmezése: 		pl.: Kossuth, HRSZ123456
        /// </summary>
        [Efj(Required = false, MaxLength = 80)]
        public string Cimzett_kozterulet_nev { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett _kozterulet_jelleg
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 80 db karakter
        /// Felépítése:		
        /// Értelmezése: 		pl.: tér
        /// </summary>
        [Efj(Required = false, MaxLength = 80)]
        public string Cimzett_kozterulet_jelleg { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett _hazszam
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 30 db karakter
        /// Felépítése:		
        /// Értelmezése: 	Házszám vagy helyrajzi számos cím esetén a helyrajzi szám.pl.: 2., 123456
        /// </summary>
        [Efj(Required = false, MaxLength = 30)]
        public string Cimzett_hazszam { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_epulet
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 		pl.: A
        /// </summary>
        [Efj(Required = false, MaxLength = 10)]
        public string Cimzett_epulet { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_lepcsohaz
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 		pl.: B
        /// </summary>
        [Efj(Required = false, MaxLength = 10)]
        public string Cimzett_lepcsohaz { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_emelet
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 		pl.: 3.
        /// </summary>
        [Efj(Required = false, MaxLength = 10)]
        public string Cimzett_emelet { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_ajto
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 		pl.: 4.
        /// </summary>
        [Efj(Required = false, MaxLength = 10)]
        public string Cimzett_ajto { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_postafiok
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 		pl.: 5.
        /// </summary>
        [Efj(Required = false, MaxLength = 10)]
        public string Cimzett_postafiok { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_cim_id
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 		pl.: 123456 (postai adatbázis alapján tölthető csak)
        /// </summary>
        [Efj(Required = false, MaxLength = 10)]
        public string Cimzett_cim_id { get; set; }

        /// <summary>
        /// Mezőnév:		suly
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		max. 5 db karakter
        /// Felépítése:		1-n.pozíció: számjegyek
        /// Értelmezése: 	A küldeményfajtára vonatkozó mindenkori díjszabás szerpublic inti tömegtartományok felső határa grammban.
        /// </summary>
        [Efj(Required = true, MaxLength = 5)]
        [JsonIgnore] public EnvelopeAttribute Suly { get; set; }

        /// <summary>
        /// Mezőnév:		kulonszolgok
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		5 db karakter többletszolgáltatásonként
        /// Felépítése:		Előre definiált, lásd melléklet
        /// Értelmezése: 	Többletszolgáltatás esetén az adathossz legkevesebb 5 karakter(1 többletszolgáltatás kódja), több kód esetén egymástól vesszővel kell elválasztani.
        /// </summary>
        [Efj(Required = false)]
        [JsonIgnore] public List<EnvelopeAttribute> Kulonszolgok { get; set; }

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
        public Int32 Dij { get; set; }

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


        public override StringBuilder SerializeXml(StringBuilder builder, List<EfjValidationError> validation_errors)
        {
            builder = AppendXmlData("sorszam", "Sorszam", builder, validation_errors);
            builder = AppendXmlData("alapszolg", "Alapszolg", builder, validation_errors);
            builder = AppendXmlData("azonosito", "Azonosito", builder, validation_errors);
            builder = AppendXmlData("cimzett_nev", "Cimzett_nev", builder, validation_errors);
            builder = AppendXmlData("cimzett_irsz", "Cimzett_irsz", builder, validation_errors);
            builder = AppendXmlData("cimzett_hely", "Cimzett_hely", builder, validation_errors);
            builder = AppendXmlData("cimzett_kozelebbi_cim", "Cimzett_kozelebbi_cim", builder, validation_errors);
            builder = AppendXmlData("cimzett_kozterulet_nev", "Cimzett_kozterulet_nev", builder, validation_errors);
            builder = AppendXmlData("cimzett_kozterulet_jelleg", "Cimzett_kozterulet_jelleg", builder, validation_errors);
            builder = AppendXmlData("cimzett_hazszam", "Cimzett_hazszam", builder, validation_errors);
            builder = AppendXmlData("cimzett_epulet", "Cimzett_epulet", builder, validation_errors);
            builder = AppendXmlData("cimzett_lepcsohaz", "Cimzett_lepcsohaz", builder, validation_errors);
            builder = AppendXmlData("cimzett_emelet", "Cimzett_emelet", builder, validation_errors);
            builder = AppendXmlData("cimzett_ajto", "Cimzett_ajto", builder, validation_errors);
            builder = AppendXmlData("cimzett_postafiok", "Cimzett_postafiok", builder, validation_errors);
            builder = AppendXmlData("cimzett_cim_id", "Cimzett_cim_id", builder, validation_errors);
            builder = AppendXmlData("suly", "Suly", builder, validation_errors);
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
            Kulonszolgok = new List<EnvelopeAttribute>( Kulonszolgok.Where(x => x != null && x.MPValue != null).Distinct() );
            string msg = null;
            bool res = true;
            if( !MpUtil.TestInlandsTracknoCdv(Azonosito, out msg) )
            {
                errors.Add(new EfjValidationError() { Lvl = ValidationErrorLevel.ERROR, Message = msg });
                res = false;
            }
            if(Gepre_alkalmassag)
            {
                if ("A_117_ULV".Equals(Alapszolg.MPValue))
                {
                    errors.Add(new EfjValidationError() {
                        Lvl = ValidationErrorLevel.WARNING,
                        Message = "Gépre alkalmasság és A_117_ULV együttesen nem használható"
                    });
                    Gepre_alkalmassag = false;
                }
            }
            if (Kulonszolgok.SingleOrDefault(x => "K_FEL".Equals(x.MPValue)) != null && !Gepre_alkalmassag)
            {
                errors.Add(new EfjValidationError()
                {
                    Lvl = ValidationErrorLevel.WARNING,
                    Message = "K_FEL különszolgáltatás esetén a Gépre alkalmasság jelzés kötelező"
                });
                Gepre_alkalmassag = true;
            }
            return res;
        }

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
    }
}
