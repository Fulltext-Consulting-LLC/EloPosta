using ELOPosta.config;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using ELOPosta.db;
using System.Xml.Xsl;

namespace ELOPosta.postazo
{
    class MpEfeljv8 : IPostazo
    {
        private static log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private XDocument _config;
        private const string ENCODINGSTRING = "windows-1250";
        Encoding encoding = Encoding.GetEncoding(ENCODINGSTRING);
        private static List<string> validation_errors;
        private DateTime zaras_idopontja;
        private static bool isValid = true;
        //private const string NS_URI = "http://mprt.hu/EFJlevel";
        private const string ROOTNODE = "jegyzek_adatok";
        private const string EFJNODE = "efj_adatok";
        private const string IDOPONTFORMAT = "yyMMdd_HHmmss";
        private const string SW_NAME = "EloPosta v3.0";
        private const string JEGYZEK_ADAT = "jegyzek_adat";
        private const string FELADO_VEVOKOD = "felado_vevokod";
        private const string AZONOSITOTT = "azonositott";
        private const string UGYFEL_ADATOK = "ugyfel_adatok";
        private const string TOMEGES_ADATOK = "tomeges_adatok";
        private const string BELFOLDI = "belf_tetelek";
        private const string KOZONSEGES_TETELEK = "kozonseges_tetelek";
        private const string KOZONSEGES_TETEL = "kozonseges_tetel";
        private const string KOZONSEGES_AZON_TETEL = "kozonseges_azon_tetel";
        private const string NYILVANTARTOTT_TETELEK = "nyilvantartott_tetelek";
        private const string NYILVANTARTOTT_TETEL = "nyilvantartott_tetel";
        private const string KULFOLDI = "nemz_tetelek";
        private const string KULFOLDI_KOZONSEGES_TETELEK = "nemz_kozonseges_tetelek";
        private const string KULFOLDI_KOZONSEGES_TETEL = "nemz_kozonseges_tetel";
        private const string KULFOLDI_KOZONSEGES_AZON_TETEL = "nemz_kozonseges_azon_tetel";
        private const string KULFOLDI_VAM_ADATOK = "vam_adatok";
        private const string KULFOLDI_DOKUMENTUMOK = "documents";
        private const string KULFOLDI_NYILVANTARTOTT_TETELEK = "nemz_nyilvantartott_tetelek";
        private const string KULFOLDI_NYILVANTARTOTT_TETEL = "nemz_nyilvantartott_tetel";
        private const string SAJAT_AZONOSITO = "sajat_azonosito";
        private const char valueListSeparatorChar = ',';
        private string workdir;
        private string outputfilename;

        private XmlDocument xmlDocument { get; set; }
        private XmlElement jegyzek_root { get; set; }

        System.IO.Stream xsdStream, xsltStream;
        //XML 1.0

        /// <summary>
        /// konstruktor
        /// </summary>
        /// <remarks>konfiguráció beolvasása, excel template megnyitása</remarks>
        public MpEfeljv8()
        {
            _config = PostaConfig.getPostaConfig().getPConfig();
            System.Reflection.Assembly a = System.Reflection.Assembly.GetExecutingAssembly();
            xsdStream = a.GetManifestResourceStream("ELOPosta.Resources.level_ver8_ugyfeleknek_8p5.xsd");
            xsltStream = a.GetManifestResourceStream("ELOPosta.Resources.efjSortOrder.xslt");
            isValid = true;
            zaras_idopontja = DateTime.Now;
            validation_errors = new List<string>();
            // build xml structure
            mkNewDelivery();

            // TESTING
            // var ugyfel = initUgyfel(_config.Element("Postazo").Element("version").Element("MpCustomer"), false);

            validateXmlDoc();
            var mpWorkdir = _config.Element("Postazo").Element("version").Element("MpWorkDir");
            workdir = (string) mpWorkdir.Attribute("path");
            outputfilename = (string) mpWorkdir.Attribute("filename");
        }



