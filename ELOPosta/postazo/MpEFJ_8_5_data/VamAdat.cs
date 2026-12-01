using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.postazo.MpEFJ_8_5_data
{
    public class VamAdat : IMpXmlExport
    {

        /// <summary>
        /// Mezőnév:		aru_db
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		1-4 karakter
        /// Felépítése:		számjegyek(0…9)
        /// Értelmezése: 	Ismétlődő áru darabszáma
        /// </summary>
        [Efj(MinLength = 1, MaxLength = 4)]
        public int? Aru_db { get; set; }

        /// <summary>
        /// Mezőnév:		aru_nev
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		1-100 karakter
        /// Felépítése:		
        /// Értelmezése: 	Ismétlődő áru megnevezése
        /// </summary>
        [Efj(MaxLength = 100)]
        public string Aru_nev { get; set; }

        /// <summary>
        /// Mezőnév:		aru_ertek
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		1-9 karakter
        /// Felépítése:		számjegyek(0…9)
        /// Értelmezése: 	Ismétlődő áru darabonkénti értéke
        /// </summary>
        [Efj(MaxLength = 9)]
        public int? Aru_ertek { get; set; }

        /// <summary>
        /// Mezőnév:		vam_tarifakod
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		0-10 karakter
        /// Felépítése:		számjegyek(0…9)
        /// Értelmezése: 	Ismétlődő áru min. 6 jegyű harmonizált vám tarifakódja
        /// </summary>
        [Efj(MaxLength = 10)]
        public string Vam_tarifakod { get; set; }

        /// <summary>
        /// Mezőnév:		aru_orszag
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		2 karakter
        /// Felépítése:		
        /// Értelmezése: 	Ismétlődő áru származása
        /// </summary>
        [Efj(MinLength = 1, MaxLength = 2, UseDescription = false)]
        public string Aru_orszag { get; set; }

        /// <summary>
        /// 3.9.6	A vámáru súlya
        /// Mezőnév:		aru_suly
        /// Kötelezőség: 		Opcionális
        /// Adathossz: 		1-10 karakter
        /// Felépítése:		számjegyek(0…9)
        /// Értelmezése: 	Ismétlődő áru megnevezése
        /// </summary>
        [Efj(MaxLength = 10)]
        public long? Aru_suly { get; set; }

        public override StringBuilder SerializeXml(StringBuilder builder, List<EfjValidationError> validation_errors)
        {
            builder = AppendXmlData("aru_db", "Aru_db", builder, validation_errors);
            builder = AppendXmlData("aru_nev", "Aru_nev", builder, validation_errors);
            builder = AppendXmlData("aru_ertek", "Aru_ertek", builder, validation_errors);
            builder = AppendXmlData("vam_tarifakod", "Vam_tarifakod", builder, validation_errors);
            builder = AppendXmlData("aru_orszag", "Aru_orszag", builder, validation_errors);
            builder = AppendXmlData("aru_suly", "Aru_suly", builder, validation_errors);
            return builder;
        }
    }
}
