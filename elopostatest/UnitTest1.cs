using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ELOPosta.config;
using ELOPosta.elo;
using ELOPosta.gui;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Linq;
using EloixClient.IndexServer;
using System.Threading.Tasks;
using System.IO;
using iTextSharp.text.pdf;
using System.Xml.XPath;
using ELOPosta;
using ELOPosta.postazo;

namespace elopostatest
{
    [TestClass]
    public class XmlConfigTest
    {
        private const string TEST_ARC_PATH = "ARCPATH:/Z_Feldolgozandó_állományok/Iktatás alatt";

        System.Random r = null;
        MainWindow mw;
        public PostaConfig cfg;

        [STAThread]
        [TestCleanup]
        public void mwDone()
        {
            mw.Close();
        }

        [STAThread]
        [TestInitialize]
        public void mwInit()
        {
            mw = new MainWindow();
            cfg = PostaConfig.getPostaConfig();
            r = new System.Random();
        }

        [TestMethod]
        public void CheckRnd()
        {
            for(int i=0;i<10; i++)
                System.Console.Out.WriteLine(r.Next(0,2));
        }

        [TestMethod]
        public void CheckConfigXml()
        {
            System.Console.Out.WriteLine(cfg.getTracknoFieldEloName());
        }

        [TestMethod]
        public void FindPostWorkflows()
        {
            IEnumerable<XElement> wfconfigs = null;
            wfconfigs = cfg.getPConfig().Element("Postazo").Elements("search");
            echoXml(wfconfigs);
            wfconfigs = cfg.getPConfig().Element("Postazo").Elements("search")
                .Where(x => x.Attribute("wfTemplateName") != null)
                .Where(x => x.Attribute("wfTemplateName").Value.Equals("Átadás"));
            echoXml(wfconfigs);
        }

