using ELOPosta.db.own;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace ELOPosta.db
{
    /// <summary>
    /// to be used by install / uninstall
    /// </summary>
    public class DbInit 
    {
        /// <summary>
        /// Initial data fill
        /// </summary>
        public void Install()
        {
            // connect, create if not exists
            using (var db = new EloPostaContext())
            {
                EnvelopeAttributeType alapszolgT = db.EnvelopeAttributeTypes.SingleOrDefault(x => x.MPTypeName == "alapszolg");
                if (alapszolgT == null)
                {
                    alapszolgT = new EnvelopeAttributeType
                    {
                        MPTypeName = "alapszolg",
                        Description = "Alapszolgáltatások",
                        Active = true,
                        ExclusiveSelect = true,
                        Required = true
                    };
                    db.EnvelopeAttributeTypes.Add(alapszolgT);
                }
                EnvelopeAttributeType kulonszolgT = db.EnvelopeAttributeTypes.SingleOrDefault(x => x.MPTypeName == "kulonszolgok");
                if (kulonszolgT == null)
                {
                    kulonszolgT = new EnvelopeAttributeType
                    {
                        MPTypeName = "kulonszolgok",
                        Description = "Többletszolgáltatások",
                        Active = true,
                        ExclusiveSelect = false,
                        Required = false
                    };
                    db.EnvelopeAttributeTypes.Add(kulonszolgT);
                }
                EnvelopeAttributeType sulyT = db.EnvelopeAttributeTypes.SingleOrDefault(x => x.MPTypeName == "suly");
                if (sulyT == null)
                {
                    sulyT = new EnvelopeAttributeType
                    {
                        MPTypeName = "suly",
                        Description = "Súlykategória",
                        Active = true,
                        ExclusiveSelect = true,
                        Required = false
                    };
                    db.EnvelopeAttributeTypes.Add(sulyT);
                }
                EnvelopeAttributeType viszonlyatT = db.EnvelopeAttributeTypes.SingleOrDefault(x => x.MPTypeName == "viszonylat");
                if (viszonlyatT == null)
                {
                    viszonlyatT = new EnvelopeAttributeType
                    {
                        MPTypeName = "viszonylat",
                        Description = "Viszonylat",
                        Active = true,
                        ExclusiveSelect = false,
                        Required = false
                    };
                    db.EnvelopeAttributeTypes.Add(viszonlyatT);
                }
                EnvelopeAttributeType brailleT = db.EnvelopeAttributeTypes.SingleOrDefault(x => x.MPTypeName == "vakok_irasa");
                if (brailleT == null)
                {
                    brailleT = new EnvelopeAttributeType
                    {
                        MPTypeName = "vakok_irasa",
                        Description = "Vakok írása",
                        Active = true,
                        ExclusiveSelect = true,
                        Required = false
                    };
                    db.EnvelopeAttributeTypes.Add(brailleT);
                }
                EnvelopeAttributeType meretT = db.EnvelopeAttributeTypes.SingleOrDefault(x => x.MPTypeName == "meret");
                if (meretT == null)
                {
                    meretT = new EnvelopeAttributeType
                    {
                        MPTypeName = "meret",
                        Description = "Méret jelzése",
                        Active = true,
                        ExclusiveSelect = true,
                        Required = false
                    };
                    db.EnvelopeAttributeTypes.Add(meretT);
                }
                EnvelopeAttributeType kezelesi_modT = db.EnvelopeAttributeTypes.SingleOrDefault(x => x.MPTypeName == "kezelesi_mod");
                if (kezelesi_modT == null)
                {
                    kezelesi_modT = new EnvelopeAttributeType
                    {
                        MPTypeName = "kezelesi_mod",
                        Description = "Kezelési mód. Csak értéknyilvánítás esetében használható.",
                        Active = true,
                        ExclusiveSelect = true,
                        Required = false
                    };
                    db.EnvelopeAttributeTypes.Add(kezelesi_modT);
                }
                EnvelopeAttributeType kezb_modT = db.EnvelopeAttributeTypes.SingleOrDefault(x => x.MPTypeName == "kezb_mod");
                if (kezb_modT == null)
                {
                    kezb_modT = new EnvelopeAttributeType
                    {
                        MPTypeName = "kezb_mod",
                        Description = "A mező adattartalma később kerül deffiniálásra.",
                        Active = false,
                        ExclusiveSelect = true,
                        Required = false
                    };
                    db.EnvelopeAttributeTypes.Add(kezb_modT);
                }
                EnvelopeAttributeType tv_modT = db.EnvelopeAttributeTypes.SingleOrDefault(x => x.MPTypeName == "tv_mod");
                if (tv_modT == null)
                {
                    tv_modT = new EnvelopeAttributeType
                    {
                        MPTypeName = "tv_mod",
                        Description = "Tértivevény visszaküldési módja",
                        Active = false,
                        ExclusiveSelect = true,
                        Required = false
                    };
                    db.EnvelopeAttributeTypes.Add(tv_modT);
                }
                EnvelopeAttributeType tv_vonalkod_tipusT = db.EnvelopeAttributeTypes.SingleOrDefault(x => x.MPTypeName == "tv_vonalkod_tipus");
                if (tv_vonalkod_tipusT == null)
                {
                    tv_vonalkod_tipusT = new EnvelopeAttributeType
                    {
                        MPTypeName = "tv_vonalkod_tipus",
                        Description = "Tértivevény vonalkód megjelenési formátuma",
                        Active = true,
                        ExclusiveSelect = true,
                        Required = false
                    };
                    db.EnvelopeAttributeTypes.Add(tv_vonalkod_tipusT);
                }
                EnvelopeAttributeType hiv_ertesitoT = db.EnvelopeAttributeTypes.SingleOrDefault(x => x.MPTypeName == "hiv_ertesito");
                if (hiv_ertesitoT == null)
                {
                    hiv_ertesitoT = new EnvelopeAttributeType
                    {
                        MPTypeName = "hiv_ertesito",
                        Description = "Kizárólag hivatalos iratnál, a címzett távolléte esetén otthagyandó értesítés száma/betűjele",
                        Active = true,
                        ExclusiveSelect = true,
                        Required = false
                    };
                    db.EnvelopeAttributeTypes.Add(hiv_ertesitoT);
                }
                EnvelopeAttributeType valutanemT = db.EnvelopeAttributeTypes.SingleOrDefault(x => x.MPTypeName == "valutanem");
                if (valutanemT == null)
                {
                    valutanemT = new EnvelopeAttributeType
                    {
                        MPTypeName = "valutanem",
                        Description = "Lehetséges értékei: HUF, EUR; USD",
                        Active = true,
                        ExclusiveSelect = true,
                        Required = false
                    };
                    db.EnvelopeAttributeTypes.Add(valutanemT);
                }
                EnvelopeAttributeType efj_tipusT = db.EnvelopeAttributeTypes.SingleOrDefault(x => x.MPTypeName == "efj_tipus");
                if (efj_tipusT == null)
                {
                    efj_tipusT = new EnvelopeAttributeType
                    {
                        MPTypeName = "efj_tipus",
                        Description = "Feladás vagy előrejelzés típusú jegyzék beazonosítására szolgáló mező.",
                        Active = true,
                        ExclusiveSelect = true,
                        Required = false
                    };
                    db.EnvelopeAttributeTypes.Add(efj_tipusT);
                }

                //EnvelopeAttributeType orszagkodT = db.EnvelopeAttributeTypes.SingleOrDefault(x => x.MPTypeName == "orszagkod");
                //if (orszagkodT == null)
                //{
                //    orszagkodT = new EnvelopeAttributeType
                //    {
                //        MPTypeName = "orszagkod",
                //        Description = "Ország kód",
                //        Active = true,
                //        ExclusiveSelect = true,
                //        Required = false
                //    };
                //    db.EnvelopeAttributeTypes.Add(orszagkodT);
                //}

                //
                //
                //

                EnvelopeAttribute suly20 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == sulyT.Id && x.MPValue == "20");
                if (suly20 == null)
                {
                    suly20 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = sulyT,
                        MPValue = "20",
                        Active = true,
                        Description = "20g"
                    };
                    db.EnvelopeAttributes.Add(suly20);
                }

                EnvelopeAttribute suly50 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == sulyT.Id && x.MPValue == "50");
                if(suly50 == null)
                {
                    suly50 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = sulyT,
                        MPValue = "50",
                        Active = true,
                        Description = "50g"
                    };
                    db.EnvelopeAttributes.Add(suly50);
                }

                EnvelopeAttribute suly100 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == sulyT.Id && x.MPValue == "100");
                if (suly100 == null)
                {
                    suly100 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = sulyT,
                        MPValue = "100",
                        Active = true,
                        Description = "100g"
                    };
                    db.EnvelopeAttributes.Add(suly100);
                }

                EnvelopeAttribute suly150 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == sulyT.Id && x.MPValue == "150");
                if (suly150 == null)
                {
                    suly150 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = sulyT,
                        MPValue = "150",
                        Active = true,
                        Description = "150g"
                    };
                    db.EnvelopeAttributes.Add(suly150);
                }


                EnvelopeAttribute suly250 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == sulyT.Id && x.MPValue == "250");
                if (suly250 == null)
                {
                    suly250 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = sulyT,
                        MPValue = "250",
                        Active = true,
                        Description = "250g"
                    };
                    db.EnvelopeAttributes.Add(suly250);
                }

                EnvelopeAttribute suly500 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == sulyT.Id && x.MPValue == "500");
                if (suly500 == null)
                {
                    suly500 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = sulyT,
                        MPValue = "500",
                        Active = true,
                        Description = "500g"
                    };
                    db.EnvelopeAttributes.Add(suly500);
                }

                EnvelopeAttribute suly1000 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == sulyT.Id && x.MPValue == "1000");
                if (suly1000 == null)
                {
                    suly1000 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = sulyT,
                        MPValue = "1000",
                        Active = true,
                        Description = "1000g"
                    };
                    db.EnvelopeAttributes.Add(suly1000);
                }

                EnvelopeAttribute suly1500 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == sulyT.Id && x.MPValue == "1500");
                if (suly1500 == null)
                {
                    suly1500 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = sulyT,
                        MPValue = "1500",
                        Active = true,
                        Description = "1500g"
                    };
                    db.EnvelopeAttributes.Add(suly1500);
                }

                EnvelopeAttribute suly2000 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == sulyT.Id && x.MPValue == "2000");
                if (suly2000 == null)
                {
                    suly2000 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = sulyT,
                        MPValue = "2000",
                        Active = true,
                        Description = "2000g"
                    };
                    db.EnvelopeAttributes.Add(suly2000);
                }

                EnvelopeAttribute suly5000 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == sulyT.Id && x.MPValue == "5000");
                if (suly5000 == null)
                {
                    suly5000 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = sulyT,
                        MPValue = "5000",
                        Active = true,
                        Description = "5000g"
                    };
                    db.EnvelopeAttributes.Add(suly5000);
                }

                EnvelopeAttribute suly7000 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == sulyT.Id && x.MPValue == "7000");
                if (suly7000 == null)
                {
                    suly7000 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = sulyT,
                        MPValue = "7000",
                        Active = true,
                        Description = "7000g"
                    };
                    db.EnvelopeAttributes.Add(suly7000);
                }

                EnvelopeAttribute belfold = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == viszonlyatT.Id && x.MPValue == "B");
                if (belfold == null)
                {
                    belfold = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = viszonlyatT,
                        MPValue = "B",
                        Active = true,
                        Description = "Belföld"
                    };
                    db.EnvelopeAttributes.Add(belfold);
                }

                EnvelopeAttribute europa = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == viszonlyatT.Id && x.MPValue == "K1");
                if (europa == null)
                {
                    europa = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = viszonlyatT,
                        MPValue = "K1",
                        Active = true,
                        Description = "Európai ország"
                    };
                    db.EnvelopeAttributes.Add(europa);
                }

                EnvelopeAttribute kulfoldegyeb = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == viszonlyatT.Id && x.MPValue == "K2");
                if (kulfoldegyeb == null)
                {
                    kulfoldegyeb = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = viszonlyatT,
                        MPValue = "K2",
                        Active = true,
                        Description = "Egyéb külföld"
                    };
                    db.EnvelopeAttributes.Add(kulfoldegyeb);
                }

                EnvelopeAttribute vakokirasa = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == brailleT.Id && x.MPValue == "1");
                if (vakokirasa == null)
                {
                    vakokirasa = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = brailleT,
                        MPValue = "1",
                        Active = true,
                        Description = "Vakok írása"
                    };
                    db.EnvelopeAttributes.Add(vakokirasa);
                }

                EnvelopeAttribute nemvakokirasa = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == brailleT.Id && x.MPValue == "0");
                if (nemvakokirasa == null)
                {
                    nemvakokirasa = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = brailleT,
                        MPValue = "0",
                        Active = true,
                        Description = "Nem vakok írása"
                    };
                    db.EnvelopeAttributes.Add(nemvakokirasa);
                }

                EnvelopeAttribute meret0 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == meretT.Id && x.MPValue == "0");
                if (meret0 == null)
                {
                    meret0 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = meretT,
                        MPValue = "0",
                        Active = true,
                        Description = "Egyéb (nem szabvány)"
                    };
                    db.EnvelopeAttributes.Add(meret0);
                }

                EnvelopeAttribute meret1 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  meretT.Id && x.MPValue == "1");
                if (meret1 == null)
                {
                    meret1 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = meretT,
                        MPValue = "1",
                        Active = true,
                        Description = "Szabvány"
                    };
                    db.EnvelopeAttributes.Add(meret1);
                }

                EnvelopeAttribute meretL = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  meretT.Id && x.MPValue == "L");
                if (meretL == null)
                {
                    meretL = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = meretT,
                        MPValue = "L",
                        Active = true,
                        Description = "Levelezőlap"
                    };
                    db.EnvelopeAttributes.Add(meretL);
                }

                EnvelopeAttribute a111lev = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  alapszolgT.Id && x.MPValue == "A_111_LEV");
                if (a111lev == null)
                {
                    a111lev = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = alapszolgT,
                        MPValue = "A_111_LEV",
                        Active = true,
                        Description = "Levél, Levelezőlap, Képes levelezőlap",
                        Friends = new HashSet<EnvelopeAttribute> { suly50, suly500, suly2000, belfold, europa, kulfoldegyeb, vakokirasa, nemvakokirasa }
                    };
                    db.EnvelopeAttributes.Add(a111lev);
                }

                EnvelopeAttribute a112nyt = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  alapszolgT.Id && x.MPValue == "A_112_NYT");
                if (a112nyt == null)
                {
                    a112nyt = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = alapszolgT,
                        MPValue = "A_112_NYT",
                        Active = true,
                        Description = "„M” Zsák",
                        Friends = new HashSet<EnvelopeAttribute> { europa, kulfoldegyeb }
                    };
                    db.EnvelopeAttributes.Add(a112nyt);
                }

                EnvelopeAttribute a161lev = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  alapszolgT.Id && x.MPValue == "A_161_LEV");
                if (a161lev == null)
                {
                    a161lev = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = alapszolgT,
                        MPValue = "A_161_LEV",
                        Active = true,
                        Description = "Válaszlevél, válaszlevelezőlap",
                        Friends = new HashSet<EnvelopeAttribute> { belfold }
                    };
                    db.EnvelopeAttributes.Add(a161lev);
                }

                EnvelopeAttribute a114kcr = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  alapszolgT.Id && x.MPValue == "A_114_KCR");
                if (a114kcr == null)
                {
                    a114kcr = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = alapszolgT,
                        MPValue = "A_114_KCR",
                        Active = true,
                        Description = "Szerződéses, kedvezményes díjú címzett reklámküldemény(KDM)",
                        Friends = new HashSet<EnvelopeAttribute> { belfold, suly50, suly500 }
                    };
                    db.EnvelopeAttributes.Add(a114kcr);
                }

                EnvelopeAttribute a117ulv = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  alapszolgT.Id && x.MPValue == "A_117_ULV");
                if (a117ulv == null)
                {
                    a117ulv = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = alapszolgT,
                        MPValue = "A_117_ULV",
                        Active = true,
                        Description = "Üzleti levél",
                        Friends = new HashSet<EnvelopeAttribute> { belfold, suly50, suly500 }
                    };
                    db.EnvelopeAttributes.Add(a117ulv);
                }

                EnvelopeAttribute a114udm = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  alapszolgT.Id && x.MPValue == "A_114_UDM");
                if (a114udm == null)
                {
                    a114udm = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = alapszolgT,
                        MPValue = "A_114_UDM",
                        Active = true,
                        Description = "Üzleti DME",
                        Friends = new HashSet<EnvelopeAttribute> { belfold, suly50, suly500 }
                    };
                    db.EnvelopeAttributes.Add(a114udm);
                }

                EnvelopeAttribute a117ckl = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  alapszolgT.Id && x.MPValue == "A_117_CKL");
                if (a117ckl == null)
                {
                    a117ckl = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = alapszolgT,
                        MPValue = "A_117_CKL",
                        Active = true,
                        Description = "Címzett kezébe levél",
                        Friends = new HashSet<EnvelopeAttribute> { belfold, suly50, suly500 }
                    };
                    db.EnvelopeAttributes.Add(a117ckl);
                }

                EnvelopeAttribute a118ndl = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  alapszolgT.Id && x.MPValue == "A_118_NDL");
                if (a118ndl == null)
                {
                    a118ndl = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = alapszolgT,
                        MPValue = "A_118_NDL",
                        Active = true,
                        Description = "Nemzetközi direkt levél",
                        Friends = new HashSet<EnvelopeAttribute> { europa, kulfoldegyeb, suly20, suly50, suly100, suly150, suly250, suly500, suly1000, suly1500, suly2000 }
                    };
                    db.EnvelopeAttributes.Add(a118ndl);
                }

                EnvelopeAttribute a111ler = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  alapszolgT.Id && x.MPValue == "A_111_LER");
                if (a111ler == null)
                {
                    a111ler = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = alapszolgT,
                        MPValue = "A_111_LER",
                        Active = true,
                        Description = "Azonosított levél",
                        Friends = new HashSet<EnvelopeAttribute> { belfold, suly50, suly500 }
                    };
                    db.EnvelopeAttributes.Add(a111ler);
                }

                EnvelopeAttribute a114krk = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  alapszolgT.Id && x.MPValue == "A_114_KRK");
                if (a114krk == null)
                {
                    a114krk = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = alapszolgT,
                        MPValue = "A_114_KRK",
                        Active = true,
                        Description = "Szerződéses, kedvezményes díjú azonosított címzett reklámküldemény(KDM)",
                        Friends = new HashSet<EnvelopeAttribute> { belfold, suly50, suly500 }
                    };
                    db.EnvelopeAttributes.Add(a114krk);
                }

                EnvelopeAttribute a117ulr = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  alapszolgT.Id && x.MPValue == "A_117_ULR");
                if (a117ulr == null)
                {
                    a117ulr = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = alapszolgT,
                        MPValue = "A_117_ULR",
                        Active = true,
                        Description = "Azonosított üzleti levél",
                        Friends = new HashSet<EnvelopeAttribute> { belfold, suly50, suly500 }
                    };
                    db.EnvelopeAttributes.Add(a117ulr);
                }

                EnvelopeAttribute a114udr = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  alapszolgT.Id && x.MPValue == "A_114_UDR");
                if (a114udr == null)
                {
                    a114udr = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = alapszolgT,
                        MPValue = "A_114_UDR",
                        Active = true,
                        Description = "Azonosított üzleti dme",
                        Friends = new HashSet<EnvelopeAttribute> { belfold, suly50, suly500 }
                    };
                    db.EnvelopeAttributes.Add(a114udr);
                }

                EnvelopeAttribute kajn = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_AJN");
                if (kajn == null)
                {
                    kajn = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_AJN",
                        Active = true,
                        Description = "Ajánlott"
                    };
                    db.EnvelopeAttributes.Add(kajn);
                }
                EnvelopeAttribute ktev = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_TEV");
                if (ktev == null)
                {
                    ktev = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_TEV",
                        Active = true,
                        Description = "Tértivevény"
                    };
                    db.EnvelopeAttributes.Add(ktev);
                }
                EnvelopeAttribute keny = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_ENY");
                if (keny == null)
                {
                    keny = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_ENY",
                        Active = true,
                        Description = "Értéknyilvánítás "
                    };
                    db.EnvelopeAttributes.Add(keny);
                }
                EnvelopeAttribute kuvt = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_UVT");
                if (kuvt == null)
                {
                    kuvt = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_UVT",
                        Active = true,
                        Description = "Utánvétel"
                    };
                    db.EnvelopeAttributes.Add(kuvt);
                }
                EnvelopeAttribute kfel = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_FEL");
                if (kfel == null)
                {
                    kfel = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_FEL",
                        Active = true,
                        Description = "Feldolgozottság mértéke"
                    };
                    db.EnvelopeAttributes.Add(kfel);
                }
                EnvelopeAttribute ketv = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_ETV");
                if (ketv == null)
                {
                    ketv = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_ETV",
                        Active = true,
                        Description = "Elektronikus tértivevény"
                    };
                    db.EnvelopeAttributes.Add(ketv);
                }
                EnvelopeAttribute kamf = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_AMF");
                if (kamf == null)
                {
                    kamf = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_AMF",
                        Active = true,
                        Description = "Amorf"
                    };
                    db.EnvelopeAttributes.Add(kamf);
                }
                EnvelopeAttribute kpri = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_PRI");
                if (kpri == null)
                {
                    kpri = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_PRI",
                        Active = true,
                        Description = "Elsőbbségi"
                    };
                    db.EnvelopeAttributes.Add(kpri);
                }
                EnvelopeAttribute klez = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_LEZ");
                if (klez == null)
                {
                    klez = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_LEZ",
                        Active = true,
                        Description = "Postai lezárás"
                    };
                    db.EnvelopeAttributes.Add(klez);
                }
                EnvelopeAttribute kskz = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_SKZ");
                if (kskz == null)
                {
                    kskz = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_SKZ",
                        Active = true,
                        Description = "Saját kézbe"
                    };
                    db.EnvelopeAttributes.Add(kskz);
                }
                EnvelopeAttribute kreg = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_REG");
                if (kreg == null)
                {
                    kreg = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_REG",
                        Active = true,
                        Description = "Regisztrált"
                    };
                    db.EnvelopeAttributes.Add(kreg);
                }
                EnvelopeAttribute kvny = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_VNY");
                if (kvny == null)
                {
                    kvny = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_VNY",
                        Active = true,
                        Description = "Kiviteli Kísérő Okmány kiállítása, a küldemény vám elé állítása"
                    };
                    db.EnvelopeAttributes.Add(kvny);
                }
                EnvelopeAttribute kpot = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_POT");
                if (kpot == null)
                {
                    kpot = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_POT",
                        Active = true,
                        Description = "Pótlap kiállítása a KKO nyomtatványhoz"
                    };
                    db.EnvelopeAttributes.Add(kpot);
                }
                EnvelopeAttribute kver = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_VER");
                if (kver == null)
                {
                    kver = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_VER",
                        Active = true,
                        Description = "Vámérték"
                    };
                    db.EnvelopeAttributes.Add(kver);
                }

                EnvelopeAttribute kbaj = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id ==  kulonszolgT.Id && x.MPValue == "K_BAJ");
                if (kbaj == null)
                {
                    kbaj = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kulonszolgT,
                        MPValue = "K_BAJ",
                        Active = true,
                        Description = "Értéknyilvánított válaszküldemény"
                    };
                    db.EnvelopeAttributes.Add(kbaj);
                }

                //kezelesi_mod
                EnvelopeAttribute kemod2 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == kezelesi_modT.Id && x.MPValue == "2");
                if (kemod2 == null)
                {
                    kemod2 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kezelesi_modT,
                        MPValue = "2",
                        Active = true,
                        Description = "Nincs értéknyilvánítás"
                    };
                    db.EnvelopeAttributes.Add(kemod2);
                }
                EnvelopeAttribute kemod3 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == kezelesi_modT.Id && x.MPValue == "3");
                if (kemod3 == null)
                {
                    kemod3 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = kezelesi_modT,
                        MPValue = "3",
                        Active = true,
                        Description = "Értéknyilvánítás"
                    };
                    db.EnvelopeAttributes.Add(kemod3);
                }

                //kezb_mod
                //TODO: later

                EnvelopeAttribute tvmod1 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == tv_modT.Id && x.MPValue == "1");
                if (tvmod1 == null)
                {
                    tvmod1 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = tv_modT,
                        MPValue = "1",
                        Active = true,
                        Description = "papír nyomtatása"
                    };
                    db.EnvelopeAttributes.Add(tvmod1);
                }
                EnvelopeAttribute tvmod2 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == tv_modT.Id && x.MPValue == "2");
                if (tvmod2 == null)
                {
                    tvmod2 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = tv_modT,
                        MPValue = "2",
                        Active = true,
                        Description = "FTP szerver"
                    };
                    db.EnvelopeAttributes.Add(tvmod2);
                }
                EnvelopeAttribute tvmod3 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == tv_modT.Id && x.MPValue == "3");
                if (tvmod3 == null)
                {
                    tvmod3 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = tv_modT,
                        MPValue = "3",
                        Active = true,
                        Description = "e-mail-ben küldünk egy linket"
                    };
                    db.EnvelopeAttributes.Add(tvmod3);
                }
                EnvelopeAttribute tvmod4 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == tv_modT.Id && x.MPValue == "4");
                if (tvmod4 == null)
                {
                    tvmod4 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = tv_modT,
                        MPValue = "4",
                        Active = true,
                        Description = "hivatali kapu"
                    };
                    db.EnvelopeAttributes.Add(tvmod4);
                }
                EnvelopeAttribute tvmod5 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == tv_modT.Id && x.MPValue == "5");
                if (tvmod5 == null)
                {
                    tvmod5 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = tv_modT,
                        MPValue = "5",
                        Active = true,
                        Description = "posta.hu"
                    };
                    db.EnvelopeAttributes.Add(tvmod5);
                }


                EnvelopeAttribute tvkod1 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == tv_vonalkod_tipusT.Id && x.MPValue == "1");
                if (tvkod1 == null)
                {
                    tvkod1 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = tv_vonalkod_tipusT,
                        MPValue = "1",
                        Active = true,
                        Description = "Code 128"
                    };
                    db.EnvelopeAttributes.Add(tvkod1);
                }
                EnvelopeAttribute tvkod2 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == tv_vonalkod_tipusT.Id && x.MPValue == "2");
                if (tvkod2 == null)
                {
                    tvkod2 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = tv_vonalkod_tipusT,
                        MPValue = "2",
                        Active = true,
                        Description = "Code 39"
                    };
                    db.EnvelopeAttributes.Add(tvkod2);
                }
                EnvelopeAttribute tvkod3 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == tv_vonalkod_tipusT.Id && x.MPValue == "3");
                if (tvkod3 == null)
                {
                    tvkod3 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = tv_vonalkod_tipusT,
                        MPValue = "3",
                        Active = true,
                        Description = "QR"
                    };
                    db.EnvelopeAttributes.Add(tvkod3);
                }

                EnvelopeAttribute hivertesitoa1 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == hiv_ertesitoT.Id && x.MPValue == "A/1.");
                if (hivertesitoa1 == null)
                {
                    hivertesitoa1 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = hiv_ertesitoT,
                        MPValue = "A/1.",
                        Active = true,
                        Description = "A/1."
                    };
                    db.EnvelopeAttributes.Add(hivertesitoa1);
                }
                EnvelopeAttribute hivertesitoa1sk = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == hiv_ertesitoT.Id && x.MPValue == "A/1/SK.");
                if (hivertesitoa1sk == null)
                {
                    hivertesitoa1sk = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = hiv_ertesitoT,
                        MPValue = "A/1/SK.",
                        Active = true,
                        Description = "A/1/SK."
                    };
                    db.EnvelopeAttributes.Add(hivertesitoa1sk);
                }
                EnvelopeAttribute hivertesitoa2 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == hiv_ertesitoT.Id && x.MPValue == "A/2.");
                if (hivertesitoa2 == null)
                {
                    hivertesitoa2 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = hiv_ertesitoT,
                        MPValue = "A/2.",
                        Active = true,
                        Description = "A/2."
                    };
                    db.EnvelopeAttributes.Add(hivertesitoa2);
                }
                EnvelopeAttribute hivertesitoa3 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == hiv_ertesitoT.Id && x.MPValue == "A/3.");
                if (hivertesitoa3 == null)
                {
                    hivertesitoa3 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = hiv_ertesitoT,
                        MPValue = "A/3.",
                        Active = true,
                        Description = "A/3."
                    };
                    db.EnvelopeAttributes.Add(hivertesitoa3);
                }
                EnvelopeAttribute hivertesitoa4 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == hiv_ertesitoT.Id && x.MPValue == "A/4.");
                if (hivertesitoa4 == null)
                {
                    hivertesitoa4 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = hiv_ertesitoT,
                        MPValue = "A/4.",
                        Active = true,
                        Description = "A/4."
                    };
                    db.EnvelopeAttributes.Add(hivertesitoa4);
                }
                EnvelopeAttribute hivertesitoa5 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == hiv_ertesitoT.Id && x.MPValue == "A/5.");
                if (hivertesitoa5 == null)
                {
                    hivertesitoa5 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = hiv_ertesitoT,
                        MPValue = "A/5.",
                        Active = true,
                        Description = "A/5."
                    };
                    db.EnvelopeAttributes.Add(hivertesitoa5);
                }
                EnvelopeAttribute hivertesitoa6 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == hiv_ertesitoT.Id && x.MPValue == "A/6.");
                if (hivertesitoa6 == null)
                {
                    hivertesitoa6 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = hiv_ertesitoT,
                        MPValue = "A/6.",
                        Active = true,
                        Description = "A/6."
                    };
                    db.EnvelopeAttributes.Add(hivertesitoa6);
                }
                EnvelopeAttribute hivertesitoa7 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == hiv_ertesitoT.Id && x.MPValue == "A/7.");
                if (hivertesitoa7 == null)
                {
                    hivertesitoa7 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = hiv_ertesitoT,
                        MPValue = "A/7.",
                        Active = true,
                        Description = "A/7."
                    };
                    db.EnvelopeAttributes.Add(hivertesitoa7);
                }
                EnvelopeAttribute hivertesitoa72 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == hiv_ertesitoT.Id && x.MPValue == "A/7/2.");
                if (hivertesitoa72 == null)
                {
                    hivertesitoa72 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = hiv_ertesitoT,
                        MPValue = "A/7/2.",
                        Active = true,
                        Description = "A/7/2."
                    };
                    db.EnvelopeAttributes.Add(hivertesitoa72);
                }
                EnvelopeAttribute hivertesitoa8 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == hiv_ertesitoT.Id && x.MPValue == "A/8.");
                if (hivertesitoa8 == null)
                {
                    hivertesitoa8 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = hiv_ertesitoT,
                        MPValue = "A/8.",
                        Active = true,
                        Description = "A/8."
                    };
                    db.EnvelopeAttributes.Add(hivertesitoa8);
                }
                EnvelopeAttribute hivertesitoa9 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == hiv_ertesitoT.Id && x.MPValue == "A/9.");
                if (hivertesitoa9 == null)
                {
                    hivertesitoa9 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = hiv_ertesitoT,
                        MPValue = "A/9.",
                        Active = true,
                        Description = "A/9."
                    };
                    db.EnvelopeAttributes.Add(hivertesitoa9);
                }
                EnvelopeAttribute hivertesitoa10 = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == hiv_ertesitoT.Id && x.MPValue == "A/10.");
                if (hivertesitoa10 == null)
                {
                    hivertesitoa10 = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = hiv_ertesitoT,
                        MPValue = "A/10.",
                        Active = true,
                        Description = "A/10."
                    };
                    db.EnvelopeAttributes.Add(hivertesitoa10);
                }
                EnvelopeAttribute hivertesitoa10sk = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == hiv_ertesitoT.Id && x.MPValue == "A/10/SK.");
                if (hivertesitoa10sk == null)
                {
                    hivertesitoa10sk = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = hiv_ertesitoT,
                        MPValue = "A/10/SK.",
                        Active = true,
                        Description = "A/10/SK."
                    };
                    db.EnvelopeAttributes.Add(hivertesitoa10sk);
                }

                EnvelopeAttribute valutaHUF = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == valutanemT.Id && x.MPValue == "HUF");
                if (valutaHUF == null)
                {
                    valutaHUF = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = valutanemT,
                        MPValue = "HUF",
                        Active = true,
                        Description = "HUF"
                    };
                    db.EnvelopeAttributes.Add(valutaHUF);
                }
                EnvelopeAttribute valutaEUR = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == valutanemT.Id && x.MPValue == "EUR");
                if (valutaEUR == null)
                {
                    valutaEUR = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = valutanemT,
                        MPValue = "EUR",
                        Active = true,
                        Description = "EUR"
                    };
                    db.EnvelopeAttributes.Add(valutaEUR);
                }
                EnvelopeAttribute valutaUSD = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == valutanemT.Id && x.MPValue == "USD");
                if (valutaUSD == null)
                {
                    valutaUSD = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = valutanemT,
                        MPValue = "USD",
                        Active = true,
                        Description = "USD"
                    };
                    db.EnvelopeAttributes.Add(valutaUSD);
                }
                EnvelopeAttribute efj_tipusE = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == efj_tipusT.Id && x.MPValue == "E");
                if (efj_tipusE == null)
                {
                    efj_tipusE = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = efj_tipusT,
                        MPValue = "E",
                        Active = true,
                        Description = "Előrejelzés"
                    };
                    db.EnvelopeAttributes.Add(efj_tipusE);
                }
                EnvelopeAttribute efj_tipusF = db.EnvelopeAttributes.SingleOrDefault(x => x.EnvelopeAttributeType.Id == efj_tipusT.Id && x.MPValue == "F");
                if (efj_tipusF == null)
                {
                    efj_tipusF = new EnvelopeAttribute
                    {
                        EnvelopeAttributeType = efj_tipusT,
                        MPValue = "F",
                        Active = true,
                        Description = "Feladás"
                    };
                    db.EnvelopeAttributes.Add(efj_tipusF);
                }

                db.SaveChanges();
            }
        }

        public void Uninstall()
        {
        }

    }

}