        /// <summary>
        /// Create new delivery XML, add header data
        /// </summary>
        private void mkNewDelivery()
        {
            xmlDocument = new XmlDocument();
            var xsd = XmlSchema.Read(xsdStream, XsdValidationEventHandler);
            xmlDocument.Schemas.Add(xsd);
            var decl = xmlDocument.CreateXmlDeclaration("1.0", ENCODINGSTRING, null);
            xmlDocument.AppendChild(decl);
            //var frame = xmlDocument.CreateElement(xmlEscape(rootnode), nsuri);
            jegyzek_root = xmlDocument.CreateElement(xmlEscape(ROOTNODE));

            var efjelement = xmlDocument.CreateElement(xmlEscape(EFJNODE));
            zaras_idopontja = DateTime.Now;

            var efj_zaras = xmlDocument.CreateElement(xmlEscape("efj_zaras"));
            efj_zaras.InnerText = xmlEscape(zaras_idopontja.ToString(IDOPONTFORMAT));
            efjelement.AppendChild(efj_zaras);

            var efj_sw = xmlDocument.CreateElement("efj_szoftver");
            efj_sw.InnerText = xmlEscape(SW_NAME, 50);
            efjelement.AppendChild(efj_sw);

            // csak "F"eladás támogatott egyelőre. "E"lőjelzés nem
            var efj_tipus = xmlDocument.CreateElement("efj_tipus");
            efj_tipus.InnerText = xmlEscape("F", 1);
            efjelement.AppendChild(efj_tipus);

            jegyzek_root.AppendChild(efjelement);
            xmlDocument.AppendChild(jegyzek_root);
        }

        private XmlElement initUgyfel(XElement ugyfel_adatok, bool azonositott)
        {
            XmlElement jegyzek = xmlDocument.CreateElement(xmlEscape(JEGYZEK_ADAT));
            jegyzek.SetAttribute(AZONOSITOTT, azonositott.ToString());
            XmlElement felado_adatok = xmlDocument.CreateElement(xmlEscape(MpEfeljv8.UGYFEL_ADATOK));

            // <MpCustomer sender="3333333333" contract="4444444443" felado_nev="Teszt felado 1" felado_irsz="1010" felado_hely="Budapest" 
            // felado_kozterulet_nev ="Fő" felado_kozterulet_jelleg="utca" felado_hazszam="30" felado_epulet="" felado_lepcsohaz="A" 
            // felado_emelet ="3" felado_ajto="14" felado_postafiok="" felado_cim_id="" />

            newElementFromAttribute(ugyfel_adatok, "sender", felado_adatok, FELADO_VEVOKOD);
            newElementFromAttribute(ugyfel_adatok, "contract", felado_adatok, "felado_megallapodas");
            newElementFromAttribute(ugyfel_adatok, "felado_nev", felado_adatok, "felado_nev");
            newElementFromAttribute(ugyfel_adatok, "felado_irsz", felado_adatok, "felado_irsz");
            newElementFromAttribute(ugyfel_adatok, "felado_hely", felado_adatok, "felado_hely");
            newElementFromAttribute(ugyfel_adatok, "felado_kozterulet_nev", felado_adatok, "felado_kozterulet_nev");
            newElementFromAttribute(ugyfel_adatok, "felado_kozterulet_jelleg", felado_adatok, "felado_kozterulet_jelleg");
            newElementFromAttribute(ugyfel_adatok, "felado_hazszam", felado_adatok, "felado_hazszam");
            newElementFromAttribute(ugyfel_adatok, "felado_epulet", felado_adatok, "felado_epulet");
            newElementFromAttribute(ugyfel_adatok, "felado_lepcsohaz", felado_adatok, "felado_lepcsohaz");
            newElementFromAttribute(ugyfel_adatok, "felado_emelet", felado_adatok, "felado_emelet");
            newElementFromAttribute(ugyfel_adatok, "felado_ajto", felado_adatok, "felado_ajto");
            newElementFromAttribute(ugyfel_adatok, "felado_postafiok", felado_adatok, "felado_postafiok");
            newElementFromAttribute(ugyfel_adatok, "felado_cim_id", felado_adatok, "felado_cim_id");

            jegyzek.AppendChild(felado_adatok);
            jegyzek_root.AppendChild(jegyzek);

            return jegyzek;
        }