        private void echoXml(IEnumerable<XElement> wfconfigs)
        {
            try
            {
                System.Console.WriteLine("---------BEGIN--------------");
                foreach (XElement xe in wfconfigs)
                {
                    System.Console.WriteLine(xe.FirstAttribute.Name + " := " + xe.FirstAttribute.Value);
                }
                System.Console.WriteLine("-----------END--------------");
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }

        [TestMethod]
        public void ConnectToElo()
        {
            Assert.IsNotNull(mw);
            System.Console.Out.WriteLine(".");
        }

        [TestMethod]
        public void CreateELoObjects()
        {
            mw.elo.CheckCreateOutMask("4 - Kimenő irat");
            mw.elo.createTestPath(TEST_ARC_PATH);
            List<int> sordids = new List<int>();
            List<Task> tasks = new List<Task>();
            for (int i = 0; i < 200; i++)
            {
                Task t = new Task(() => { creteEloObjectTask(mw, cfg, sordids); });
                t.Start();
                tasks.Add(t);
            }

            Task.WaitAll(tasks.ToArray(), 5000);
        }

        private void creteEloObjectTask(MainWindow mw, PostaConfig cfg, List<int> sordids)
        {
            int x = CreateELoObject(mw, cfg);
            Assert.IsTrue(x > 0, "Sord not created");
            if (x > 0) sordids.Add(x);
        }

        [TestMethod]
        public void doSearch()
        {
            mw.button1_Click(this, null);
        }

        private void wf_next(ELOHelper elo, int sordid, string wfTemplate, string nodeFrom, string nodeTo)
        {
            try
            {
                elo.wfNext(sordid, wfTemplate, nodeFrom, nodeTo);
            }
            catch (Exception e)
            {
                // for now
                throw e;
            }
        }

        private void setstatus(ELOHelper elo, List<int> sordids, string p)
        {
            for (int i = 0; i < sordids.Count; i++)
            {
                elo.test_setSordField(sordids[i].ToString(), "DOCSTATUS", p);
            }
        }

        private bool waitfor(ELOHelper elo, LinkedList<int> sordids, string p)
        {
            bool done = false;
            int iter = 0;
            while (!done && iter < 60)
            {
                System.Threading.Thread.Sleep(10000);
                done = true;
                iter++;
                foreach (int s in sordids)
                {
                    done &= p.Equals(elo.test_getSordField(s.ToString(), "DOCSTATUS"));
                }
            }
            return done;
        }

        public int CreateELoObject(MainWindow mw, PostaConfig cfg)
        {
            /*
             * public int createTestSords(string shName, string status, string street, string irattipus, string bizalmas, string iktidopont, string iktszerv,
            string inthatido, string uname, string ugyintszerv, string targy, string tszavak, string kuldszerv, string sajatpld, string partnnev,
            string partnid, string partirsz, string partcity, string storedep, string kuldmod, string atadmod, string ceg, string postai_level_tipus,
            string postahely, string post_szolg, string orzesido, string orzesmod, string nyomtathely, string uzletag, string arcpath, string mask,
            string barcode, string utanvet, string ertekny, string kozteruletjelleg, string hazszam, string epulet, string lepcsohaz, string emelet,
            string ajto, string postafiok, string cim_id, string email, string tel, string trackno)
            */
            var pszolg = randomSelect(new string[] { null, "", "Normál", "Ajánlott", "Hivatalos irat", "Ajánlott - elsőbbségi", "Tértivevényes" });
            var pviszonylat = randomSelect(new string[] { "Belföld", "Belföld", "Belföld", "Belföld", "Belföld", "Európa", "Egyéb külföld", "UK", "DE", "AT", "IT" });
            var pmeret = randomSelect(new string[] { null, "", "Szabványlevél", "Egyéb levél", "Levelezőlap" });
            return mw.elo.createTestSords(
            "EloPosta unit test on " + DateTime.UtcNow.ToShortTimeString(), // rövid név
            "4 - Iktatás alatt", // status  
            //            "0 - Feldolgozandó", // status
            randomSelect(new string[] { "Kökörcsin", "Kossuth", "Petőfi", "József Attila", "Bud Spencer", "Rejtő Jenő", "Ékezet tst \"éáÉÁőúŐÚöüóÖÜÓíÍ\" 'ÄŁ$ß¤'" }), // street
            "Elnöki irattípus (8 nap, NS)", //irattipus
            "Nem", //Bizalmas
            mw.elo.DateTime2IsoString(DateTime.UtcNow), // iktatás időpontja
            "100000000 - Elnök", //iktató szakterület
            mw.elo.DateTime2IsoString(DateTime.UtcNow.AddDays(8)), //ügyintézés határideje
            cfg.getPConfig().Element("Postazo").Element("serviceUser").Attribute("text").Value, //username
            "100000000 - Elnök", //ügyintéző szakterület
            "EloPosta unit teszt", // irat tárgya
            "EloPosta unit teszt", // tárgyszavak
            "100000000 - Elnök", // küldő szakterület
            "Nem", //saját papír példány
            randomSelect(new string[] { "Unit-Teszt Kft", "Teszt & Unit <Kft>", "<unit> & <teszt>-2020 Bt" }), //partner neve
            randInt(101010, 999999), //partnerid
            randInt(1111, 9999), //irsz
            randomSelect(new string[] { "Dragonstone", "Casterly Rock", "Harrenhal", "Winterfell", "Riverrun", "The Eyrie", "Red Keep", "Castle Black", "Hossz teszt Árvítűrő tükörfúrógép Árvítűrő tükörfúrógép Árvítűrő tükörfúrógép Árvítűrő tükörfúrógép Árvítűrő tükörfúrógép" }), //city
            cfg.getPConfig().Element("Postazo").Element("serviceUser").Attribute("text").Value, // tárolás helye
            "Levél - postai", //küldés módja
            "Csak elektronikusan", //átadás mádja
            randomSelect(new string[] { "1", "2", "3" }), //küldő cég
            pszolg, //postai szolgáltatás
            pviszonylat, //viszonylat
            pmeret, //levél típus
            "NS", //megőrzési idő
            "Papír", //megőrzés módja
            "Helyi", //nyomtatás helye
            "Elosztó", //üzletág
            TEST_ARC_PATH, //útvonal
            "4 - Kimenő irat", // maszk
            randInt(0, 990000000, "4000{0:0000000000}"), // barcode
            null, // utanvet
            null, // értéknyilvántartás
            randomSelect(new string[] { "utca", "tér", "út", "köz", "sor", "telep", "lejtő" }), // közterület jellege
            randInt(1, 99), // hazszam
            randomSelect(new string[] { null, "", "A", "B", "C", "D9", "dél", "E", "F", "Q" }), // épület
            randomSelect(new string[] { null, "", "A", "B", "C", "9", "11", "E", "F", "Q" }), // lépcsőház
            randomSelect(new string[] { null, "", "2", "4", "10", "109" }), // lépcsőház
            randInt(1, 199), // ajtó
            null, //postafiók
            null, //cím_id
            null, //email
            null, // tel
            randomTrackNo(pszolg, pviszonylat, pmeret)
            );
        }

        private string randomSelect(string[] options)
        {
            if (options == null || options.Length < 1) return null;
            if (options.Length == 1) return options[0];
            int i = r.Next(0, options.Length );
            return options[i];
        }

        private string randInt(int from, int to)
        {
            int i = r.Next(from, to+1);
            return string.Format("{0}", i);
        }

        private string randInt(int from, int to, string format)
        {
            int i = r.Next(from, to);
            return string.Format(format, i);
        }

        private string randomTrackNo(string pszolg, string pviszonylat, string pmeret)
        {
            if (string.IsNullOrEmpty(pszolg) || "Normál".Equals(pszolg))
            {
                int i = r.Next(0, 2);
                if (i == 0) return "";
                string rsz = randInt(100000000, 999999999);
                return "KA7201" + rsz + ELOPosta.postazo.MpUtil.genPostaCdv(rsz);
            }
            else
            {
                if (string.IsNullOrEmpty(pviszonylat) || "Belföld".Equals(pviszonylat))
                {
                    string rsz = randInt(100000000, 999999999);
                    rsz += ELOPosta.postazo.MpUtil.genPostaCdv(rsz);
                    return randomSelect(new string[] { "RL", "EL", "KR", "RB", "RU" }) + "7201" + rsz;
                }
                else
                {
                    string rsz = randInt(10000000, 99999999);
                    rsz += ELOPosta.postazo.MpUtil.genInternationalCdv(rsz);
                    return randomSelect(new string[] { "VV", "RR" }) + rsz + "HU";
                }
            }
        }


        public int CreateBejovoELoObject(MainWindow mw, PostaConfig cfg)
        {
            Dictionary<String, String> keys = new Dictionary<string, string>();
            Random r = new Random();
            // 0123456789, 0123456789
            keys.Add("BARCODE", r.Next(10000, 99999).ToString() + r.Next(10000, 99999).ToString());
            keys.Add("IRATTIPUS", "Elnöki irattípus (8 nap, NS");
            keys.Add("RECEDATE", mw.elo.DateTime2IsoString(DateTime.UtcNow));
            keys.Add("CONFIDENT", "Nem");
            keys.Add("IKTDATE", mw.elo.DateTime2IsoString(DateTime.UtcNow));
            keys.Add("SENDERNAME", "Teszt Elek");
            keys.Add("SENDERADDR", "Teszt Elek");
            keys.Add("RECEDEP", "303020500 - Irattár és iktató Gödöllő");
            keys.Add("IKTSZERV", "303020500 - Irattár és iktató Gödöllő");
            keys.Add("UGYINTSZERV", "100000000 - Elnök");
            keys.Add("TARGY", "posta unit teszt");
            keys.Add("TARGYSZAVAK", "postatesztek");
            keys.Add("STOREDEP", cfg.getPConfig().Element("Postazo").Element("serviceUser").Attribute("text").Value);
            keys.Add("SENDCOMP", "Teszt Elek");
            keys.Add("ADDR_STR", "Innen jött");
            keys.Add("PARTNERAZON", "123");
            keys.Add("ADDR_PO", "9898");
            keys.Add("ADDR_CITY", "Putnok");
            keys.Add("ADDR_NAME", "Vie To Lo");
            //keys.Add("DOCSTATUS", "4 - Iktatás alatt");
            keys.Add("DOCSTATUS", "0 - Feldolgozandó");
            keys.Add("DOCTYPE", "Levél - postai");
            keys.Add("FWDTYPE", "Elektronikusan és papíron");
            keys.Add("SHEETNO", "1");
            keys.Add("COMMENT", "Érkeztetéskor bontott");
            keys.Add("FELADO_CEG", "1 - Tigáz Zrt.");
            keys.Add("KEEPTIME", "10");
            keys.Add("KEEPTYPE", "Papír");
            keys.Add("UZLETAG", "Egyetemes szolgáltató");
            keys.Add("POST_DATE", "Postázás dátuma");
            keys.Add("POST_DATE_ISO", "Postázás dátuma");
            keys.Add("POST_DATE_STR", "Postázás dátuma");
            return mw.elo.createTestSords(
            "EloPosta unit test on " + DateTime.UtcNow.ToShortDateString() + " " + DateTime.UtcNow.ToShortTimeString(), // rövid név
            "ARCPATH:/Z_Feldolgozandó_állományok/Érkeztetések", //útvonal
            "3 - Bejövő irat", // maszk
            //"1 - Érkeztetett küldemény",
            keys);
        }

        [TestMethod]
        public void eloMapTest()
        {
            for (int i = 1; i < 6; i++)
            {
                EditInfo ei = mw.elo._iXConnection.Ix.createSord("ARCPATH:/Z_feldolgozandó_állományok/unit testing", "E-mail", EditInfoC.mbAll);
                ei.sord.name = string.Format("Map test {0} / {1}", DateTime.Now, i);
                int objid = mw.elo._iXConnection.Ix.checkinSord(ei.sord, SordC.mbAll, LockC.NO);
                Assert.IsTrue(objid > 0, "Sord not created");

                KeyValue[] items = new KeyValue[]
                {
                    new KeyValue("key1", string.Format("value {0}", i)),
                    new KeyValue("key2", string.Format("value {0}", i*2)),
                    new KeyValue("key3", string.Format("value {0}", i*4))
                };
                mw.elo._iXConnection.Ix.checkinMap(MapDomainC.DOMAIN_SORD, Convert.ToString(objid), objid, items, LockC.NO);

                MapData md = mw.elo._iXConnection.Ix.checkoutMap(MapDomainC.DOMAIN_SORD, Convert.ToString(objid), null, LockC.NO);
                Assert.AreEqual(3, md.items.Count());
            }
            mw.Close();
        }

        [TestMethod]
        public void eTertiLoader()
        {
            string srcpath = @".\ELOPosta\ELOPosta\eterti\";
            string[] fileEntries = Directory.GetFiles(srcpath);
            foreach (string fileName in fileEntries)
                if(fileName.EndsWith(".pdf"))
                {
                    PdfReader eTertiReader = new PdfReader(fileName);
                    bool isTampered = eTertiReader.Tampered;
                    PdfDictionary cat = eTertiReader.Catalog;
                    PdfArray filesDict = cat.GetAsDict(PdfName.NAMES).GetAsDict(PdfName.EMBEDDEDFILES).GetAsArray(PdfName.NAMES);
                    PdfString filename = filesDict.GetAsString(0);
                    PdfDictionary filespecs = filesDict.GetAsDict(1).GetAsDict(PdfName.EF);
                    foreach (PdfName key in filespecs.Keys)
                    {

                        var fos = filespecs.GetAsStream(key);
                        var x = PdfReader.GetStreamBytes(fos as PRStream);
                        Console.WriteLine(filename.ToString());
                        Console.WriteLine(System.Text.Encoding.UTF8.GetString(x));
                    }
                }
        }

        [TestMethod]
        public void testXpathCfgAttribs()
        {
            string tracknoField = cfg.getPConfig().XPathEvaluate("string(/Postazo/ControlField/@TRACKNO)") as string;
            Assert.AreEqual(tracknoField, "ID_DOC_TRACKNO");
        }

        [TestMethod]
        public void testWinpaFbsetStatusSent() {
            mw.postazo.test_sent();
        }
    }
}
