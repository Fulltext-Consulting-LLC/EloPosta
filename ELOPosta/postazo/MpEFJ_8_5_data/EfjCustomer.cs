using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.postazo.MpEFJ_8_5_data
{
    /// <summary>
    /// 3.2.	ugyfel_adatok szekció
    /// </summary>
    class EfjCustomer : IMpXmlExport
    {
        public EfjCustomer()
        {
            Engedelyszam = "Bevizsgálás alatt";
        }

        /// <summary>
        /// used to Hash/Compare EfjCustomer records
        /// </summary>
        public string ExternalPartnerId { get; set; }

        /// <summary>
        /// Mezőnév:		felado_vevokod
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		10 karakter
        /// Felépítése:		1-10 pozíció: számjegyek(0…9)
        /// Értelmezése: 		Feladó(ügyfél) azonosító
        /// </summary>
        [Efj(MaxLength = 10, Required = true)]
        public string Felado_vevokod { get; set; }

        /// <summary>
        /// Mezőnév:		felado_megallapodas  
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		8 karakter
        /// Felépítése:		8 szám karakter, Kizárt karakterek: mező és rekordelválasztó karakter
        /// Értelmezése: 		A szerződésben szereplő megállapodásszám
        /// </summary>
        [Efj(MaxLength = 8, Required = true)]
        public string Felado_megallapodas { get; set; }

        /// <summary>
        /// Mezőnév:		felado_nev      
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		min.1 - max.150 karakter
        /// Felépítése:		Kizárt karakterek: mező és rekordelválasztó karakter
        /// Értelmezése: 	Természetes, vagy jogi személy elnevezése, melynek meg kell egyeznie a fizikai küldeményen 
        ///                 szereplő feladói névvel. (Ez az adat jelenik meg sikertelen kézbesítés esetén az értesítőn, 
        ///                 illetve a kézbesítési igazolás feladói adatok részén. )
        /// </summary>
        [Efj(MaxLength = 150, Required = true)]
        public string Felado_nev { get; set; }

        /// <summary>
        /// Mezőnév:		felado_irsz
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		4 karakter
        /// Felépítése:		1-4. Pozíció: számjegyek, Pl.: 1122
        /// Értelmezése: 		Feladó postai irányítószáma
        /// </summary>
        [Efj(MaxLength = 4, Required = true)]
        public string Felado_irsz { get; set; }

        /// <summary>
        /// Mezőnév:		felado_hely       
        /// Kötelezőség: 		Kötelező
        /// Adathossz: 		min. 2 db - max. 35 db karakter
        /// Felépítése:		Kizárt karakterek: mező és rekordelválasztó karakter
        /// Értelmezése: 		Feladó helység
        /// </summary>
        [Efj(MaxLength = 35, MinLength = 2, Required = true)]
        public string Felado_hely { get; set; }

        /// <summary>
        /// Mezőnév:		felado_kozelebbi_cim
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 60 db karakter
        /// Felépítése:		
        /// Értelmezése: 	Vagy a közelebbi cím egyben(pl.Kossuth tér 2), vagy a bontott cím megadása kötelező.
        ///                 A fizikai küldeményen feltüntetett visszaküldési címmel meg kell egyeznie.
        /// </summary>
        [Efj(MaxLength = 60, Required = false)]
        public string Felado_kozelebbi_cim { get; set; }

        /// <summary>
        /// Mezőnév:		felado_kozterulet_nev
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 80 db karakter
        /// Felépítése:		
        /// Értelmezése: 		Feladó közterület név(pl.: Petőfi, HRSZ123456)
        /// </summary>
        [Efj(MaxLength = 80, Required = false)]
        public string Felado_kozterulet_nev { get; set; }

        /// <summary>
        /// Mezőnév:		felado_kozterulet_jelleg
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 80 db karakter
        /// Felépítése:		
        /// Értelmezése: 		Közterület jellege(pl.: utca, út, tér)
        /// </summary>
        [Efj(MaxLength = 80, Required = false)]
        public string Felado_kozterulet_jelleg { get; set; }

        /// <summary>
        /// Mezőnév:		felado_hazszam
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 30 db karakter
        /// </summary>
        [Efj(MaxLength = 30, Required = false)]
        public string Felado_hazszam { get; set; }

        /// <summary>
        /// Mezőnév:		felado_epulet
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 		Feladó épület(pl.: B épület)
        /// </summary>
        [Efj(MaxLength = 10, Required = false)]
        public string Felado_epulet { get; set; }

        /// <summary>
        /// Mezőnév:		felado_lepcsohaz
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 		Feladó lépcsőház(pl.: B lépcsőház)
        /// </summary>
        [Efj(MaxLength = 10, Required = false)]
        public string Felado_lepcsohaz { get; set; }

        /// <summary>
        /// Mezőnév:		felado_emelet
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 		Feladó emelet
        /// </summary>
        [Efj(MaxLength = 10, Required = false)]
        public string Felado_emelet { get; set; }

        /// <summary>
        /// Mezőnév:		felado_ajto
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 		Feladó ajtószám
        /// </summary>
        [Efj(MaxLength = 10, Required = false)]
        public string Felado_ajto { get; set; }

        /// <summary>
        /// Mezőnév:		felado_postafiok
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 		Feladó postafiók száma
        /// </summary>
        [Efj(MaxLength = 10, Required = false)]
        public string Felado_postafiok { get; set; }

        /// <summary>
        /// Mezőnév:		felado_cim_id
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		1-10 pozíció: számjegy
        /// Értelmezése: 		Feladói cím azonosítója
        /// </summary>
        [Efj(MaxLength = 10, Required = false)]
        public string Felado_cim_id { get; set; }

        /// <summary>
        /// Mezőnév:		kezdoallas
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		1-10 pozíció: számjegy Pl.: 112267 vezető 0 nélkül
        /// Értelmezése: 	Bérmentesítő géppel történő feladás esetén kötelező. 
        ///                 Ha van záróállás, akkor kötelező.
        /// </summary>
        [Efj(MaxLength = 10, Required = false)]
        public long? Kezdoallas { get; set; }

        /// <summary>
        /// Mezőnév:		zaroallas
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		1-10 pozíció: számjegy Pl.: 112267 vezető 0 nélkül
        /// Értelmezése: 		Bérmentesítő géppel történő feladás esetén kötelező.
        ///                     Ha van kezdőállás, akkor kötelező.
        /// </summary>
        [Efj(MaxLength = 10, Required = false)]
        public long? Zaroallas { get; set; }

        /// <summary>
        /// Mezőnév:		engedelyszam
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 100 karakter
        /// Felépítése:	Több azonosító esetén vesszővel kell elválasztani egymástól, alfanumerikus karakter megengedett.
        /// Értelmezése: 		A posta által megadott Bevizsgálási engedély száma
        /// </summary>
        [Efj(MaxLength = 100, Required = false)]
        public string Engedelyszam { get; set; }

        /// <summary>
        /// Mezőnév:		felado_email
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		min. 6 db - max. 60 db karakter
        /// Felépítése:		lásd melléklet
        /// Értelmezése: 		A feladó email címe
        /// </summary>
        [Efj(MaxLength = 60, MinLength = 6, Required = false)]
        public string Felado_email { get; set; }

        /// <summary>
        /// Mezőnév:		felado_telefon
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 13 karakter
        /// Felépítése:		lásd melléklet
        /// Értelmezése: 		A feladó telefonszáma
        /// </summary>
        [Efj(MaxLength = 13, Required = false)]
        public string Felado_telefon { get; set; }

        /// <summary>
        /// Mezőnév:		varhato_feladas_posta
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max.6 karakter
        /// Felépítése:		Előre definiált értékkel
        /// Értelmezése: 	Tervezett feladási hely, a választható adatok későbbi fejlesztéskor kerülnek megadásra.
        /// </summary>
        [Efj(MaxLength = 6, Required = false)]
        public string Varhato_feladas_posta { get; set; }

        /// <summary>
        /// Mezőnév:		varhato_feladas_datum
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		6 karakter
        /// Felépítése:		ééhhnn
        /// Értelmezése: 		Feladás tervezett időpontja, előrejelzés esetén kötelező.
        /// </summary>
        [Efj(MaxLength = 6, Required = false)]
        public DateTime? Varhato_feladas_datum { get; set; }
        [Efj(MaxLength = 6, Required = false)]
        public string Varhato_feladas_datum_xml
        {
            get
            {
                return MpUtil.FormatIdopont6(Varhato_feladas_datum);
            }
        }

        /// <summary>
        /// Mezőnév:		felado_megjegyzes
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max.50 karakter
        /// Felépítése:		
        /// Értelmezése: 		Feladó szabadon töltheti, pl.: a feladási adatokat tartalmazó file neve
        /// </summary>
        [Efj(MaxLength = 50, Required = false)]
        public string Felado_megjegyzes { get; set; }

        /// <summary>
        /// Mezőnév:		konszolidator_feladas
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		1 karakter
        /// Felépítése:		Előre definiált, értéke: I vagy N
        /// Értelmezése: 	Amennyiben konszolidátoros a feladás „I” értéket kell megadni, az üres mező értelmezése „N”
        /// </summary>
        [Efj(MaxLength = 1, Required = false)]
        public bool Konszolidator_feladas { get; set; }

        /// <summary>
        /// Mezőnév:		teruleti_tarifa
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		4 karakter
        /// Felépítése:		Előre definiált: TERT
        /// Értelmezése: 		Területi tarifa esetén kötelező
        /// </summary>
        [Efj(MaxLength = 4, Required = false)]
        public bool Teruleti_tarifa { get; set; }

        /// <summary>
        /// Mezőnév:		tv_cimzett_nev
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max.150 karakter
        /// Felépítése:		
        /// Értelmezése: 	Papír alapú tértivevény nyomtatvány visszaküldési címe abban az 
        ///                 esetben, ha NEM azonos, mint a feladó címe(csak belföldi 
        ///                 küldemény esetén tölthető).
        /// </summary>
        [Efj(MaxLength = 150, Required = false)]
        public string Tv_cimzett_nev { get; set; }

        /// <summary>
        /// Mezőnév:		tv_cimzett_irsz
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		4 karakter
        /// Felépítése:		1.-4. Pozíció: számjegyek, Pl.  1122
        /// Értelmezése: 	Papír alapú tértivevény nyomtatvány visszaküldési címe abban 
        ///                 az esetben, ha NEM azonos, mint a feladó címe(csak belföldi 
        ///                 küldemény esetén tölthető).
        /// </summary>
        [Efj(MaxLength = 4, Required = false)]
        public string Tv_cimzett_irsz { get; set; }

        /// <summary>
        /// Mezőnév:		tv_cimzett_hely       
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		min. 2 db - max. 35 db karakter
        /// Felépítése:		Kizárt karakterek: mező és rekordelválasztó karakter
        /// Értelmezése: 	Papír alapú tértivevény nyomtatvány visszaküldési címe abban 
        ///                 az esetben, ha NEM azonos, mint a feladó címe(csak belföldi 
        ///                 küldemény esetén tölthető).
        /// </summary>
        [Efj(MaxLength = 35, MinLength = 2, Required = false)]
        public string Tv_cimzett_hely { get; set; }

        /// <summary>
        /// Mezőnév:		tv_cimzett_kozelebbi_cim
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 60 db karakter
        /// Felépítése:		
        /// Értelmezése: 	Papír alapú tértivevény nyomtatvány visszaküldési címe abban 
        ///                 az esetben, ha NEM azonos, mint a feladó címe(csak belföldi 
        ///                 küldemény esetén tölthető).
        /// </summary>
        [Efj(MaxLength = 60, Required = false)]
        public string Tv_cimzett_kozelebbi_cim { get; set; }

        /// <summary>
        /// Mezőnév:		tv_cimzett_kozterulet_nev
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 80 db karakter
        /// Felépítése:		
        /// Értelmezése: 	Papír alapú tértivevény nyomtatvány visszaküldési címe abban 
        ///                 az esetben, ha NEM azonos, mint a feladó címe(csak belföldi 
        ///                 küldemény esetén tölthető).
        /// </summary>
        [Efj(MaxLength = 80, Required = false)]
        public string Tv_cimzett_kozterulet_nev { get; set; }

        /// <summary>
        /// Mezőnév:		tv_cimzett_kozterulet_jelleg
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 80 db karakter
        /// Felépítése:		
        /// Értelmezése: 	Papír alapú tértivevény nyomtatvány visszaküldési címe abban 
        ///                 az esetben, ha NEM azonos, mint a feladó címe(csak belföldi 
        ///                 küldemény esetén tölthető).
        /// </summary>
        [Efj(MaxLength = 80, Required = false)]
        public string Tv_cimzett_kozterulet_jelleg { get; set; }

        /// <summary>
        /// Mezőnév:		tv_cimzett_hazszam
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 30 db karakter
        /// Felépítése:		
        /// Értelmezése: 	Papír alapú tértivevény nyomtatvány visszaküldési címe abban 
        ///                 az esetben, ha NEM azonos, mint a feladó címe(csak belföldi 
        ///                 küldemény esetén tölthető).
        /// </summary>
        [Efj(MaxLength = 30, Required = false)]
        public string Tv_cimzett_hazszam {get; set;}

        /// <summary>
        /// Mezőnév:		tv_cimzett_epulet
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 	Papír alapú tértivevény nyomtatvány visszaküldési címe abban 
        ///                 az esetben, ha NEM azonos, mint a feladó címe(csak belföldi 
        ///                 küldemény esetén tölthető).
        /// </summary>
        [Efj(MaxLength = 10, Required = false)]
        public string Tv_cimzett_epulet { get; set; }

        /// <summary>
        /// Mezőnév:		tv_cimzett_lepcsohaz
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 	Papír alapú tértivevény nyomtatvány visszaküldési címe abban 
        ///                 az esetben, ha NEM azonos, mint a feladó címe(csak belföldi 
        ///                 küldemény esetén tölthető).
        /// </summary>
        [Efj(MaxLength = 10, Required = false)]
        public string Tv_cimzett_lepcsohaz { get; set; }

        /// <summary>
        /// Mezőnév:		tv_cimzett_emelet
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 		Feladó emelet(csak belföldi küldemény esetén tölthető).
        /// </summary>
        [Efj(MaxLength = 10, Required = false)]
        public string Tv_cimzett_emelet { get; set; }

        /// <summary>
        /// Mezőnév:		tv_cimzett_ajto
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 	Papír alapú tértivevény nyomtatvány visszaküldési címe abban 
        ///                 az esetben, ha NEM azonos, mint a feladó címe(csak belföldi 
        ///                 küldemény esetén tölthető).
        /// </summary>
        [Efj(MaxLength = 10, Required = false)]
        public string Tv_cimzett_ajto { get; set; }

        /// <summary>
        /// Mezőnév:		tv_cimzett_postafiok
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		max. 10 db karakter
        /// Felépítése:		
        /// Értelmezése: 	Papír alapú tértivevény nyomtatvány visszaküldési címe abban 
        ///                 az esetben, ha NEM azonos, mint a feladó címe(csak belföldi 
        ///                 küldemény esetén tölthető).
        /// </summary>
        [Efj(MaxLength = 10, Required = false)]
        public string Tv_cimzett_postafiok { get; set; }

        public override StringBuilder SerializeXml(StringBuilder builder, List<EfjValidationError> validation_errors)
        {
            builder = AppendXmlData("felado_vevokod", "Felado_vevokod", builder, validation_errors);
            builder = AppendXmlData("felado_megallapodas", "Felado_megallapodas", builder, validation_errors);
            builder = AppendXmlData("felado_nev", "Felado_nev", builder, validation_errors);
            builder = AppendXmlData("felado_irsz", "Felado_irsz", builder, validation_errors);
            builder = AppendXmlData("felado_hely", "Felado_hely", builder, validation_errors);
            builder = AppendXmlData("felado_kozelebbi_cim", "Felado_kozelebbi_cim", builder, validation_errors);
            builder = AppendXmlData("felado_kozterulet_nev", "Felado_kozterulet_nev", builder, validation_errors);
            builder = AppendXmlData("felado_kozterulet_jelleg", "Felado_kozterulet_jelleg", builder, validation_errors);
            builder = AppendXmlData("felado_hazszam", "Felado_hazszam", builder, validation_errors);
            builder = AppendXmlData("felado_epulet", "Felado_epulet", builder, validation_errors);
            builder = AppendXmlData("felado_lepcsohaz", "Felado_lepcsohaz", builder, validation_errors);
            builder = AppendXmlData("felado_emelet", "Felado_emelet", builder, validation_errors);
            builder = AppendXmlData("felado_ajto", "Felado_ajto", builder, validation_errors);
            builder = AppendXmlData("felado_postafiok", "Felado_postafiok", builder, validation_errors);
            builder = AppendXmlData("felado_cim_id", "Felado_cim_id", builder, validation_errors);
            if (Kezdoallas != null && Zaroallas != null)
            {
                builder = AppendXmlData("kezdoallas", "Kezdoallas", builder, validation_errors);
                builder = AppendXmlData("zaroallas", "Zaroallas", builder, validation_errors);
            }
            builder = AppendXmlData("engedelyszam", "Engedelyszam", builder, validation_errors);
            builder = AppendXmlData("felado_email", "Felado_email", builder, validation_errors);
            builder = AppendXmlData("felado_telefon", "Felado_telefon", builder, validation_errors);
            builder = AppendXmlData("varhato_feladas_posta", "Varhato_feladas_posta", builder, validation_errors);
            builder = AppendXmlData("varhato_feladas_datum", "Varhato_feladas_datum", builder, validation_errors);
            builder = AppendXmlData("felado_megjegyzes", "Felado_megjegyzes", builder, validation_errors);
            //Konszolidator_feladas
            if(Konszolidator_feladas)
            {
                builder = builder.Append("<konszolidator_feladas>I</konszolidator_feladas>/n");
            }
            //Teruleti_tarifa
            if (Teruleti_tarifa)
            {
                builder = builder.Append("<teruleti_tarifa>TERT</teruleti_tarifa>/n");
            }
            builder = AppendXmlData("tv_cimzett_nev", "Tv_cimzett_nev", builder, validation_errors);
            builder = AppendXmlData("tv_cimzett_irsz", "Tv_cimzett_irsz", builder, validation_errors);
            builder = AppendXmlData("tv_cimzett_hely", "Tv_cimzett_hely", builder, validation_errors);
            builder = AppendXmlData("tv_cimzett_kozelebbi_cim", "Tv_cimzett_kozelebbi_cim", builder, validation_errors);
            builder = AppendXmlData("tv_cimzett_kozterulet_nev", "Tv_cimzett_kozterulet_nev", builder, validation_errors);
            builder = AppendXmlData("tv_cimzett_kozterulet_jelleg", "Tv_cimzett_kozterulet_jelleg", builder, validation_errors);
            builder = AppendXmlData("tv_cimzett_hazszam", "Tv_cimzett_hazszam", builder, validation_errors);
            builder = AppendXmlData("tv_cimzett_epulet", "Tv_cimzett_epulet", builder, validation_errors);
            builder = AppendXmlData("tv_cimzett_lepcsohaz", "Tv_cimzett_lepcsohaz", builder, validation_errors);
            builder = AppendXmlData("tv_cimzett_emelet", "Tv_cimzett_emelet", builder, validation_errors);
            builder = AppendXmlData("tv_cimzett_ajto", "Tv_cimzett_ajto", builder, validation_errors);
            builder = AppendXmlData("tv_cimzett_postafiok", "Tv_cimzett_postafiok", builder, validation_errors);
            return builder;
        }

    }
}
