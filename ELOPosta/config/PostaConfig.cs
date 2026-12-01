using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Configuration;
using log4net;
using ELOPosta.elo;
using ELOPosta.gui;

namespace ELOPosta.config
{
    /// <summary>
    /// config.xml előtét osztály
    /// </summary>
    public class PostaConfig //: IComparer<PostaConfigField>
    {
        private static XDocument xConfig = null;
        /// <summary>
        /// fields: mező megfeleltetési szabályok
        /// </summary>
        public List<PostaConfigField> fields { get; set; }
        /// <summary>
        /// lookup dictionary for interface field cross reference by ELO field names
        /// </summary>
        public Dictionary<String, PostaConfigField> eloFields { get; set; }
        /// <summary>
        /// lookup dictionary for interface field cross reference by EFJ field names
        /// </summary>
        public Dictionary<String, PostaConfigField> efjFields { get; set; }
        /// <summary>
        /// postazoFields cross reference
        /// </summary>
        public Dictionary<String, PostaConfigField> postazoFields { get; set; }
        // Create a logger for use in this class
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private static PostaConfig _postaconfig;
        /// <summary>
        /// WinPaGdb, efj or ExcelCol, depending on postazo//version
        /// </summary>
        public string PostazoFieldName { get; set; }
        /// <summary>
        /// WinPAxxx, WinPaGdb, WinPaSQL, MPEFJv6 or Excel
        /// </summary>
        public string PostazoVersionText { get; set; }
        /// <summary>
        /// parent MainWindow instance
        /// </summary>
        private gui.MainWindow parent { get; set; }
        /// <summary>
        /// config.xml megnyitása
        /// </summary>
        private PostaConfig(gui.MainWindow mainwindow)
        {
            parent = mainwindow;
            try
            {
                if (xConfig == null)
                {
                    xConfig = XDocument.Load(System.AppDomain.CurrentDomain.BaseDirectory + "\\config.xml");
                    resolvePostazoFieldName();
                    collectProps();
                    fields.Sort(Compare);
                }
            }
            catch (Exception e)
            {
                log.Warn(e.Message);
                log.Fatal("A konfigurációs állomány betöltése sikertelen:" + 
                    System.AppDomain.CurrentDomain.BaseDirectory + "\\config.xml");
                xConfig = new XDocument();
            }
        }

        private bool? _hasControlfield = null;
        public bool hasControlfield
        {
            get
            {
                if (_hasControlfield != null)
                {
                    return (bool)_hasControlfield;
                }
                _hasControlfield = false;
                XElement controlField = xConfig.XPathSelectElement("/Postazo/ControlField[@text]");
                if (controlField != null && !String.IsNullOrWhiteSpace(controlField.Attribute("text").Value))
                    _hasControlfield = true;
                return (bool)_hasControlfield;
            }
        }

        private XElement _controlfield = null;
        public XElement ControlField
        {
            get
            {
                if (hasControlfield)
                {
                    if (_controlfield == null)
                    {
                        XElement _controlField = xConfig.XPathSelectElement("/Postazo/ControlField");
                    }
                }
                return _controlfield;
            }
        }

        /// <summary>
        /// returns "TRACKNO" :o
        /// </summary>
        /// <returns></returns>
        public string getTracknoFieldEloName()
        {
            PostaConfigField f = null;
            // TODO FIX this to be 'postazo' independent eg
            // this.parent.postazo.tracknoFieldName
            if (efjFields.TryGetValue("azonosito", out f))
            {
                return f.ELOName;
            }
            log.Info("Warning: no TRACKNO field found in config. Falling back to 'TRACKNO' ");
            return "TRACKNO";
        }

        /// <summary>
        /// returns "TRACKNO" :o
        /// </summary>
        /// <returns></returns>
        public string getTracknoFieldPostazoName()
        {
            PostaConfigField f = null;
            // TODO FIX this to be 'postazo' independent eg
            // this.parent.postazo.tracknoFieldName
            if (efjFields.TryGetValue("azonosito", out f))
            {
                return f.PostazoFieldName;
            }
            log.Info("Warning: no TRACKNO field found in config. Falling back to 'RAGSZAM' ");
            return "RAGSZAM";
        }

        private void resolvePostazoFieldName()
        {
            XElement Xpostazo = (XElement)xConfig.Element("Postazo");
            if (Xpostazo != null)
            {
                XElement Xversion = (XElement)Xpostazo.Element("version");
                if (Xversion != null)
                {
                    XAttribute XversionText = Xversion.Attribute("text");
                    if (XversionText != null)
                    {
                        PostazoVersionText = XversionText.Value;
                        switch(PostazoVersionText)
                        {
                            case "WinPA71":
                            case "WinPA73":
                            case "WinPA8":
                            case "WinPaSQL":
                                PostazoFieldName = "WinPaGDB";
                                break;
                            case "Excel":
                                PostazoFieldName = "ExcelCol";
                                break;
                            case "MPEFELJv6":
                            case "MPEFELJv8":
                            case "MPEFELJv85":
                                PostazoFieldName = "efj";
                                break;
                            default:
                                PostazoFieldName = null;
                                log.Error("Invalid >Postazo< database type in configuration");
                                break;
                        }
                        if (PostazoFieldName != null) return;
                    }
                }
            }
            throw new Exception("Hibás, hiányos config.xml: Postazo/version");
        }