        private XmlElement getJegyzek(XElement ugyfel, bool azonositott)
        {
            string cust_id = (string)ugyfel.Attribute("sender");
            XmlNodeList xres = xmlDocument.SelectNodes(
                string.Format("{0}/{1}[{2}/{3}={4}][@{5}='{6}']", 
                ROOTNODE, JEGYZEK_ADAT, UGYFEL_ADATOK, FELADO_VEVOKOD, cust_id, AZONOSITOTT, azonositott.ToString()));
            if (xres != null && xres.Count>0)
            {
                return (XmlElement)xres[0];
            }
            return initUgyfel(ugyfel, azonositott);
        }

        private void newElementFromAttribute(XElement customer, string cust_field, XmlElement felado, string felado_field)
        {
            var newElement = xmlDocument.CreateElement(xmlEscape(felado_field));
            newElement.InnerText = xmlEscape((string)customer.Attribute(cust_field));
            felado.AppendChild(newElement);
        }


        /// <summary>
        /// xsd és dtd ellenörzés
        /// </summary>
        private void validateXmlDoc()
        {
            xmlDocument.Validate(XsdValidationEventHandler);
        }

        /// <summary>
        /// validation error
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public static void XsdValidationEventHandler(object sender, ValidationEventArgs args)
        {
            isValid = false;
            validation_errors.Add(args.Message);
            log.Error(String.Format("Validation event {0}",args.Message));
        }

