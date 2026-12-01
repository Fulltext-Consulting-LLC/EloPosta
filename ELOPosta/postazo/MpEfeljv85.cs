using ELOPosta.config;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Xml.XPath;
using ELOPosta.db;
using System.Xml.Xsl;
using ELOPosta.postazo.MpEFJ_8_5_data;
using System.Reflection;
using System.IO;
using ELOPosta.db.own;
using Newtonsoft.Json;

namespace ELOPosta.postazo
{
    class MpEfeljv85 : IPostazo
    {
        private static log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private XDocument _config;
        //private const string ENCODINGSTRING = "windows-1250";
        //Encoding encoding = Encoding.GetEncoding(ENCODINGSTRING);
        private List<EfjValidationError> validation_errors;
        private DateTime zaras_idopontja;
        private bool isValid = true;
        private string workdir;
        private string outputfilename;
        JsonSerializerSettings jsonSerializerSettings;

        private EloPostaContext tdb;
        private Efj efj { get; set; }

        System.IO.Stream xsdStream;
        private readonly char valueListSeparatorChar = ',';

        /// <summary>
        /// konstruktor
        /// </summary>
        /// <remarks>konfiguráció beolvasása</remarks>
        public MpEfeljv85()
        {
            _config = PostaConfig.getPostaConfig().getPConfig();
            System.Reflection.Assembly a = System.Reflection.Assembly.GetExecutingAssembly();
            xsdStream = a.GetManifestResourceStream("ELOPosta.Resources.level_ver8_ugyfeleknek_8p5.xsd");
            
            isValid = false;
            zaras_idopontja = DateTime.Now;
            validation_errors = new List<EfjValidationError>();
            tdb = new EloPostaContext();
            // build core structure
            mkNewDelivery();

            // TESTING
            // var ugyfel = initUgyfel(_config.Element("Postazo").Element("version").Element("MpCustomer"), false);

            //validateXmlDoc();
            var mpWorkdir = _config.Element("Postazo").Element("version").Element("MpWorkDir");
            workdir = (string) mpWorkdir.Attribute("path");
            outputfilename = (string) mpWorkdir.Attribute("filename");

            jsonSerializerSettings = new JsonSerializerSettings();
            jsonSerializerSettings.DefaultValueHandling = DefaultValueHandling.Ignore;
            jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;

        }

        /// <summary>
        /// Create core delivery structure, add header data
        /// </summary>
        private void mkNewDelivery()
        {
            efj = new Efj();
            efj.EfjHead = new EfjHead();
            efj.EfjHead.Efj_szoftver = $"EloPosta {System.Reflection.Assembly.GetExecutingAssembly().GetName().Version}";

        }

        private EfjManifest efjManifestFactory(XElement ugyfel_adatok, string custId)
        {
            EfjCustomer efjCustomer = new EfjCustomer();

            // <MpCustomer sender="3333333333" contract="4444444443" felado_nev="Teszt felado 1" felado_irsz="1010" felado_hely="Budapest" 
            // felado_kozterulet_nev ="Fő" felado_kozterulet_jelleg="utca" felado_hazszam="30" felado_epulet="" felado_lepcsohaz="A" 
            // felado_emelet ="3" felado_ajto="14" felado_postafiok="" felado_cim_id="" />

            efjCustomer.ExternalPartnerId = custId;
            efjCustomer.Felado_vevokod =getAttribute(ugyfel_adatok, "sender");
            efjCustomer.Felado_megallapodas =getAttribute(ugyfel_adatok, "contract");
            efjCustomer.Engedelyszam = getAttribute(ugyfel_adatok, "engedelyszam");
            efjCustomer.Felado_nev =getAttribute(ugyfel_adatok, "felado_nev");
            efjCustomer.Felado_irsz =getAttribute(ugyfel_adatok, "felado_irsz");
            efjCustomer.Felado_hely =getAttribute(ugyfel_adatok, "felado_hely");
            efjCustomer.Felado_kozterulet_nev =getAttribute(ugyfel_adatok, "felado_kozterulet_nev");
            efjCustomer.Felado_kozterulet_jelleg =getAttribute(ugyfel_adatok, "felado_kozterulet_jelleg");
            efjCustomer.Felado_hazszam =getAttribute(ugyfel_adatok, "felado_hazszam");
            efjCustomer.Felado_epulet =getAttribute(ugyfel_adatok, "felado_epulet");
            efjCustomer.Felado_lepcsohaz =getAttribute(ugyfel_adatok, "felado_lepcsohaz");
            efjCustomer.Felado_emelet =getAttribute(ugyfel_adatok, "felado_emelet");
            efjCustomer.Felado_ajto =getAttribute(ugyfel_adatok, "felado_ajto");
            efjCustomer.Felado_postafiok =getAttribute(ugyfel_adatok, "felado_postafiok");
            efjCustomer.Felado_cim_id =getAttribute(ugyfel_adatok, "felado_cim_id");
            efjCustomer.Felado_email = getAttribute(ugyfel_adatok, "felado_email");


            EfjManifest efjManifest = new EfjManifest(efjCustomer);

            return efjManifest;
        }

