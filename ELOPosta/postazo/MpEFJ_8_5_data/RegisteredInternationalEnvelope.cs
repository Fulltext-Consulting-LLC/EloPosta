using ELOPosta.db.own;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.postazo.MpEFJ_8_5_data
{
    public class RegisteredInternationalEnvelope : IMpXmlExport, IEnvelope
    {
        public string Ugyfel_adatok { get; set; }

        public RegisteredInternationalEnvelope()
        {
            Kulonszolgok = new List<EnvelopeAttribute>();
            Dokumentumok = new List<VamDokumentum>();
            VamAdatok = new List<VamAdat>();
        }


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
        /// Mezőnév:		azonosito
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		16 db karakter
        /// Felépítése:		Előre definiált, lásd melléklet
        /// Értelmezése:  		Az azonosító töltése szerződéses ügyfelelek esetén kötelező.
        /// </summary>
        [Efj(Required = true, MaxLength = 13, MinLength = 13)]
        public string Azonosito { get; set; }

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
        /// Mezőnév:		orszagkod
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		2 karakter
        /// Felépítése:		Előre definiált, lásd melléklet
        /// Értelmezése: 	viszonylat vagy az országkód megadása kötelező.
        /// </summary>
        [Efj(Required = false, MaxLength = 2, MinLength = 2)]
        public string Orszagkod { get; set; }


        /// <summary>
        /// Mezőnév:		suly
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		max. 5 db karakter
        /// Felépítése:		1-n.pozíció: számjegyek
        /// Értelmezése: 	A küldeményfajtára vonatkozó mindenkori díjszabás szerinti tömegtartományok felső határa grammban.
        /// </summary>
        [Efj(Required = true, MaxLength = 5)]
        [JsonIgnore] public EnvelopeAttribute Suly { get; set; }


        /// <summary>
        /// Mezőnév:		kulonszolgok
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		5 db karakter többletszolgáltatásonként
        /// Felépítése:		Előre definiált, lásd melléklet
        /// Értelmezése: 	Többletszolgáltatás esetén az adathossz legkevesebb 5 karakter(1 többletszolgáltatás kódja), 
        ///                 több kód esetén egymástól vesszővel kell elválasztani.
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
        /// Mezőnév:		uv_osszeg
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 9 db karakter
        /// Felépítése:		1-n.pozíció: számjegyek
        /// Értelmezése: 	Az utánvétel összege(egész szám).
        /// </summary>
        [Efj(Required = false, MaxLength = 9)]
        public int? Uv_osszeg { get; set; }

        /// <summary>
        /// Mezőnév:		uv_devizanem
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		3 db karakter
        /// Felépítése:		Előre definiált
        /// Értelmezése: 	Utánvétel esetén kötelező, ha ki van töltve, akkor a lehetséges értékei: HUF; EUR; USD
        /// </summary>
        [Efj(Required = false, MaxLength = 3)]
        [JsonIgnore] public EnvelopeAttribute Uv_devizanem { get; set; }

        /// <summary>
        /// Mezőnév:		eny_osszeg
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 9 db karakter
        /// Felépítése:		1-n.pozíció: számjegyek
        /// Értelmezése: 		Értéknyilvánítás többletszolgáltatás(K_ENY) esetén kötelező
        /// </summary>
        [Efj(Required = false, MaxLength = 9)]
        public int? Eny_osszeg { get; set; }

        /// <summary>
        /// Mezőnév:		kezelesi_mod
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		1 karakter
        /// Felépítése:		Előre definiált, lásd melléklet
        /// Értelmezése: 		Csak értéknyilvánítás esetében használható.
        /// </summary>
        [Efj(Required = false, MaxLength = 1)]
        [JsonIgnore] public EnvelopeAttribute Kezelesi_mod { get; set; }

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
        /// Adathossz: 		10 karakter
        /// Felépítése:		
        /// Értelmezése: 		Amennyiben az adott országban nincs irányítószám, az érték kötelezően 0
        /// </summary>
        [Efj(Required = true, MaxLength = 10)]
        public string Cimzett_irsz { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_hely
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		min. 2 db, max. 60 db karakter
        /// Felépítése:		
        /// Értelmezése: 		Település neve, pl.: Budapest
        /// </summary>
        [Efj(Required = true, MaxLength = 60, MinLength = 2)]
        public string Cimzett_hely { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_kozelebbi_cim
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		min. 2 db - max. 60 db karakter
        /// Felépítése:		
        /// Értelmezése: 	Vagy a közelebbi cím egyben(pl.Kossuth tér 2), vagy a bontott cím megadása kötelező.
        /// </summary>
        [Efj(Required = false, MaxLength = 60, MinLength = 3)]
        public string Cimzett_kozelebbi_cim { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_email
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		min. 6 db - max. 60 db.karakter
        /// Felépítése:		lásd melléklet
        /// Értelmezése: 		A címzett email címe
        /// </summary>
        [Efj(Required = false, MaxLength = 60, MinLength = 6)]
        public string Cimzett_email { get; set; }

        /// <summary>
        /// Mezőnév:		cimzett_telefon
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 25 karakter
        /// Felépítése:		lásd melléklet
        /// Értelmezése: 		A címzett telefonszáma
        /// </summary>
        [Efj(Required = false, MaxLength = 25)]
        public string Cimzett_telefon { get; set; }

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
        /// Mezőnév:		potlapszam
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max 2 db karakter
        /// Felépítése:		1-n.pozíció: számjegyek
        /// Értelmezése: 		
        /// </summary>
        [Efj(Required = false, MaxLength = 2)]
        public int? Potlapszam { get; set; }

        /// <summary>
        /// Mezőnév:		sajat_azonosito
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 50 karakter
        /// Felépítése:		
        /// Értelmezése: 		Saját azonosító, megjegyzés
        /// </summary>
        [Efj(Required = false, MaxLength = 50)]
        public string Sajat_azonosito { get; set; }

        /// <summary>
        /// Mezőnév:		vam_ertek
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max 9 karakter
        /// Felépítése:		1-n.pozíció: számjegyek
        /// Értelmezése: 	 K_VER megadása kötelező, CN22, CN23-as nyomtatványokon található adatmezőknek megfelelően kell az adatokat megadni.
        /// </summary>
        [Efj(Required = false, MaxLength = 9)]
        public int? Vam_ertek { get; set; }

        /// <summary>
        /// Mezőnév:		export_eng
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max 50 karakter
        /// Felépítése:		alfanumerikus karakterek
        /// Értelmezése: 	K_VER megadása kötelező, CN22, CN23-as nyomtatványokon található adatmezőknek megfelelően kell az adatokat megadni.
        /// </summary>
        [Efj(Required = false, MaxLength = 50)]
        public string Export_eng { get; set; }


        /// <summary>
        /// Mezőnév:		valutanem
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		3 db karakter
        /// Felépítése:		Előre definiált
        /// Értelmezése: 	Lehetséges értékei: HUF, EUR; USD, K_VER megadása kötelező.CN22, CN23-as nyomtatványokon található adatmezőknek megfelelően kell az adatokat megadni.
        /// </summary>
        [Efj(Required = false, MaxLength = 3)]
        [JsonIgnore] public EnvelopeAttribute Valutanem { get; set; }

        /// <summary>
        /// Mezőnév:		aru_tartalom
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 50 karakter
        /// Felépítése:		
        /// Értelmezése: 	Tartalom leírása(célszerűen angol nyelven, vagy franciául, vagy a célország nyelvén), K_VER megadása kötelező.CN22, CN23-as nyomtatványokon található adatmezőknek megfelelően kell az adatokat megadni.
        /// </summary>
        [Efj(MaxLength = 50)]
        public string Aru_tartalom { get; set; }

        [Efj] public List<VamAdat> VamAdatok { get; set; }
        [Efj] public List<VamDokumentum> Dokumentumok { get; set; }

        public override StringBuilder SerializeXml(StringBuilder builder, List<EfjValidationError> validation_errors)
        {
            builder = AppendXmlData("sorszam", "Sorszam", builder, validation_errors);
            builder = AppendXmlData("azonosito", "Azonosito", builder, validation_errors);
            builder = AppendXmlData("alapszolg", "Alapszolg", builder, validation_errors);
            builder = AppendXmlData("orszagkod", "Orszagkod", builder, validation_errors);
            builder = AppendXmlData("suly", "Suly", builder, validation_errors);
            if (Kulonszolgok != null && Kulonszolgok.Count > 0)
            {
                string kulonszolgok_str = string.Join(",", 
                    Kulonszolgok.Where(x => x != null &&x.MPValue !=null ).Select(x => x.MPValue).Distinct());
                builder = builder.Append($"<kulonszolgok>{kulonszolgok_str}</kulonszolgok>");
            }
            if(Vakok_irasa)
                builder.Append($"<vakok_irasa>1</vakok_irasa>");
            builder = AppendXmlData("uv_osszeg", "Uv_osszeg", builder, validation_errors);
            builder = AppendXmlData("uv_devizanem", "Uv_devizanem", builder, validation_errors);
            if (Eny_osszeg > 0)
                builder = AppendXmlData("eny_osszeg", "Eny_osszeg", builder, validation_errors);
            builder = AppendXmlData("kezelesi_mod", "Kezelesi_mod", builder, validation_errors);
            builder = AppendXmlData("meret", "Meret", builder, validation_errors);
            builder = AppendXmlData("cimzett_nev", "Cimzett_nev", builder, validation_errors);
            builder = AppendXmlData("cimzett_irsz", "Cimzett_irsz", builder, validation_errors);
            builder = AppendXmlData("cimzett_hely", "Cimzett_hely", builder, validation_errors);
            builder = AppendXmlData("cimzett_kozelebbi_cim", "Cimzett_kozelebbi_cim", builder, validation_errors);
            builder = AppendXmlData("cimzett_email", "Cimzett_email", builder, validation_errors);
            builder = AppendXmlData("cimzett_telefon", "Cimzett_telefon", builder, validation_errors);
            if (Dij > 0)
                builder = AppendXmlData("dij", "Dij", builder, validation_errors);
            builder = AppendXmlData("potlapszam", "Potlapszam", builder, validation_errors);
            builder = AppendXmlData("sajat_azonosito", "Sajat_azonosito", builder, validation_errors);
            builder = AppendXmlData("vam_ertek", "Vam_ertek", builder, validation_errors);
            builder = AppendXmlData("export_eng", "Export_eng", builder, validation_errors);
            builder = AppendXmlData("valutanem", "Valutanem", builder, validation_errors);
            builder = AppendXmlData("aru_tartalom", "Aru_tartalom", builder, validation_errors);
            if (VamAdatok != null)
            {
                foreach( VamAdat vamAdat in VamAdatok )
                {
                    builder = builder.Append("<vam_adatok>");
                    builder = vamAdat.SerializeXml(builder, validation_errors);
                    builder = builder.Append("</vam_adatok>");
                }
            }
            if (Dokumentumok != null)
            {
                foreach(VamDokumentum vamDokumentum in Dokumentumok)
                {
                    builder = builder.Append("<documents>");
                    builder = vamDokumentum.SerializeXml(builder, validation_errors);
                    builder = builder.Append("</documents>");
                }
            }
            return builder;
        }

        public bool Validate(List<EfjValidationError> errors)
        {
            Kulonszolgok = new List<EnvelopeAttribute>(Kulonszolgok.Where(x => x != null && x.MPValue != null).Distinct());
            string msg = null;
            bool res = true;
            if (!MpUtil.TestInternationalTracknoCdv(Azonosito, out msg))
            {
                errors.Add(new EfjValidationError() { Lvl = ValidationErrorLevel.ERROR, Message = msg });
                res = false;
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
                if (Kezelesi_mod != null) res.Add(Kezelesi_mod);
                if (Valutanem != null) res.Add(Valutanem);
                if (Uv_devizanem != null) res.Add(Uv_devizanem);
                return res;
            }
        }
    }
}
