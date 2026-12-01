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
    /// 3.5.	Belföldi tételek / Egyedileg nyilvántartott tétel szekció
    /// </summary>
    public class RegisteredInlandsEnvelope : IMpXmlExport, IEnvelope
    {
        public RegisteredInlandsEnvelope()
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
        /// Mezőnév:		azonosito
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		16 db karakter
        /// Felépítése:		Előre definiált, lásd melléklet
        /// Értelmezése:  		Az azonosító töltése szerződéses ügyfelelek esetén kötelező.
        /// </summary>
        [Efj(Required = true, MaxLength = 16, MinLength = 16)]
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
        /// Mezőnév:		eny_osszeg
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 9 db karakter
        /// Felépítése:		1-n.pozíció: számjegyek
        /// Értelmezése: 		Értéknyilvánítás többletszolgáltatás(K_ENY) esetén kötelező
        /// </summary>
        public int Eny_osszeg { get; set; }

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
        /// Mezőnév:		kezb_mod
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		2 karakter
        /// Felépítése:		Előre definiált
        /// Értelmezése: 		A mező adattartalma később kerül deffiniálásra.
        /// </summary>
        [Efj(Required = false, MaxLength = 2, MinLength = 2)]
        [JsonIgnore] public EnvelopeAttribute Kezb_mod { get; set; }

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
        /// Adathossz: 		max. 13 karakter
        /// Felépítése:		lásd melléklet
        /// Értelmezése: 		A címzett telefonszáma
        /// </summary>
        [Efj(Required = false, MaxLength = 13)]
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
        /// Mezőnév:		sajat_azonosito
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 50 karakter
        /// Felépítése:		
        /// Értelmezése: 		Saját azonosító, megjegyzés
        /// </summary>
        [Efj(Required = false, MaxLength = 50)]
        public string Sajat_azonosito { get; set; }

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

        /// <summary>
        /// Mezőnév:		tv_mod
        /// Kötelezőség: 		Opcionális, K_TEV különszolgáltatás esetén kötelező
        /// Adathossz: 		1 karakter
        /// Felépítése:		Előre definiált
        /// Értelmezése: 		Tértivevény visszaküldési módja:
        ///             1. papír nyomtatása 
        ///             2. FTP szerver 
        ///             3. e-mail-ben küldünk egy linket
        ///             4. hivatali kapu
        ///             5. posta.hu 
        ///     
        /// </summary>
        [Efj(Required = false, MaxLength = 1)]
        [JsonIgnore] public EnvelopeAttribute Tv_mod { get; set; }

        /// <summary>
        /// Mezőnév:		tv_sajat_jelzes
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 50 karakter
        /// Felépítése:		
        /// Értelmezése: 	A kézbesítési igazoláson kerül megjelenítésre az Ügyfél saját jelzése rovatban,
        /// </summary>
        [Efj(Required = false, MaxLength = 50)]
        public string Tv_sajat_jelzes { get; set; }

        /// <summary>
        /// Mezőnév:		tv_vonalkod
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max 20 karakter
        /// Felépítése:		
        /// Értelmezése: 	A kézbesítési igazoláson kerül megjelenítésre az Ügyfél saját jelzése rovatban,
        /// </summary>
        [Efj(Required = false, MaxLength = 20)]
        public string Tv_vonalkod { get; set; }

        /// <summary>
        /// Mezőnév:		tv_vonalkod_tipus
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		1 karakter
        /// Felépítése:		Előre definiált
        /// Értelmezése: 	Az előző pontban megadott adat megjelenési formátuma.Támogatott vonalkód típusok: 
        /// 1.	Code 128, 
        /// 2.	Code 39 
        /// 3.	QR.
        /// </summary>
        [Efj(Required = false, MaxLength = 1)]
        [JsonIgnore] public EnvelopeAttribute Tv_vonalkod_tipus { get; set; }

        /// <summary>
        /// Mezőnév:		hiv_iratszam
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max 50 karakter
        /// Felépítése:		
        /// Értelmezése: 	    Az ügyfél által használt, az ügyet egyedileg azonosító sorszám.
        ///                     A kézbesítési igazoláson kerül megjelenítésre az Ügyfél saját 
        ///                     jelzése rovatban,
        /// </summary>
        [Efj(Required = false, MaxLength = 50)]
        public string Hiv_iratszam { get; set; }

        /// <summary>
        /// Mezőnév:		hiv_irat_fajta
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max 50 karakter
        /// Felépítése:		
        /// Értelmezése: 	 Az ügyfél működéséhez kapcsolódó, a küldemény információs tartalmához 
        ///                  illeszkedő irattípus.A kézbesítési igazoláson kerül megjelenítésre az 
        ///                  Ügyfél saját jelzése rovatban
        /// </summary>
        [Efj(Required = false, MaxLength = 50)]
        public string Hiv_irat_fajta { get; set; }

        /// <summary>
        /// Mezőnév:		hiv_ertesito
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max 10 karakter
        /// Felépítése:		Előre definiált
        /// Értelmezése: 	Hivatalos irat esetén kötelező.
        /// 
        ///                 Kizárólag hivatalos iratnál, a címzett 
        ///                 távolléte esetén otthagyandó értesítés száma/betűjele.Kézbesítéshez 
        ///                 szükséges információ, ügyfélnek visszaadni nem kell. Előre definiált 
        ///                 készletből választhat az ügyfél. Lehetséges értékek: 
        ///                 A/1., A/1/SK., A/2., A/3., A/4., A/5., A/6., A/7., A/7/2., A/8., A/9., A/10., A/10/SK.
        ///                 Csak egyféle lehet.
        /// </summary>
        [Efj(Required = false, MaxLength = 10)]
        [JsonIgnore] public EnvelopeAttribute Hiv_ertesito { get; set; }

        public override StringBuilder SerializeXml(StringBuilder builder, List<EfjValidationError> validation_errors)
        {
            builder = AppendXmlData("sorszam", "Sorszam", builder, validation_errors);
            builder = AppendXmlData("azonosito", "Azonosito", builder, validation_errors);
            builder = AppendXmlData("alapszolg", "Alapszolg", builder, validation_errors);
            builder = AppendXmlData("suly", "Suly", builder, validation_errors);
            if (Kulonszolgok != null && Kulonszolgok.Count > 0)
            {
                string kulonszolgok_str = string.Join(",",
                    Kulonszolgok.Where(x => x != null && x.MPValue != null).Select(x => x.MPValue).Distinct());
                builder = builder.Append($"<kulonszolgok>{kulonszolgok_str}</kulonszolgok>");
            }
            if (Vakok_irasa)
                builder.Append($"<vakok_irasa>1</vakok_irasa>");
            if (Eny_osszeg>0)
                builder = AppendXmlData("eny_osszeg", "Eny_osszeg", builder, validation_errors);
            builder = AppendXmlData("kezelesi_mod", "Kezelesi_mod", builder, validation_errors);
            builder = AppendXmlData("meret", "Meret", builder, validation_errors);
            builder = AppendXmlData("kezb_mod", "Kezb_mod", builder, validation_errors);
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
            builder = AppendXmlData("cimzett_email", "Cimzett_email", builder, validation_errors);
            builder = AppendXmlData("cimzett_telefon", "Cimzett_telefon", builder, validation_errors);
            if (Dij > 0)
                builder = AppendXmlData("dij", "Dij", builder, validation_errors);
            builder = AppendXmlData("sajat_azonosito", "Sajat_azonosito", builder, validation_errors);
            if (Gepre_alkalmassag)
                builder.Append($"<gepre_alkalmassag>G</gepre_alkalmassag>");
            builder = AppendXmlData("tv_mod", "Tv_mod", builder, validation_errors);
            builder = AppendXmlData("tv_sajat_jelzes", "Tv_sajat_jelzes", builder, validation_errors);
            builder = AppendXmlData("tv_vonalkod", "Tv_vonalkod", builder, validation_errors);
            builder = AppendXmlData("tv_vonalkod_tipus", "Tv_vonalkod_tipus", builder, validation_errors);
            builder = AppendXmlData("hiv_iratszam", "Hiv_iratszam", builder, validation_errors);
            builder = AppendXmlData("hiv_irat_fajta", "Hiv_irat_fajta", builder, validation_errors);
            builder = AppendXmlData("hiv_ertesito", "Hiv_ertesito", builder, validation_errors);
            return builder;
        }

        public bool Validate(List<EfjValidationError> errors)
        {
            Kulonszolgok = new List<EnvelopeAttribute>(Kulonszolgok.Where(x => x != null && x.MPValue != null).Distinct());
            string msg = null;
            bool res = true;
            if (!MpUtil.TestInlandsTracknoCdv(Azonosito, out msg))
            {
                errors.Add(new EfjValidationError() { Lvl = ValidationErrorLevel.ERROR, Message = msg });
                res = false;
            }
            if (Gepre_alkalmassag)
            {
                if ("A_117_ULV".Equals(Alapszolg.MPValue))
                {
                    errors.Add(new EfjValidationError()
                    {
                        Lvl = ValidationErrorLevel.WARNING,
                        Message = "Gépre alkalmasság és A_117_ULV együttesen nem használható"
                    });
                    Gepre_alkalmassag = false;
                }
            }
            if (Kulonszolgok != null && Kulonszolgok.SingleOrDefault(x => "K_FEL".Equals(x.MPValue)) != null && !Gepre_alkalmassag)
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
                if (Kezelesi_mod != null) res.Add(Kezelesi_mod);
                if (Kezb_mod != null) res.Add(Kezb_mod);
                if (Tv_mod != null) res.Add(Tv_mod);
                if (Tv_vonalkod_tipus != null) res.Add(Tv_vonalkod_tipus);
                if (Hiv_ertesito != null) res.Add(Hiv_ertesito);
                return res;
            }
        }
    }
}