        /// <summary>
        /// Visszad egy Config elemet a neve alapján
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public String getValue(String name) {
            return xConfig.Element(name).Value;
        }

        /// <summary>
        /// Visszad egy Config attributumot az eleme és az attributum neve alapján
        /// </summary>
        /// <param name="name"></param>
        /// <param name="attrib"></param>
        /// <returns></returns>
        public String getValue(String name, String attrib)
        {
            foreach (XElement xe in xConfig.Descendants(name))
            {
                if (xe.HasAttributes) 
                {
                    return xe.Attribute(attrib).Value;
                }
                if (xe.Value != "")
                {
                    return xe.Value;
                }
            }
            return "";
        }

        /// <summary>
        /// Singleton's getInstance
        /// </summary>
        /// <returns></returns>
        public static PostaConfig getPostaConfig(gui.MainWindow mainwindow)
        {
            if (_postaconfig != null) return _postaconfig;
            _postaconfig = new PostaConfig(mainwindow);
            return _postaconfig;
        }

        /// <summary>
        /// Singleton's getInstance
        /// </summary>
        /// <returns></returns>
        public static PostaConfig getPostaConfig()
        {
            return _postaconfig;
        }

        /// <summary>
        /// getter for xConfig xml configuraton document
        /// </summary>
        /// <returns></returns>
        public XDocument getPConfig() {
            return xConfig;
        }

        private static string getProp(XElement x, string propName)
        {
            return (string) x.Attribute(propName);
            /*
            String ret = "";
            try
            {
                ret = x.Attribute(propName).Value;
            }
            catch (Exception) { }
            return ret;
            */
        }

        /// <summary>
        /// Config mezőlista->táblázat
        /// </summary>
        private void collectProps()
        {
            fields = new List<PostaConfigField>();
            eloFields = new Dictionary<string, PostaConfigField>();
            postazoFields = new Dictionary<string, PostaConfigField>();
            efjFields = new Dictionary<string, PostaConfigField>();

            List<XElement> listfields = new List<XElement>(xConfig.Element("Postazo").Element("Fields").Elements("Field"));
            foreach (XElement x in listfields)
            {
                PostaConfigField newField = new PostaConfigField();
                newField.id = getProp(x, "id");
                newField.Req = getProp(x, "Req");
                newField.Dir = getProp(x, "Dir");
                newField.ELOName = getProp(x, "ELOName");
                newField.PostazoFieldName = getProp(x, PostazoFieldName);
                newField.Visible = getProp(x, "Visible");
                newField.maxLength = getProp(x, "maxLength");
                newField.toPrePay = getProp(x, "toPrePay");
                newField.processing = getProp(x, "processing");
                newField.PrePayed = getProp(x, "PrePayed");
                newField.NoAutoCopy = getProp(x, "NoAutoCopy");
                newField.VisibleName = getProp(x, "VisibleName");
                newField.Dictionary = getProp(x, "Dictionary");
                newField.onSendingJoinMultiEnvelope = getProp(x, "onSendingJoinMultiEnvelope");
                string s_eloUniqueKey = getProp(x, "EloUniqueKey");
                Boolean b_eloUniqueKey = false;
                newField.eloUniqueKey = false;
                if (s_eloUniqueKey != null && Boolean.TryParse(s_eloUniqueKey, out b_eloUniqueKey))
                {
                    newField.eloUniqueKey = b_eloUniqueKey;
                }
                UInt32 nOrder;
                if( UInt32.TryParse(getProp(x, "Order"), out nOrder) )
                {
                    newField.Order = nOrder;
                }
                else
                {
                    newField.Order = 0;
                }
                //try
                //{
                //    newField.Order = UInt32.Parse(getProp(x, "Order"));
                //}
                //catch (Exception)
                //{
                //    newField.Order = 0;
                //}
                if (!String.IsNullOrWhiteSpace( newField.Dictionary ))
                {
                    newField.aDictionary = new List<XElement>(xConfig.Element("Postazo").Element(newField.Dictionary).Elements("DictionaryElement"));
                }
                fields.Add(newField);
                if (!String.IsNullOrEmpty(newField.ELOName))
                    eloFields[newField.ELOName] = newField;
                if (!String.IsNullOrEmpty(newField.PostazoFieldName))
                    postazoFields[newField.PostazoFieldName] = newField;
                if (!String.IsNullOrEmpty(getProp(x, "efj")))
                    efjFields[getProp(x, "efj")] = newField;
            }
        }

        /// <summary>
        /// Sorrend megállapításához
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public static int Compare(PostaConfigField x, PostaConfigField y)
        {
            return x.id.CompareTo(y.id);
        }

        /// <summary>
        /// Sorrend megállapításához
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static int CompareOrder(PostaConfigField a, PostaConfigField b)
        {
            if (a.Order == 0 || b.Order == 0)
            {
                throw new ArgumentException("Not ordered items");
            }
            return a.Order.CompareTo(b.Order);
        }

        /// <summary>
        /// Config Element Postázó adatmező név alapján
        /// </summary>
        /// <param name="idname"></param>
        /// <returns></returns>
        public PostaConfigField byPostazoFieldName(String idname)
        {
            if (idname == null)
                return null;
            return postazoFields[idname];
        }
    }
}