        public long addRecord(DataRow rec)
        {
            return addRecord(rec, null);
        }
        public long addRecord(DataRow rec, string envelopeText)
        {
            log.Debug("addRecord Begin");
            if (envelopeText != null && envelopeText is string)
            {
                log.Debug("Közös boríték vonalkódja:" + envelopeText);
            }
            try
            {
                LogDb.getLogDb().logEvent(LogDb.LogdbEventType.Pushed, rec);
            }
            catch (Exception ex)
            {
                log.Warn("logDb", ex);
            }

            Dictionary<string, PostaConfigField> fields = PostaConfig.getPostaConfig().postazoFields;

            // decision tree
            string tetelTipus = KOZONSEGES_TETEL;
            XElement sysDefaults = _config.XPathSelectElement("Postazo/version/efjProperties");
            string text_isIdentified = (string)sysDefaults.Attribute("identified");
            XElement felado = _config.XPathSelectElement("Postazo/version/MpCustomer");

            //if (sysDefaults != null)
            //{
            //    bool.TryParse(text_isIdentified, out isIdentified);
            //}
            string trackno = rec.Field<String>(PostaConfig.getPostaConfig().postazoFields[tracknoFieldName].ELOName);
            if (!string.IsNullOrEmpty(trackno) && trackno.StartsWith("KA") && trackno.Length == 16)
            {
                tetelTipus = KOZONSEGES_AZON_TETEL;
            }
            if (isTrackingNumber(trackno))
            {
                tetelTipus = NYILVANTARTOTT_TETEL;
            }
            XmlElement postai_tetel = xmlDocument.CreateElement(tetelTipus);
            // decision tree /
            // global defaults
            if (sysDefaults != null)
            {
                foreach(XElement e in sysDefaults.Elements())
                {
                    if (! string.IsNullOrEmpty(e.Value))
                    {
                        XmlElement newItem = xmlDocument.CreateElement(e.Name.LocalName);
                        newItem.InnerText = e.Value;
                        postai_tetel.AppendChild(newItem);
                    }
                }
            }
            // database values
            foreach (string field in fields.Keys)
            {
                string efjName = fields[field].PostazoFieldName;
                string eloName = fields[field].ELOName;
                string value = null;
                if (rec.Table.Columns.Contains(eloName))
                {
                    value = rec.Field<String>(eloName);
                }
                List <XElement> aDictionary = fields[field].aDictionary;
                try
                {
                    //#1266 
                    if (envelopeText != null)
                    {
                        if (!string.IsNullOrEmpty( fields[field].onSendingJoinMultiEnvelope ))
                        {
                            value = envelopeText;
                        }
                    }
                    //#1266 /
                    // value explicitly set in ELO
                    if (!string.IsNullOrEmpty(value))
                    {
                        XmlElement newItem = xmlDocument.CreateElement(efjName);
                        if (aDictionary != null && aDictionary.Count > 0)
                        {
                            if (UGYFEL_ADATOK.Equals(efjName))
                            {
                                felado = aDictionary.First(x => x.Attribute("ELOName").Value.Equals(value));
                            }
                            else
                            {
                                newItem.InnerText = "";
                                if (value.Contains(valueListSeparatorChar))
                                {
                                    string[] valueList = value.Split(',');
                                    foreach(string v in valueList)
                                    {
                                        getDictionaryElements(postai_tetel, v.Trim(), aDictionary, newItem);
                                    }
                                }
                                else
                                {
                                    getDictionaryElements(postai_tetel, value, aDictionary, newItem);
                                }
                            }
                        }
                        else
                        {
                            newItem.InnerText = value;
                        }
                        if (!string.IsNullOrEmpty(newItem.InnerText))
                        {
                            postai_tetel.AppendChild(newItem);
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Warn("MpEfeljv8 hiba:", ex);
                    return -1;
                }
            }
            addPostaiTetel(felado, tetelTipus, postai_tetel);
            return 1;
        }

        private void getDictionaryElements(XmlElement postai_tetel, string value, List<XElement> aDictionary, XmlElement newItem)
        {
            if (postai_tetel == null) return;
            if (string.IsNullOrEmpty(value)) return;
            if (aDictionary == null) return;
            if (newItem == null) return;
            if (string.IsNullOrEmpty(newItem.InnerText)) newItem.InnerText = "";

            foreach (XElement dictionaryElement in aDictionary.Elements())
            {
                if (getAttribute(dictionaryElement, "ELOName").Equals(value))
                {
                    if (newItem.InnerText.Length > 0)
                    {
                        newItem.InnerText += ",";
                    }
                    newItem.InnerText += getAttribute(dictionaryElement, "efj");
                }
                var overridableDictinaryChildelements = dictionaryElement.XPathSelectElement("./efjProperties");
                if (overridableDictinaryChildelements.HasElements)
                {
                    foreach (var overridableDictinaryChildelement in overridableDictinaryChildelements.Elements())
                    {
                        if (postai_tetel.GetElementsByTagName(overridableDictinaryChildelement.Name.LocalName).Count == 0)
                        {
                            newItem.InnerText = overridableDictinaryChildelement.Value;
                        }

                    }
                }
            }
        }

        private XmlElement getContainer(XmlElement parentXml, string containerName)
        {
            XmlElement result = null;
            var elist = parentXml.GetElementsByTagName(containerName);
            if (elist.Count == 1)
            {
                result = (XmlElement) elist[0];
            }
            else
            {
                result = xmlDocument.CreateElement(containerName);
                parentXml.AppendChild(result);
            }
            return result;
        }

        private void addPostaiTetel(XElement felado, string tetelTipus, XmlElement postai_tetel)
        {
            XmlNode parent = null;
            XmlElement jegyzek = null;

            switch (tetelTipus)
            {
                case KOZONSEGES_TETEL:
                    jegyzek = getJegyzek(felado, false);
                    parent = getContainer(
                        getContainer(
                            getContainer(
                                jegyzek, 
                                TOMEGES_ADATOK), 
                            BELFOLDI), 
                        KOZONSEGES_TETELEK);
                    parent.AppendChild(postai_tetel);
                    break;
                case KOZONSEGES_AZON_TETEL:
                    jegyzek = getJegyzek(felado, true);
                    parent = getContainer(
                        getContainer(
                            getContainer(jegyzek, TOMEGES_ADATOK),
                            BELFOLDI),
                        KOZONSEGES_TETELEK);
                    parent.AppendChild(postai_tetel);
                    break;
                case NYILVANTARTOTT_TETEL:
                    jegyzek = getJegyzek(felado, true);
                    parent = getContainer(
                        getContainer(
                            getContainer(
                                jegyzek, TOMEGES_ADATOK), 
                            BELFOLDI), 
                        NYILVANTARTOTT_TETELEK);
                    parent.AppendChild(postai_tetel);
                    break;
                default:
                    break;
            }
        }

        public void done()
        {
            //throw new NotImplementedException();
        }

        public string getObjId(DataRow sor)
        {
            throw new NotImplementedException();
        }

        public void saveandclose()
        {
            var localFileName = string.Format(outputfilename, zaras_idopontja.ToString(IDOPONTFORMAT), "", "");
            var fname = System.IO.Path.Combine(workdir, localFileName);
            XslCompiledTransform xsl = new XslCompiledTransform();
            var reader = XmlReader.Create(xsltStream);
            xsl.Load(reader);
            XmlWriter result = XmlWriter.Create(fname);
            //xsl.OutputSettings.Encoding = encoding;
            //xsl.OutputSettings.Indent = true;
            //xsl.OutputSettings.NewLineHandling = NewLineHandling.Entitize;
            xsl.Transform(xmlDocument, result);
            //sorszam
            cleanupTemporaryData();
            validateXmlDoc();
            //throw new NotImplementedException();
        }

        private void sort()
        {
        }

        private void cleanupTemporaryData()
        {
            XmlNodeList adel = xmlDocument.SelectNodes(string.Format("{0}/{1}[@{2}]", ROOTNODE, JEGYZEK_ADAT, AZONOSITOTT));
            foreach (XmlNode d in adel)
            {
                d.Attributes.Remove(d.Attributes[AZONOSITOTT]);
            }
            var ndel = xmlDocument.SelectNodes(string.Format("//{0}", SAJAT_AZONOSITO));
            foreach (XmlNode d in ndel)
            {
                d.ParentNode.RemoveChild(d);
            }
        }

        public DataTable sent()
        {
            throw new NotImplementedException();
        }

        public bool sentConfirmed(int id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// A posta dokumentáció még szigorúbb mint az xml szabvány, nem engedi a kisebb/nagyobb jeleket még escape szekvenciaként sem
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private string xmlEscape(string data)
        {
            if (string.IsNullOrEmpty(data)) return data;
            return data.Replace('<', '(').Replace('>', ')');
        }
        /// <summary>
        /// A posta dokumentáció még szigorúbb mint az xml szabvány, nem engedi a kisebb/nagyobb jeleket még escape szekvenciaként sem
        /// </summary>
        /// <param name="data"></param>
        /// <param name="maxlen"></param>
        /// <returns></returns>
        private string xmlEscape(string data, int maxlen)
        {
            if (string.IsNullOrEmpty(data)) return data;
            if (data.Length > maxlen) data = data.Substring(0, maxlen);
            return data.Replace('<', '(').Replace('>', ')');
        }

        /// <summary>
        /// truncate if needed
        /// </summary>
        /// <param name="data"></param>
        /// <param name="maxlen"></param>
        /// <returns></returns>
        private static string truncate(string data, int maxlen)
        {
            if (string.IsNullOrEmpty(data)) return data;
            return data.Length <= maxlen ? data : data.Substring(0, maxlen);
        }
        /// <summary>
        /// tells the field ID used for the tracking number
        /// </summary>
        public string tracknoFieldName
        {
            get
            {
                return "azonosito";
            }
        }

        /// <summary>
        /// Kikeres egy attributumot xe XElementből
        /// </summary>
        /// <param name="xe"></param>
        /// <param name="elemName"></param>
        /// <returns></returns>
        private String getAttribute(XElement xe, String elemName)
        {
            String ret = (string) xe.Attribute(elemName);
            if (ret == null)
                ret = "";
            return ret;
        }

        private bool isTrackingNumber(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            if ((value.StartsWith("RL") ||
                value.StartsWith("EL") ||
                value.StartsWith("KR") ||
                value.StartsWith("RB") ||
                value.StartsWith("RU"))
                && (value.Length == 16)) return true;
            if ((value.StartsWith("RR") ||
                value.StartsWith("VV"))
                && (value.Length == 13)) return true;
            return false;
        }

        public bool test_sent()
        {
            throw new NotImplementedException();
        }
    }
}