        private EfjManifest getJegyzek(string externalCustId, XElement ugyfel)
        {
            EfjManifest manifest = efj.Manifests.Where(x => x.Ugyfel_adatok.ExternalPartnerId == externalCustId).SingleOrDefault();
            if (manifest == null)
            {
                manifest = efjManifestFactory(ugyfel, externalCustId);
                efj.Manifests.Add(manifest);
            }
            return manifest;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rec"></param>
        /// <returns>long envelope ID</returns>
        public long addRecord(DataRow rec)
        {
            return addRecord(rec, null);
        }
        public long addRecord(DataRow rec, string envelopeText)
        {
            log.Debug("addRecord Begin");
            if (!string.IsNullOrWhiteSpace(envelopeText))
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

            Dictionary<string, PostaConfigField> postazoFields = PostaConfig.getPostaConfig().postazoFields;
            Dictionary<string, PostaConfigField> eloFields = PostaConfig.getPostaConfig().eloFields;
            XElement sysDefaults = _config.XPathSelectElement("Postazo/version/efjProperties");
            XElement felado = null;
            string trackno = getExternalValueByEfjName(rec, tracknoFieldName);
            string orszagkod = getExternalValueByEfjName(rec, "orszagkod");
            string viszonylat = getExternalValueByEfjName(rec, "viszonylat");
            if ("Belföld".Equals(viszonylat))
                viszonylat = null;
            string felado_id = getExternalValueByEfjName(rec, "ugyfel_adatok");
            //context
            string eloObjId = getExternalValueByEfjName(rec, "EloPostaExtId");
            string barcode = getExternalValueByEfjName(rec, "sajat_azonosito");
            // context/
            IEnvelope tetel;

            // Decision tree
            // Destination
            //      International or 
            //      National
            // Then 
            //      Batch
            //      Identified
            //      Registered

            if (string.IsNullOrWhiteSpace(orszagkod) && string.IsNullOrWhiteSpace(viszonylat))
            {
                // National
                if (string.IsNullOrWhiteSpace(trackno))
                {
                    tetel = new AggregatedInlandsEnvelope();
                }
                else
                {
                    if (trackno.StartsWith("KA"))
                    {
                        tetel = new IdentifiedInlandsEnvelope();
                    }
                    else
                    {
                        tetel = new RegisteredInlandsEnvelope();
                    }
                }
            }
            else
            {
                // International
                if (string.IsNullOrWhiteSpace(trackno))
                {
                    tetel = new AggregatedInternationalEnvelope();
                }
                else
                {
                    if (trackno.StartsWith("KA"))
                    {
                        tetel = new IdentifiedInternationalEnvelope();
                    }
                    else
                    {
                        tetel = new RegisteredInternationalEnvelope();
                    }
                }
            }

            // global defaults
            if (sysDefaults != null)
            {
                foreach(XElement e in sysDefaults.Elements())
                {
                    if (! string.IsNullOrEmpty(e.Value))
                    {
                        PropertyInfo tetelProperty = tetel.GetType().GetProperties().SingleOrDefault(x => x.Name.Equals(e.Name.LocalName, StringComparison.CurrentCultureIgnoreCase));
                        if (tetelProperty != null)
                        {
                            setTetelValue(tetel, e.Value, tetelProperty);
                        }
                    }
                }
            }

            // database values
            foreach (string eloName in eloFields.Keys)
            {
                string efjName = eloFields[eloName].PostazoFieldName;
                string value = null;
                if (rec.Table.Columns.Contains(eloName))
                {
                    value = rec.Field<String>(eloName);
                }
                // test if related
                PropertyInfo tetelProperty = tetel.GetType().GetProperties().SingleOrDefault(x => x.Name.Equals(efjName,StringComparison.CurrentCultureIgnoreCase));
                if (tetelProperty != null)
                {
                    List <XElement> aDictionary = eloFields[eloName].aDictionary;
                    try
                    {
                        //#1266 
                        if (envelopeText != null)
                        {
                            if (!string.IsNullOrEmpty(eloFields[eloName].onSendingJoinMultiEnvelope ))
                            {
                                value = envelopeText;
                            }
                        }
                        //#1266 /
                        // value explicitly set in ELO
                        if (!string.IsNullOrEmpty(value))
                        {
                            if (aDictionary != null && aDictionary.Count > 0)
                            {
                                if ("ugyfel_adatok".Equals(efjName))
                                {
                                    var ugyfel_adatok = aDictionary.FirstOrDefault(x => x.Attribute("ELOName").Value.Equals(value));
                                    if (ugyfel_adatok != null) felado = ugyfel_adatok;
                                }
                                else
                                {
                                    if (value.Contains(valueListSeparatorChar))
                                    {
                                        string[] valueList = value.Split(valueListSeparatorChar);
                                        foreach(string v in valueList)
                                        {
                                            setDictionaryElement(v.Trim(), aDictionary, tetel, tetelProperty);
                                        }
                                    }
                                    else
                                    {
                                        setDictionaryElement(value.Trim(), aDictionary, tetel, tetelProperty);
                                    }
                                }
                            }
                            else
                            {
                                setTetelValue(tetel, value, tetelProperty);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Warn("MpEfeljv85 hiba:", ex);
                        return -1;
                    }

                }
                else
                {
                    string dbg = $"3: {efjName} nem releváns a {eloObjId}:{barcode} esetén";
                    log.Debug(dbg);
                    validation_errors.Append(new EfjValidationError() {Lvl=ValidationErrorLevel.INFO, Message=dbg });
                }

            }
            //felado_id
            if (felado==null) felado = _config.XPathSelectElement("Postazo/version/MpCustomer");
            if (tetel.Validate(validation_errors))
            {
                EfjManifest jegyzek = getJegyzek(felado_id, felado);
                if (tetel is AggregatedInlandsEnvelope) jegyzek.Kozonseges_tetelek.Add(tetel as AggregatedInlandsEnvelope);
                if (tetel is AggregatedInternationalEnvelope) jegyzek.Nemz_kozonseges_tetelek.Add(tetel as AggregatedInternationalEnvelope);
                if (tetel is IdentifiedInlandsEnvelope) jegyzek.Kozonseges_azon_tetelek.Add(tetel as IdentifiedInlandsEnvelope);
                if (tetel is IdentifiedInternationalEnvelope) jegyzek.Nemz_kozonseges_azon_tetelek.Add(tetel as IdentifiedInternationalEnvelope);
                if (tetel is RegisteredInlandsEnvelope) jegyzek.Nyilvantartott_tetelek.Add(tetel as RegisteredInlandsEnvelope);
                if (tetel is RegisteredInternationalEnvelope) jegyzek.Nemz_nyilvantartott_tetelek.Add(tetel as RegisteredInternationalEnvelope);
                Document d = new Document()
                {
                    ExtId = eloObjId,
                    ExtSystem = "ELO",
                    Status = EnvelopeStatus.Prepared
                    ,SourceMeta = JsonConvert.SerializeObject(rec.ItemArray)
                };
                Envelope e = null;
                if (envelopeText != null)
                {
                    e = tdb.Envelopes.SingleOrDefault(x => x.TrackNo == trackno);
                }
                if (e == null)
                {
                    e = new Envelope()
                    {
                        EnvelopeStatus = EnvelopeStatus.Prepared,
                        EnvelopeDate = DateTime.Now,
                        EfjDate = DateTime.Now,
                        TrackNo = trackno
                        , EfjAttributes = tetel.AllAttributes
                        , TextAttributes = JsonConvert.SerializeObject(tetel, jsonSerializerSettings)
                    };
                }
                e.Documents.Add(d);
                d.Envelope = e;
                tdb.Envelopes.Add(e);
                tdb.Documents.Add(d);
                tdb.SaveChanges();
                return e.Id;
            }
            return -1;
        }

        private void setTetelValue(object tetel, string value, PropertyInfo tetelProperty)
        {
            Type tetelType = tetel.GetType();
            if (tetelProperty.PropertyType == typeof(string))
            {
                tetelType.GetProperty(tetelProperty.Name).SetValue(tetel, value);
            }
            else if (tetelProperty.PropertyType == typeof(int))
            {
                tetelType.GetProperty(tetelProperty.Name).SetValue(tetel, int.Parse(value));
            }
            else if (tetelProperty.PropertyType == typeof(long))
            {
                tetelType.GetProperty(tetelProperty.Name).SetValue(tetel, long.Parse(value));
            }
            else if (tetelProperty.PropertyType == typeof(EnvelopeAttribute))
            {
                EnvelopeAttribute envelopeAttribute = tdb.EnvelopeAttributes.SingleOrDefault(
                    x => x.Active
                    && x.EnvelopeAttributeType.MPTypeName.Equals(tetelProperty.Name, StringComparison.CurrentCultureIgnoreCase)
                    && x.MPValue.Equals(value));
                tetelType.GetProperty(tetelProperty.Name).SetValue(tetel, envelopeAttribute);
            }
            else if (tetelProperty.GetValue(tetel) is System.Collections.IList)
            {
                object vList = tetelProperty.GetValue(tetel);
                appendTetelValueToList(vList, value, tetelProperty.Name);
            }
        }

        private void appendTetelValueToList(object vList, string value, string propertyName)
        {
            if(vList is List<string>)
            {
                (vList as List<string>).Add(value);
            }
            else if (vList is List<int>)
            {
                (vList as List<int>).Add(int.Parse(value));
            }
            else if (vList is List<long>)
            {
                (vList as List<long>).Add(long.Parse(value));
            }
            else if (vList is List<EnvelopeAttribute>)
            {
                EnvelopeAttribute envelopeAttribute = tdb.EnvelopeAttributes.SingleOrDefault(
                    x => x.Active
                    && x.EnvelopeAttributeType.MPTypeName.Equals(propertyName, StringComparison.CurrentCultureIgnoreCase)
                    && x.MPValue.Equals(value));
                (vList as List<EnvelopeAttribute>).Add(envelopeAttribute);
            }
        }

        private string getExternalValueByEfjName(DataRow rec, string tracknoFieldName)
        {
            string res = null;
            PostaConfigField configField;
            if (PostaConfig.getPostaConfig().postazoFields.TryGetValue(tracknoFieldName, out configField))
            {
                string eloName = configField.ELOName;
                if (eloName != null)
                {
                    res = rec.Field<string>(eloName);
                }
            }
            return res;
        }

        private void setDictionaryElement(string value, List<XElement> aDictionary, object tetel, PropertyInfo tetelProperty)
        {
            if (string.IsNullOrEmpty(value)) return;
            if (aDictionary == null) return;
            if (tetel == null) return;
            if (tetelProperty == null) return;
            string res = null;

            foreach (XElement dictionaryElement in aDictionary)
            {
                if (getAttribute(dictionaryElement, "ELOName").Equals(value))
                {
                    res = getAttribute(dictionaryElement, "efj");
                    setTetelValue(tetel, res, tetelProperty);
                }

                // dictionary related, but separate data
                var overridableDictinaryChildelements = dictionaryElement.XPathSelectElement("./efjProperties");
                if (overridableDictinaryChildelements != null && overridableDictinaryChildelements.HasElements)
                {
                    foreach (var overridableDictinaryChildelement in overridableDictinaryChildelements.Elements())
                                                                                                                                                                                           {
                        string rvalue = overridableDictinaryChildelement.Value;
                        if (!string.IsNullOrEmpty(rvalue))
                        {
                            PropertyInfo rTetelProperty = 
                                tetel.GetType().GetProperties().SingleOrDefault(x => 
                                x.Name.Equals(
                                    overridableDictinaryChildelement.Name.LocalName, 
                                    StringComparison.InvariantCultureIgnoreCase));
                            if (rTetelProperty != null)
                            {
                                setTetelValue(tetel, rvalue, rTetelProperty);
                            }
                        }
                    }
                }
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
            zaras_idopontja = DateTime.Now;
            efj.EfjHead.Efj_zaras = zaras_idopontja;
            Version EloPostaVersion = gui.MainWindow.VersionText;
            efj.EfjHead.Efj_szoftver = $"EloPosta {EloPostaVersion.Major}.{EloPostaVersion.Minor}";
            var localFileName = string.Format(outputfilename, MpUtil.FormatIdopont(zaras_idopontja), "", "");
            var fname = System.IO.Path.Combine(workdir, localFileName);
            XslCompiledTransform xsl = new XslCompiledTransform();
            StringBuilder builder = new StringBuilder();

            builder = efj.SerializeXml(builder, validation_errors);
            string resultXml = builder.ToString();
            Encoding encoding1250 = Encoding.GetEncoding(1250);

            using (FileStream result = File.Create(fname))
            {
                byte[] buffer = encoding1250.GetBytes(resultXml);
                result.Write(buffer, 0, buffer.Length);
            }

            //xsl.OutputSettings.Encoding = encoding;
            //xsl.OutputSettings.Indent = true;
            //xsl.OutputSettings.NewLineHandling = NewLineHandling.Entitize;

        }

        private void sort()
        {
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
        /// <returns>attribute value</returns>
        private String getAttribute(XElement xe, String elemName)
        {
            String ret = (string) xe.Attribute(elemName);
            //if (ret == null)
            //    ret = "";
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
