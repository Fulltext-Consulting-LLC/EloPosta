using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EloixClient.IndexServer;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Data;
using System.Windows.Forms;
using ELOPosta.config;
using ELOPosta.db;
using System.Threading.Tasks;

namespace ELOPosta.elo
{
    /// <summary>
    /// Kivétel, az üres ObjKey tömb jelzésére
    /// </summary>
    class IllegalArraysizeException : Exception { }
    
    /// <summary>
    /// ValueClass, a checkout-checkin adatok egységes kezeléséhez
    /// </summary>
    public class EditInfo_and_Map
    {
        /// <summary>
        /// checked out sord data
        /// </summary>
        public EditInfo editInfo { get; set; }

        /// <summary>
        /// checked out map (additional information tab) data
        /// </summary>
        public MapData mapData { get; set; }
        /// <summary>
        /// Compatibility function with depreceted, Sord based data storage value class
        /// </summary>
        public ObjKey[] objKeys
        {
            get
            {
                return editInfo.sord.objKeys;
            }
        }

        /// <summary>
        /// Compatibility function with depreceted, Sord based data storage value class
        /// </summary>
        public String name
        {
            get
            {
                return editInfo.sord.name;
            }
        }


        /// <summary>
        /// Generalization function to access IDs
        /// </summary>
        public int objId
        {
            get
            {
                return editInfo.sord.id;
            }
        }

        /// <summary>
        /// Generalization function to access IDs
        /// </summary>
        public string mapId
        {
            get
            {
                if (mapData != null)
                {
                    return mapData.id;
                }
                else
                {
                    return Convert.ToString( editInfo.sord.id );
                }
            }
        }

        public Dictionary<string, ObjKey> okeymap { get; set; }
        public Dictionary<string, string> extmap { get; set; }

        /// <summary>
        /// construct and initialize
        /// </summary>
        /// <param name="_e">Output of CheckoutSord</param>
        /// <param name="_m">Output of CheckoutMap</param>
        public EditInfo_and_Map(EditInfo _e, MapData _m)
        {
            editInfo = _e;
            mapData = _m;
            okeymap = new Dictionary<string, ObjKey>();
            extmap = new Dictionary<string, string>();
            if (_e != null && _e.sord != null && _e.sord.objKeys != null)
            {
                foreach(var x in _e.sord.objKeys)
                {
                    okeymap[x.name] = x;
                }
            }
            if (_m != null && _m.items != null)
            {
                foreach(var x in _m.items)
                {
                    extmap[ELOHelper.C_MAPPREFIX + x.key] = x.value;
                }
            }
        }
    }

    /// <summary>
    /// Az interfész ELO felöli oldala
    /// </summary>
    public class ELOHelper
    {
        private static log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// ELO IndexServer Connection
        /// </summary>
        public IXConnection _iXConnection { get; set; }
        private Dictionary<String, String> _maskNames = null;
        private Dictionary<String, DocMask> _maskCache = null;
        private object _maskNamesLock = new object();
        private PostaConfig cfg;
        private UInt32 lastEnvelope;
        private static System.Timers.Timer t;
        internal DataTable myTable { get; set; }
        internal const String GREENED = "Greened";
        internal const String GREEN_ORDER = "Gr_Order";
        private static int GrOrderValue = 1;
        /// <summary>
        /// since 2.6 automatically determine if POST_DATE is ISODATE or not
        /// </summary>
        internal enum PostDateType { unknown, text, isodate };
        internal static PostDateType postDateType = PostDateType.unknown;
        internal bool AllowMapData = false;
        /// <summary>
        /// Prefix of map fields in configuration xml
        /// </summary>
        public static string C_MAPPREFIX = "MAP$";
        /// <summary>
        /// length of C_MAPSTART constant
        /// </summary>
        public static int C_MAPPREFIX_LEN = C_MAPPREFIX.Length;
        /// <summary>
        /// tracks whether Dispose() has already run, to make repeated
        /// calls safe (IDisposable contract)
        /// </summary>
        private bool _disposed = false;

        /// <summary>
        /// login
        /// config
        /// init
        /// </summary>
        public ELOHelper()
        {
            _iXConnection = null;
            cfg = PostaConfig.getPostaConfig();
            initmyTable();
            lastEnvelope = 1;

            XElement xAllowMapData = cfg.getPConfig().Elements("Postazo").Elements("AllowMapData").FirstOrDefault();
            if (xAllowMapData != null && xAllowMapData.Attributes("text").Count() == 1)
            {
                if ("true".Equals(xAllowMapData.Attribute("text").Value)) AllowMapData = true;
            }
        }
        /// <summary>
        /// Releases the ELO connection (logout) and any other managed
        /// resources held by this instance. Safe to call multiple times.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Core dispose logic. <paramref name="disposing"/> is true when
        /// called via <see cref="Dispose()"/> (deterministic cleanup) and
        /// false when called from the finalizer (should only release
        /// unmanaged resources in that case).
        /// </summary>
        /// <param name="disposing">true if called from Dispose(), false if called from the finalizer</param>
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                // managed resources: ELO connection logout, timer, etc.
                logout();
            }

            _disposed = true;
        }

        /// <summary>
        /// Finalizer kept only as a safety net in case Dispose() was not
        /// called explicitly; does not touch managed resources directly,
        /// per the standard Dispose pattern.
        /// </summary>
        ~ELOHelper()
        {
            Dispose(false);
        }

        private bool NextNode(WFDiagram wfd, WFNode fromNode, WFNode toNode)
        {
            try
            {
                _iXConnection.Ix.takeWorkFlowNode(wfd.id, fromNode.id, null, WFTakeNodeC.DEFAULT, LockC.NO);
                WFEditNode editNode = _iXConnection.Ix.beginEditWorkFlowNode( wfd.id, fromNode.id, LockC.YES);
                int[] nextNode = { toNode.id };
                _iXConnection.Ix.endEditWorkFlowNode( 
                        wfd.id, fromNode.id,
                        false, false,
                        editNode.node.name,
                        "",
                        nextNode);
                log.Debug("NextNode set");
                return true;
            }
            catch (Exception ex)
            {
                log.Debug("Cannot move wf to next node\n", ex);
                return false;
            }
        }
        /// <summary>
        /// A WF következő node-jára lép
        /// </summary>
        /// <param name="flowId"></param>
        /// <returns>true: sikerült</returns>
        private bool NextNode(String flowId)
        {
            log.Debug("NextNode flowId:" + flowId);
            try
            {
                WFDiagram wfd = _iXConnection.Ix.checkoutWorkFlow( flowId, WFTypeC.ACTIVE, WFDiagramC.mbAll, LockC.NO);
                WFNode[] nodes = wfd.nodes;
                List<WFNode> anodes = getActiveNodes(wfd);
                List<WFNode> nnodes = getNextNodes(wfd);
                //_iXClient.ix.checkinWorkFlow(_clientInfo, wfd, WFDiagramC.mbAll, LockC.NO);
                return NextNode(wfd, anodes[0], nnodes[0]);
            }
            catch (Exception ex)
            {
//                log.Warn("NextNode setting failed: " + ex.Message;
                log.Warn("NextNode setting failed: ", ex);
            }
            return false;
        }

        /// <summary>
        /// ELO status beállítása
        /// </summary>
        /// <param name="objId">ELO objektum ID</param>
        /// <param name="postID">WinPa ID</param>
        /// <returns></returns>
        public bool setStatusSending(String objId, Int64 postID)
        {
            return setStatusSending(objId, postID, null);
        }

        // wfNodeSendingFrom="Küldeményátadó" wfNodeSendingNext="ELOposta" wfNodeSentFrom="ELOposta" wfNodeSentNext="Küldeményátvevő"
        internal Boolean moveNextIfPostWf(String wfId, String attributeNameFrom, String attributeNameTo, bool shouldForward)
        {
            IEnumerable<WFNode> sendingNodes = null;
            IEnumerable<XElement> wfconfigs = null;
            LinkedList<int> nextNodeIds = new LinkedList<int>();

            bool res = false;
            // do we have a workflow with this ID?
            WFDiagram wfd = _iXConnection.Ix.checkoutWorkFlow(wfId, WFTypeC.ACTIVE, WFDiagramC.mbAll, LockC.NO);
            List<WFNode> anodes = getActiveNodes(wfd);
            List<WFNode> nnodes = getNextNodes(wfd);
            WFNode[] nodes = wfd.nodes;
            // can the workflow we just found, be a Post wf? Check the template name
            wfconfigs = cfg.getPConfig().Element("Postazo").Elements("search")
                .Where(x => x.Attribute("wfTemplateName") != null)
                .Where(x => x.Attribute("wfTemplateName").Value.Equals(wfd.templateName));
            foreach(XElement wfItem in wfconfigs) {
                sendingNodes = anodes.Where(T=>T.name.Equals(wfItem.Attribute(attributeNameFrom).Value));
                foreach(WFNode sendWfNode in sendingNodes)
                {
                    // if we got here, then it is a post wf, the template name is OK and the actual node name is OK
                    res = true;
                    if (shouldForward) {
                        WFNode nextnode = findNodeFromArray(nnodes, wfItem, attributeNameTo);
                        if (nextnode != null)
                        {
                            res = NextNode(wfd, sendWfNode, nextnode);
                        }
                    }
                }
            }
            return res;
        }

        private WFNode findNodeFromArray(List<WFNode> nnodes, XElement wfItem, String nodename)
        {
            try
            {
                IEnumerable<WFNode> nextNodes = null;
                nextNodes = nnodes.Where(T => T.name.Equals(wfItem.Attribute(nodename).Value));
                return nextNodes.First();
            }
            catch (Exception)
            {
                //ignore, since the wf forwarding to next node is not necessary
                return null;
            }
        }

        internal Boolean WfSending(String wfId) 
        {
            try
            {
                return moveNextIfPostWf(wfId, "wfNodeSendingFrom", "wfNodeSendingNext", shouldForward: true);
            }
            catch { }
            return false;
        }

        //achtung!! ez csak akkor megy, ha nincs egy borítékba téve több ilywn wf vezérelt postázás
        internal Boolean WfSent(String wfId)
        {
            try
            {
                return moveNextIfPostWf(wfId, "wfNodeSentFrom", "wfNodeSentNext", shouldForward: true);
            }
            catch { }
            return false;
        }

        internal String setObjStatusandGetEnvelopeNo(EditInfo_and_Map editInfo_and_Map, Int64 postID, String trackno, String statusFrom, String statusTo, XElement processingField, DataRow sor, bool parseAllConfig)
        {
            String envelopeNo = null;
            String newtrackno = null;
            if (editInfo_and_Map == null || editInfo_and_Map.editInfo == null || editInfo_and_Map.editInfo.mask == null || editInfo_and_Map.editInfo.mask.lines == null || editInfo_and_Map.editInfo.mask.lines.Length < 2)
            {
                log.Warn("checkout error - editinfo/details");
                return null;
            }
            envelopeNo = getField(cfg.getTracknoFieldEloName(), editInfo_and_Map);

            try
            {
                string statusFieldName = processingField.Attribute("ELOName").Value;
                if (getField(statusFieldName, editInfo_and_Map).Equals(processingField.Attribute(statusFrom).Value))
                {
                    log.Debug(statusFieldName + " -> " + processingField.Attribute(statusTo).Value);
                    setField(statusFieldName, editInfo_and_Map, processingField.Attribute( statusTo ).Value);

                    // 2015.07.20: miért is írjuk visszatöltéskor felül a ragszámot??? A SentSord felülírja ha kell..

                    //if (trackno != null && !String.Empty.Equals(trackno))
                    //{
                    //    setField(cfg.getTracknoFieldName(), ei.sord, trackno);
                    //}
                    //else
                    //{
                    //    setField(cfg.getTracknoFieldName(), ei.sord, postID.ToString());
                    //}
                    // 2015.07.20 /

                    newtrackno = String.IsNullOrWhiteSpace(trackno) ? $"{postID}" : trackno;
                    envelopeNo = String.IsNullOrWhiteSpace(envelopeNo) ? newtrackno : envelopeNo;

                    if (!String.IsNullOrWhiteSpace( envelopeNo ))
                    {
                        log.Debug(String.Format("Plausible Envelope no: {0}, trackno: {1}", envelopeNo, newtrackno));
                        String trackNoFieldName = cfg.getTracknoFieldEloName();
                        // since 2020.08.05
                        //setField(trackNoFieldName, editInfo_and_Map, newtrackno);
                        if (!string.IsNullOrWhiteSpace(envelopeNo))
                        {
                            setField(trackNoFieldName, editInfo_and_Map, envelopeNo);
                        }
                        // since 2020.08.05 /
                    }
                    // 2016.12.16 /

                    if (parseAllConfig)
                    {
                        sentSord(editInfo_and_Map, sor);
                    }
                    else
                    {
                        // ISSUE #1279
                        foreach (XElement xe in processingField.Elements())
                        {
                            if ("Processing".Equals(xe.Name.LocalName))
                            {
                                String eloname = xe.Attribute("ELOName").Value;
                                String procVal = xe.Attribute("value").Value;
                                List<DocMaskLine> l = new List<DocMaskLine>(editInfo_and_Map.editInfo.mask.lines.Where(x => eloname.Equals(x.key)));
                                if (l != null && l.Count == 1)
                                {
                                    if (l[0].type == DocMaskLineC.TYPE_ISO_DATE) 
                                        procVal = procVal.Replace("%DATE%", DateTime2IsoString(DateTime.Today));
                                }
                                procVal = procVal.Replace("%DATE%", DateTime.Now.ToShortDateString());
                                procVal = procVal.Replace("%TIME%", DateTime.Now.ToShortTimeString());
                                procVal = procVal.Replace("%USER%", _iXConnection.LoginResult.user.name);
                                setField(eloname, editInfo_and_Map, procVal);
                            }
                        }
                        // \ISSUE #1279

                    }
                }
                else
                {
                    log.Warn($"Wrong source status {getField(statusFieldName, editInfo_and_Map)} != {processingField.Attribute(statusFrom).Value}");
                }
                _iXConnection.Ix.checkinSord(editInfo_and_Map.editInfo.sord, SordC.mbAll, LockC.YES);
                if (AllowMapData)
                {
                    _iXConnection.Ix.checkinMap(MapDomainC.DOMAIN_SORD, editInfo_and_Map.mapId, editInfo_and_Map.objId, editInfo_and_Map.mapData.items, LockC.YES);
                }
            }
            catch (Exception ex)
            {
                log.Warn("Státusz állítás hiba 3583 issue ", ex);
                _iXConnection.Ix.checkinSord(editInfo_and_Map.editInfo.sord, SordC.mbAll, LockC.NO);
                if (AllowMapData)
                {
                    _iXConnection.Ix.checkinMap(MapDomainC.DOMAIN_SORD, editInfo_and_Map.mapId, editInfo_and_Map.objId, editInfo_and_Map.mapData.items, LockC.NO);
                }
            }
            return envelopeNo;
        }
        internal EditInfo_and_Map getEditInfo_and_Map(String objId)
        {
            EditInfo o = _iXConnection.Ix.checkoutSord(objId, new EditInfoZ(EditInfoC.mbKeywordMembers|EditInfoC.mbMask|EditInfoC.mbMaskNames, new SordZ(SordC.mbAllMembers|SordC.mbObjKeys)), LockC.NO);
            MapData m = null;
            if (AllowMapData)
            {
                m = _iXConnection.Ix.checkoutMap(MapDomainC.DOMAIN_SORD, Convert.ToString(o.sord.id), null, LockC.NO);
            }
            return new EditInfo_and_Map(o, m);
        }

        internal EditInfo_and_Map getEditInfoForPostItem(String objId)
        {
            String IDField = "";
            EditInfo_and_Map res = null;
            try
            {
                IDField = cfg.fields.First(x => x.eloUniqueKey).ELOName;
                //        cfg.getPConfig().Element("Postazo").Element("Fields").Elements().First<XElement>(FindWinPaIDItem).Attribute("ELOName").Value;
                switch (IDField)
                {
                    case "ObjId":
                        res = getEditInfo_and_Map(objId);
                        break;
                    default:
                        string checkoutid = string.Format("OKEY: {0} = {1}", IDField, objId);
                        res = getEditInfo_and_Map(checkoutid);
                        break;
                }
            }
            catch (Exception ex)
            {
                //Its a workflow for sure, no such ID
                log.Debug("Cannot check sord out. ex:" + ex.Message);
                log.Debug(IDField + " = " + objId);
            }
            return res;
        }

        /// <summary>
        /// Set Postazo record status to "sending"
        /// </summary>
        /// <param name="objId">ELO object ID</param>
        /// <param name="postID">Winpa/Postazo ID</param>
        /// <param name="trackno">Envelope Track Number</param>
        /// <returns></returns>
        public bool setStatusSending(String objId, Int64 postID, String trackno)
        {
            bool res = false;
            res = WfSending(objId);
            EditInfo_and_Map editInfo_and_Map = null;
            if (!res)
            {
                XElement processingField = cfg.getPConfig().XPathSelectElement("/Postazo/Fields/Field[@processing]");
                try
                {
                    editInfo_and_Map = getEditInfo_and_Map(objId);
                    LogDb.getLogDb().logEvent(LogDb.LogdbEventType.Pushed, editInfo_and_Map);
                }
                catch (Exception ex)
                {
                    log.Warn("logdb error ", ex);
                }
                try
                {
                    res = setObjStatusandGetEnvelopeNo(editInfo_and_Map, postID, trackno, "toPrePay", "processing", processingField, null, false) != null;
                }
                catch (Exception e)
                {
                    log.Error("setStatusSending",e);
                }
                try
                {
                    LogDb.getLogDb().logEvent(LogDb.LogdbEventType.Pushed, editInfo_and_Map);
                }
                catch (Exception ex)
                {
                    log.Warn("logdb error ", ex);
                }
            }
            return res;
        }

        /// <summary>
        /// Set Postazo record status to "sent"
        /// </summary>
        /// <param name="objId">ELO object ID</param>
        /// <param name="sor">screen row</param>
        /// <returns></returns>
        public bool setStatusSent(String objId, DataRow sor)
        {
            long postID;
            log.Debug("WinpaId: " + getPostazoId(sor));
            if (!long.TryParse(getPostazoId(sor), out postID))
            {
                log.Error("WinPA ID is bogus. Cannot convert to Long");
                return false;
            }
            log.Debug($"setObjStatus on {postID}");
            objId = postID.ToString("F0");
            bool res = false;
            log.Debug($"is sent wf id: {objId}");
            res = WfSent(objId);
            if (!res)
            {
                log.Debug("is sent obj id: " + objId);
                XElement processingField = cfg.getPConfig().XPathSelectElement("/Postazo/Fields/Field[@processing]");
                string trackno = getFieldFromDatarow(cfg.getTracknoFieldPostazoName(), sor);
                String envelopeNo = null;
                log.Debug($"trackno: {trackno}");
                try
                {
                    EditInfo_and_Map editInfo_and_Map = getEditInfo_and_Map(objId);
                    envelopeNo = setObjStatusandGetEnvelopeNo(editInfo_and_Map, postID, trackno, "processing", "PrePayed", processingField, sor, true);
                    res = (envelopeNo != null);
                    log.Debug("status set");
                    //BORÍTÉKOK KIKÜLDÉSE
                    LinkedList<EditInfo_and_Map> envelops = null;
                    String keresokulcs = "";
                    if (!String.IsNullOrWhiteSpace(envelopeNo))
                    {
                        keresokulcs = envelopeNo;
                        envelops = findEnvelopeContents(processingField.Attribute("ELOName").Value, processingField.Attribute("processing").Value, cfg.getTracknoFieldEloName(), envelopeNo);
                    }
                    else
                    {
                        keresokulcs = getFieldFromDatarow("id", sor);
                        if (keresokulcs != null)
                            envelops = findEnvelopeContents(processingField.Attribute("ELOName").Value, processingField.Attribute("processing").Value, cfg.getTracknoFieldEloName(), getFieldFromDatarow("id", sor));
                    }
                    //if (MessageBox.Show("Tovább? " + envelops.Count + "db boríték. Keresőkulcs: " + envelopeNo, "debug", MessageBoxButtons.YesNo) == DialogResult.No) envelops = null;
                    if (envelops != null)
                    {
                        foreach(EditInfo_and_Map es in envelops)
                        {
                            // neither one is null
                            LogDb.getLogDb().logEvent(LogDb.LogdbEventType.SentSord, es);
                            res |= (setObjStatusandGetEnvelopeNo(es, postID, trackno, "processing", "PrePayed", processingField, sor, true) != null);
                            try
                            {
                                LogDb.getLogDb().logEvent(LogDb.LogdbEventType.Pushed, es);
                            }
                            catch (Exception ex)
                            {
                                log.Warn("logdb error setObjStatusandGetEnvelopeNo ", ex);
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    log.Error("setStatusSent",e);
                }
            }
            log.Debug("setStatusSent is " + res);
            return res;
        }

        private LinkedList<EditInfo_and_Map> findEnvelopeContents(string fieldName1, string value1, string fieldName2, string value2)
        {
            log.Debug("findEnvelopeContents");
            log.Debug(fieldName1);
            log.Debug(value1);
            log.Debug(fieldName2);
            log.Debug(value2);
            LinkedList<EditInfo_and_Map> res = new LinkedList<EditInfo_and_Map>();
            FindResult fsords = null;
            try
            {
                ObjKey key = new ObjKey();
                key.name = fieldName1;
                key.data = new String[] { value1 };
                ObjKey key2 = new ObjKey();
                key2.name = fieldName2;
                key2.data = new String[] { value2 };
                FindInfo findInfo = new FindInfo();
                FindByIndex findex = new FindByIndex();
                findex.objKeys = new ObjKey[] { key, key2 };
                findInfo.findByIndex = findex;
                // assumed fvm issue #3092
                if (findInfo.findOptions != null)
                {
                    findInfo.findOptions.searchMode = SearchModeC.AND;
                } 
                else
                {
                    findInfo.findOptions = new FindOptions();
                    findInfo.findOptions.searchMode = SearchModeC.AND;
                }
                // assumed fvm issue #3092 /
                fsords = _iXConnection.Ix.findFirstSords( findInfo, 200, SordC.mbLean );
                foreach (Sord found in fsords.sords)
                {
                    res.AddLast(getEditInfo_and_Map(found.guid));
                }
            }
            finally
            {
                if (fsords != null)
                {
                    _iXConnection.Ix.findClose( fsords.searchId );
                }
            }
            log.Debug("findEnvelopeContents result length: " + res.Count);
            return res;
        }


        /// <summary>
        /// A belső adattábla inicializálása
        /// </summary>
        /// <remarks>
        /// ELO mezők +
        /// Req (kötelező)
        /// Dir (irány: Elo, Winpa, sync)
        /// Visible (látható e a GUIn)
        /// WinPaGDB (Winpa szerinti mező neve)
        /// Order (sorrend a GUIn)
        /// </remarks>
        private void initmyTable()
        {
            myTable = new DataTable();
            //add columns
            foreach(PostaConfigField pcf in cfg.fields)
            {
                try
                {
                    DataColumn dc = new DataColumn(pcf.ELOName, typeof(string));
                    dc.Caption = pcf.VisibleName;
                    dc.MaxLength = string.IsNullOrWhiteSpace(pcf.maxLength) ? 100 : Int32.Parse(pcf.maxLength);
                    if (dc.ExtendedProperties != null && pcf != null)
                    {
                        if (!string.IsNullOrEmpty(pcf.Req))
                            dc.ExtendedProperties.Add("Req", pcf.Req);
                        if (!string.IsNullOrEmpty(pcf.Dir))
                            dc.ExtendedProperties.Add("Dir", pcf.Dir);
                        if (!string.IsNullOrEmpty(pcf.Visible))
                            dc.ExtendedProperties.Add("Visible", pcf.Visible);
                        if (!string.IsNullOrEmpty(pcf.PostazoFieldName))
                            dc.ExtendedProperties.Add("WinPaGDB", pcf.PostazoFieldName);
                        dc.ExtendedProperties.Add("Order", pcf.Order);
                    }
                    myTable.Columns.Add(dc);
                }
                catch (Exception ex) {
                    log.Error("Config <field> error", ex);
                }
            }
        }

        /// <summary>
        /// Kiküldendő levelek gyűjtése
        /// </summary>
        /// <remarks>
        /// keresés mask és metaadatok alapján (kiküldendő státusz pl
        /// keresés WF és aktív node alapján (postázás feladat)
        /// </remarks>
        /// <returns>true: sikerült</returns>
        public async Task<bool> getOutboxMessages(gui.MainWindow mainWindow)
        {
            //search
            log.Debug("getOutboxMessages start");
            log.Debug(PostaConfig.getPostaConfig().getPConfig().Element("Postazo").Name);
            log.Debug(cfg.getPConfig().Element("Postazo").Name);
            log.Debug(cfg.getPConfig().Element("Postazo").Elements("search").ToString());
            foreach (XElement e in cfg.getPConfig().Element("Postazo").Elements("search"))
            {
                log.Debug("XElement: " + e.Name);
                if (e.Attribute("maskname") != null)
                {
                    String sMaskName = e.Attribute("maskname").Value;
                    List<ObjKey> skeys = new List<ObjKey>();
                    foreach (XElement field in e.Elements())
                    {
                        try
                        {
                            String fName = field.Attribute("name").Value;
                            String fValue = field.Attribute("value").Value;
                            ObjKey ok = new ObjKey();
                            ok.name = fName;
                            ok.data = new String[] { fValue };
                            skeys.Add(ok);
                            log.Debug("FindInfo field " + fName + " == " + fValue);
                        }
                        catch (Exception ex)
                        {
                            log.Warn("getOutboxMessages: " + ex.Message);
                        }
                    }
                    try
                    {
                        //add rows1
                        log.Info("find ELO objects on " + sMaskName);
                        await Task.Run(() =>
                        {
                            FindObjects(sMaskName, skeys.ToArray(), myTable, mainWindow);
                            myTable.DefaultView.Sort = cfg.getPConfig().Element("Postazo").Element("SortOrder").Attribute("text").Value;
                        });
                    }
                    catch (Exception ex)
                    {
                        log.Debug(ex.StackTrace);
                    }
                }

                if (e.Attribute("wfTemplateName") != null) 
                {
                    String tName = e.Attribute("wfTemplateName").Value;
                    String nName;
                    try 
                    {
                        nName = e.Attribute("wfNodeSendingFrom").Value;
	                }
	                catch (Exception)
	                {
		                nName = "";
	                }
                    String user1 = "";
                    String user2 = "";
                    foreach (XElement field in e.Elements())
                    {
                        try
                        {
                            switch (field.FirstAttribute.Name.LocalName)
                            {
                                case "Department1":
                                    user1 = field.FirstAttribute.Value;
                                    break;
                                case "Department2":
                                    user2 = field.FirstAttribute.Value;
                                    break;
                            }
                        }
                        catch (Exception ex)
                        {
                            log.Debug("getOutboxMessages (flow): " + ex.Message);
                        }
                    }
                    try
                    {
                        findWorkflows(tName, new int[] { getUserId( user1), getUserId(user2) }, nName, myTable);
                    }
                    catch (Exception ex)
                    {
                        log.Debug("getOutboxMessages (flow): " + ex.Message);
                    }
                }
            }
            return true;
        }


        /// <summary>
        /// Kiküldve státusz beállítása a megadott Sordon
        /// </summary>
        /// <param name="editsord">Sord EditInfo</param>
        /// <param name="sor">Belső adattábla sora</param>
        private void sentSord(EditInfo_and_Map editsord, DataRow sor)
        {
            try 
            { 
                LogDb.getLogDb().logEvent(LogDb.LogdbEventType.SentSord, editsord);
            }
            catch (Exception ex)
            {
                log.Warn("Error DB logging", ex);
            }

            foreach (PostaConfigField pcf in cfg.fields.Where(x=> "P".Equals(x.Dir) || "S".Equals(x.Dir)))
            {
                log.Debug(pcf.ELOName + " <- ");
                try
                {
                    if (!String.IsNullOrWhiteSpace(pcf.PrePayed))
                    {
                        string setValue = pcf.PrePayed;
                        if ("%USER%".Equals(pcf.PrePayed))
                            setValue = cfg.getPConfig().Element("Postazo").Element("serviceUser").Attribute("text").Value;
                        else if ("%DATE%".Equals(pcf.PrePayed))
                            setValue = DateTime2IsoString(DateTime.Today);
                        log.Debug("     <-" + setValue);
                        setField(pcf.ELOName, editsord, setValue);
                        continue;
                    }

                    if ("1".Equals(pcf.NoAutoCopy))
                    {
                        string value = "";
                        switch (pcf.ELOName)
                        {
                            case "EXPUSER":
                            case "POST_USER":
                                value = cfg.getPConfig().Element("Postazo").Element("serviceUser").Attribute("text").Value;
                                break;
                            case "EXPDATE":
                            case "POST_DATE":
                                setField(pcf.ELOName, editsord, DateTime.Today);
                                value = null;
                                break;
                            case "RECEDEP":
                                value = "";
                                String d1 = sor.Field<String>(pcf.PostazoFieldName);
                                foreach (XElement d in pcf.aDictionary)
                                {
                                    if (d1.StartsWith(d.Attribute("ELOName").Value)) {
                                        value = d.Attribute(cfg.PostazoFieldName).Value;
                                    }
                                }
                                break;
                            default:
                                if (pcf.aDictionary != null)
                                {
                                    value = sor.Field<String>(pcf.PostazoFieldName);
                                    foreach (XElement d in pcf.aDictionary)
                                    {
                                        try
                                        {
                                            value = value.Replace(d.Attribute(cfg.PostazoFieldName).Value, d.Attribute("ELOName").Value);
                                        }
                                        catch (Exception)
                                        {
                                        }
                                    }
                                }
                                break;
                        }
                        if (value != null)
                        {
                            log.Debug($"     <- {value}");
                            setField(pcf.ELOName, editsord, value);
                        }
                    }
                    else
                    {
                        log.Debug("     <-" + sor.Field<String>(pcf.PostazoFieldName));
                        setField(pcf.ELOName, editsord, sor.Field<String>(pcf.PostazoFieldName));
                    }
                }
                catch (Exception exc)
                {
                    log.Debug("setField as String failed, still trying as integer " + exc);
                    try
                    {
                        log.Debug("     <-" + sor.Field<Int64>(pcf.PostazoFieldName).ToString());
                        setField(pcf.ELOName, editsord, sor.Field<Int64>(pcf.PostazoFieldName).ToString());
                    }
                    catch (Exception ex)
                    {
                        log.Warn("SetField failed", ex);
                    }
                }
            } // postconfig.fields
        }

        private string getPostazoId(DataRow sor)
        {
            string oi = getFieldFromDatarow(cfg.eloFields["ObjId"].PostazoFieldName, sor);
            if (oi != null && oi.Length>1 && oi.Contains('.'))
            {
                string[] aoi = oi.Split('.');
                if (aoi != null && aoi.Length == 2)
                {
                    return (aoi[0]).Trim();
                }
            }
            //if (oi !=null && oi.Trim().EndsWith(".0")) oi = oi.Replace(".0", "");
            //if (oi != null && oi.Trim().EndsWith(".")) oi = oi.Replace(".", "");
            return oi;
        }

        /// <summary>
        /// extracts and converts the named field's value from datatable.datarow to string
        /// </summary>
        /// <param name="fieldName">field name requested</param>
        /// <param name="sor">datarow</param>
        /// <returns></returns>
        public static string getFieldFromDatarow(String fieldName, DataRow sor)
        {
            // mantis #3856
            if (sor[fieldName] == System.DBNull.Value) return null;
            if (sor.Table.Columns.Contains(fieldName))
            {
                Type colType = sor.Table.Columns[fieldName].DataType;
                if (colType.Equals(typeof(Boolean)))
                    return sor.Field<Boolean>(fieldName).ToString();
                if (colType.Equals(typeof(Byte)))
                    return sor.Field<Byte>(fieldName).ToString();
                if (colType.Equals(typeof(Char)))
                    return sor.Field<Char>(fieldName).ToString();
                if (colType.Equals(typeof(DateTime)))
                    return sor.Field<DateTime>(fieldName).ToString("yyyyMMdd");;
                if (colType.Equals(typeof(Decimal)))
                    return sor.Field<Decimal>(fieldName).ToString("0.#");
                if (colType.Equals(typeof(Double)))
                    return sor.Field<Double>(fieldName).ToString("0.#");
                if (colType.Equals(typeof(Single)))
                    return sor.Field<Single>(fieldName).ToString("0.#");
                if (colType.Equals(typeof(String)))
                    return sor.Field<String>(fieldName);
                if (colType.Equals(typeof(Int16)))
                    return sor.Field<Int16>(fieldName).ToString();
                if (colType.Equals(typeof(Int32)))
                    return sor.Field<Int32>(fieldName).ToString();
                if (colType.Equals(typeof(Int64)))
                    return sor.Field<Int64>(fieldName).ToString();
                if (colType.Equals(typeof(UInt16)))
                    return sor.Field<UInt16>(fieldName).ToString();
                if (colType.Equals(typeof(UInt32)))
                    return sor.Field<UInt32>(fieldName).ToString();
                if (colType.Equals(typeof(UInt64)))
                    return sor.Field<UInt64>(fieldName).ToString();
                if (colType.Equals(typeof(TimeSpan)))
                    return sor.Field<TimeSpan>(fieldName).ToString();
                if (colType.Equals(typeof(SByte)))
                    return sor.Field<SByte>(fieldName).ToString();
                if (colType.Equals(typeof(Guid)))
                    return sor.Field<Guid>(fieldName).ToString();
            }
            return null;
        }

        /// <summary>
        /// ELO login
        /// </summary>
        /// <param name="cfg"></param>
        /// <returns></returns>
        public bool login(PostaConfig cfg)
        {
            //this.cfg = cfg;
            XName xname = XName.Get("Postazo");

            XElement xd = cfg.getPConfig().Element("Postazo");
            foreach (XElement xd2 in xd.Elements()) {
                String n = xd2.Name.ToString();
            }
            
            String ixUrl = cfg.getPConfig().Element("Postazo").Element("IXURL").Attribute("text").Value;
            String userName = cfg.getPConfig().Element("Postazo").Element("serviceUser").Attribute("text").Value;
            String password = PwdHandler.decrypt(cfg.getPConfig().Element("Postazo").Element("servicePass").Attribute("text").Value);
            String language = cfg.getPConfig().Element("Postazo").Element("language").Attribute("text").Value;
            String country = cfg.getPConfig().Element("Postazo").Element("country").Attribute("text").Value;
            if (! String.IsNullOrEmpty(language) && ! String.IsNullOrEmpty(country))
            {
                return login(ixUrl, userName, password, language, country);
            }
            else 
            {
                return login(ixUrl, userName, password);
            }
        }

        /// <summary>
        /// ELO mező értékének beállítása
        /// </summary>
        /// <param name="fieldName">Mező neve</param>
        /// <param name="editInfo_and_Map">ELO objektum adatai</param>
        /// <param name="value">Beállítandó érték</param>
        protected void setField(string fieldName, EditInfo_and_Map editInfo_and_Map, DateTime value)
        {
            PostDateType dateFieldType = PostDateType.unknown;
            DocMaskLine l = editInfo_and_Map.editInfo.mask.lines.Where(x => fieldName.Equals(x.key)).FirstOrDefault();
            if (l != null)
            {
                if (l.type == DocMaskLineC.TYPE_ISO_DATE) dateFieldType = PostDateType.isodate;
                if (l.type == DocMaskLineC.TYPE_TEXT) dateFieldType = PostDateType.text;
                if (l.type == DocMaskLineC.TYPE_DATE) dateFieldType = PostDateType.text;
            }
            if (dateFieldType == PostDateType.isodate)
            {
                setField(fieldName, editInfo_and_Map, DateTime2IsoString(value));
            }
            else
            {
                setField(fieldName: fieldName, editInfo_and_Map, value.ToShortDateString());
            }
        }

        /// <summary>
        /// ELO mező értékének beállítása
        /// </summary>
        /// <param name="fieldName">Mező neve</param>
        /// <param name="editInfo_and_Map">ELO objektum adatai</param>
        /// <param name="value">Beállítandó érték</param>
        protected void setField(string fieldName, EditInfo_and_Map editInfo_and_Map, String value)
        {
            log.Debug("setField " + fieldName);
            log.Debug("setField " + editInfo_and_Map.name);
            log.Debug("setField " + value);
            int? fieldId = getFieldId(editInfo_and_Map, fieldName);
            if ((AllowMapData && fieldName.StartsWith(C_MAPPREFIX)))
            {
                string mapFieldName = fieldName.StartsWith(C_MAPPREFIX) ? fieldName.Substring(C_MAPPREFIX_LEN) : fieldName;
                KeyValue item = editInfo_and_Map.mapData.items.Where(x => x.key.Equals(mapFieldName)).FirstOrDefault();
                if (item != null)
                {
                    item.value = value;
                }
                else
                {
                    item = new KeyValue();
                    item.key = mapFieldName;
                    item.value = value;
                    var newList = editInfo_and_Map.mapData.items.ToList();
                    newList.Add(item);
                    editInfo_and_Map.mapData.items = newList.ToArray();
                }
            }
            else
            {
                setFieldA(fieldName, fieldId, editInfo_and_Map, new string[] { value });
            }
            log.Debug("SetField done: " + fieldName + " = " + getField(fieldName, editInfo_and_Map));
        }

        /// <summary>
        /// ELO mező értékének beállítása
        /// </summary>
        /// <param name="fieldName">Mező neve</param>
        /// <param name="editInfo_and_Map">ELO objektum adatai</param>
        /// <param name="value">Beállítandó érték</param>
        protected void setFieldA(string fieldName, int? fieldId, EditInfo_and_Map editInfo_and_Map, String[] value)
        {
            for (int i = 0; i< editInfo_and_Map.objKeys.Length; i++)
            {
                if (editInfo_and_Map.objKeys[i].name.Equals(fieldName))
                {
                    editInfo_and_Map.objKeys[i].data = value;
                    return;
                }
            }
            log.Debug($"Adding new field {fieldName} to Sord {editInfo_and_Map.name}");
            int lastOKey = editInfo_and_Map.objKeys.Length;
            log.Debug($"lastOKey = {lastOKey}"); 
            ObjKey[] okeys = new ObjKey[lastOKey+1];
            editInfo_and_Map.objKeys.CopyTo(okeys, 0);
            okeys[lastOKey] = new ObjKey();
            okeys[lastOKey].data = value;
            okeys[lastOKey].name = fieldName;
            if (fieldId != null)
                okeys[lastOKey].id = (int)fieldId;
            editInfo_and_Map.editInfo.sord.objKeys = okeys;
            return;
        }

        /// <summary>
        /// ELO mező értéke
        /// </summary>
        /// <param name="s">Sord</param>
        /// <param name="fieldName">Mező neve vagy száma</param>
        /// <returns></returns>
        protected int? getFieldId(EditInfo_and_Map editInfo_And_Map, string fieldName)
        {
            for (int i = 0; i < editInfo_And_Map.editInfo.mask.lines.Length; i++)
            {
                if (editInfo_And_Map.editInfo.mask.lines[i].name.Equals(fieldName))
                {
                    return editInfo_And_Map.editInfo.mask.lines[i].id;
                }
            }
            log.Debug($"Mask and field name mismatch - is this a MAP field? {editInfo_And_Map.name}.{fieldName}");
            log.Debug($"Mask and field name mismatch: {editInfo_And_Map.editInfo.mask.name}.{fieldName}");
            return null;
        }

        /// <summary>
        /// ELO login
        /// </summary>
        /// <param name="ixUrl"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public bool login(String ixUrl, String userName, String password)
        {
            return login(ixUrl,userName,password,"hu","HU");
        }

        /// <summary>
        /// ELO login
        /// </summary>
        /// <param name="ixUrl"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="language"></param>
        /// <param name="country"></param>
        /// <returns></returns>
        public bool login(String ixUrl, String userName, String password, String language, String country)
        {
            IXConnFactory iXConnFactory = null;
            try
            {
                ClientInfo _clientInfo = new ClientInfo();
                _clientInfo.language = language;
                _clientInfo.country = country;
                //_iXClient = new IXClient(ixUrl);
                //_loginResult = _iXClient.login(_clientInfo, userName, password,
                //        "ELOPosta", null);
                //_clientInfo = _loginResult.clientInfo;
                iXConnFactory = new IXConnFactory(ixUrl, "ELOPosta", "1.0");
                _iXConnection = iXConnFactory.Create(_clientInfo, userName,
                        password, "ELOPosta", "");
            }
            catch (Exception e)
            {
                log.Debug("ixUrl:" + ixUrl);
                log.Debug("userName:" + userName);
                log.Fatal("Connect failed: " + e.Message);
                return false;
            }
            t = new System.Timers.Timer(200000);
            t.Elapsed += new System.Timers.ElapsedEventHandler(alive);
            t.Start();
            return true;
        }

        /// <summary>
        /// KeepAlive worker
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        public void alive(object source, System.Timers.ElapsedEventArgs e)
        {
            _iXConnection.Ix.alive();
        }
        
        /// <summary>
        /// ELO logout
        /// cleanup
        /// </summary>
        /// <returns></returns>
        public bool logout()
        {
            try
            {
                if(_iXConnection != null && _iXConnection.Ix != null)
                    _iXConnection.Ix.logout();

                if (t != null)
                    t.Stop();

                t = null;
                _iXConnection = null;
                myTable = null;
                return true;
            }
            catch (Exception e)
            {
                log.Info("Logout failed: " + e.Message);
            }
            return false;
        }

        /// <summary>
        /// ELO maszk neve, ID alapján
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private String getMaskId(String name)
        {
            lock (_maskNamesLock)
            {
                if (_maskNames == null)
                {
                    _maskNames = new Dictionary<String, String>();
                    _maskCache = new Dictionary<String, DocMask>();
                    EditInfo editInfo = _iXConnection.Ix.createSord(null, null, new EditInfoZ(EditInfoC.mbMaskNames, SordC.mbMin));
                    foreach (MaskName maskName in editInfo.maskNames)
                    {
                        _maskNames.Add(maskName.name, Convert.ToString(maskName.id));
                        log.Info("Masknames:" + maskName.name + " - " + Convert.ToString(maskName.id));
                        DocMask mask = _iXConnection.Ix.checkoutDocMask(name, DocMaskC.mbAll, LockC.NO);
                        if (mask != null)
                        {
                            _maskCache[name] = mask;
                        }
                    }
                }
            }
            String ret_val = null;
            if (_maskNames.TryGetValue(name, out ret_val))
            {
                if (ret_val != null)
                {
                    log.Debug("MaskName: " + name + " -> " + ret_val);
                    return ret_val;
                }
            }
            log.Error("There is no MaskID for " + name);
            foreach (KeyValuePair<String, String> pair in _maskNames)
            {
                log.Debug("Masknames cached:" + pair.Key + " - " + pair.Value);
            }
            // Returns basic entry
            return "1";
        }

        /// <summary>
        /// Általános kereső
        /// </summary>
        /// <param name="maskId"></param>
        /// <param name="keys"></param>
        /// <param name="ret"></param>
        /// <param name="mainWindow">status feedback</param>
        private void FindObjects(String maskId, ObjKey[] keys, DataTable ret, gui.MainWindow mainWindow)
        {
            FindInfo findInfo = new FindInfo();
            FindByIndex findex = new FindByIndex();
            findex.maskId = maskId;
            findex.objKeys = keys;
            findInfo.findByIndex = findex;
            FindOptions fopt = new FindOptions();
            fopt.searchMode = SearchModeC.AND;
            findInfo.findOptions = fopt;
            int maxHit = 0;
            FindResult res;
            try
            {
                try
                {
                    maxHit = int.Parse(cfg.getPConfig().Element("Postazo").Element("maxFoundEntry").Attribute("value").Value);
                }
                catch (Exception) { }
                if (maxHit == 0) maxHit = 200;
                res = _iXConnection.Ix.findFirstSords(findInfo, maxHit, SordC.mbLean);
                mainWindow.ProgressMax += res.sords.Count();
                //mainWindow.ProgressValue = 0F;

                foreach (Sord sord in res.sords)
                {
                    EditInfo_and_Map editInfo_and_Map = getEditInfo_and_Map(sord.guid);
                    DataRow nrow = ret.NewRow();
                    foreach (DataColumn dc in ret.Columns)
                    {
                        String df = (string)dc.ExtendedProperties["Dir"] == "I" ? calculateInternal(dc) : getField(dc.ColumnName, editInfo_and_Map);
//                        String df = (String)dc.ExtendedProperties["Visible"] == "Group" ? newEnvelope().ToString() : getField(dc.ColumnName, sord);
                        if (df.Length > dc.MaxLength)
                        {
                            nrow.SetField(dc, df.Substring(0, dc.MaxLength - 1));
                        }
                        else
                        {
                            nrow.SetField(dc, df);
                        }
                    }
                    ret.Rows.Add(nrow);
                    ++mainWindow.ProgressValue;
                    //mainWindow.StatusMessage = String.Format("{0} {1}", mainWindow.ProgressMax, mainWindow.ProgressValue);
                }
                int resCnt = res.sords.Length;
                while (res.moreResults)
                {
                    res = _iXConnection.Ix.findNextSords(res.searchId, resCnt, maxHit, SordC.mbLean);
                    resCnt += res.sords.Length;
                    mainWindow.ProgressMax += res.sords.Count();
                    foreach (Sord sord in res.sords)
                    {
                        EditInfo_and_Map editInfo_and_Map = getEditInfo_and_Map(sord.guid);
                        DataRow nrow = ret.NewRow();
                        foreach (DataColumn dc in ret.Columns)
                        {
                            String df = (String)dc.ExtendedProperties["Dir"] == "I" ? calculateInternal(dc) : getField(dc.ColumnName, editInfo_and_Map);
                            //String df = (String)dc.ExtendedProperties["Visible"] == "Group" ? newEnvelope().ToString() : getField(dc.ColumnName, sord);
                            if (df.Length > dc.MaxLength)
                            {
                                nrow.SetField(dc, df.Substring(0, dc.MaxLength - 1));
                            }
                            else
                            {
                                nrow.SetField(dc, df);
                            }
                        }
                        ret.Rows.Add(nrow);
                        ++mainWindow.ProgressValue;
                    }
                }
                _iXConnection.Ix.findClose(res.searchId);
                return;
            }
            catch (Exception ex)
            {
                log.Error("Error in findObjects: " + ex.StackTrace);
                throw new Exception("SearchException in findObjects");
            }
        }

        /// <summary>
        /// WF következő node-jai
        /// </summary>
        /// <param name="wfd"></param>
        /// <returns></returns>
        private List<WFNode> getNextNodes(WFDiagram wfd)
        {
            List<WFNode> actual = getActiveNodes(wfd);
            List<WFNode> ret = new List<WFNode>();

            List<WFNodeAssoc> assocs = new List<WFNodeAssoc>(wfd.matrix.assocs);
            List<WFNodeAssoc> assocsactual = new List<WFNodeAssoc>();
            foreach (WFNodeAssoc a in assocs)
            {
                foreach (WFNode n in actual)
                {
                    if (n.id == a.nodeFrom)
                    {
                        assocsactual.Add(a);
                        break;
                    }
                }
            }
            foreach (WFNode n in wfd.nodes)
            {
                foreach (WFNodeAssoc a in assocsactual)
                {
                    if (a.nodeTo == n.id)
                    {
                        ret.Add(n);
                        break;
                    }
                }
            }
            return ret;
        }

        /// <summary>
        /// WF aktív node-jai
        /// </summary>
        /// <param name="wfd"></param>
        /// <returns></returns>
        private List<WFNode> getActiveNodes(WFDiagram wfd)
        {
            List<WFNode> nodes = new List<WFNode>();
            foreach (WFNode n in wfd.nodes)
            {
                if (n.isNext == 1)
                {
                    nodes.Add(n);
                }
            }
            return nodes;
        }

        /// <summary>
        /// Aktív WF-k keresése template, userid alapján, aktív node neve
        /// </summary>
        /// <param name="templateName"></param>
        /// <param name="activeUserId"></param>
        /// <param name="nodeName"></param>
        /// <param name="ret">DataTable ahova a találatokat tölti</param>
        private void findWorkflows(String templateName, int[] activeUserId, String nodeName, DataTable ret) 
        {
            try
            {
                FindTasksInfo findTaskInfo = new FindTasksInfo();
                findTaskInfo.inclWorkflows = true;
                findTaskInfo.inclGroup = true;
                findTaskInfo.inclReminders = false;
                findTaskInfo.inclDeputy = true;
                findTaskInfo.lowestPriority = UserTaskPriorityC.LOWEST;
                findTaskInfo.highestPriority = UserTaskPriorityC.HIGHEST;
                
                log.Debug("Searching for Tasks");
                int maxHit = 200;
                try {
                    maxHit = int.Parse(cfg.getPConfig().Element("Postazo").Element("maxFoundEntry").Attribute("value").Value);
                } catch (Exception) {}
                if (maxHit == 0) maxHit = 200;
                FindResult res = _iXConnection.Ix.findFirstTasks(findTaskInfo, maxHit);
                log.Debug("Tasks found: " + res.count);
                log.Debug("Tasks found: " + res.tasks.Length);
                int resCnt = maxHit;
                bool firstrun = true;
                while (firstrun || res.moreResults)
                {
                    if (firstrun)
                    {
                        firstrun = false;
                    }
                    else
                    {
                        res = _iXConnection.Ix.findNextTasks(res.searchId, resCnt, maxHit);
                        resCnt += maxHit;
                    }
                    foreach (UserTask task in res.tasks)
                    {
                        WFCollectNode thisnode;
                        log.Debug("WF: " + task.wfNode.flowName );
                        if ((thisnode = task.wfNode) != null)
                        {
                            try
                            {
                                if (nodeName.Equals(task.wfNode.nodeName))
                                {
                                    WFDiagram wfd = _iXConnection.Ix.checkoutWorkFlow(task.wfNode.flowId.ToString(), WFTypeC.ACTIVE, WFDiagramC.mbAll, LockC.NO);
                                    DataRow nrow = addWorkflowToDataTable(ret, wfd, thisnode, nodeName);
                                    if (nrow != null)
                                    {
                                        ret.Rows.Add(nrow);
                                    }
                                }
                                else
                                {
                                    log.Debug("Skipping: " + nodeName + " != " + task.wfNode.nodeName);
                                }
                            }
                            catch (Exception ex)
                            {
                                log.Warn("{0} Can't access Sord data for workflow node " + nodeName, ex);
                            }
                        }
                    }
                }

                _iXConnection.Ix.findClose(res.searchId);
                if (ret == null) { throw new Exception("SearchException No workflows found"); }
                return;
            }
            catch (Exception ex)
            {
                log.Error("searching for workflows " + ex.Message);
                log.Error("searching for workflows " + ex.StackTrace);
                throw new Exception("SearchException in findWorkflows");
            }
        }

        /// <summary>
        /// Egy konkrét Workflow adataival a ret DataTable bővítése
        /// </summary>
        /// <param name="ret"></param>
        /// <param name="wFDiagram"></param>
        /// <param name="thisnode"></param>
        /// <param name="nodeName"></param>
        /// <returns></returns>
        private DataRow addWorkflowToDataTable(DataTable ret, WFDiagram wFDiagram, WFCollectNode thisnode, String nodeName)
        {
            List<XElement> aDictionary = new List<XElement>(cfg.getPConfig().Element("Postazo").Element("WFAddressDictionary").Elements("DictionaryElement"));
            log.Debug("WFAddressDictionary.Count" + aDictionary.Count);
            DataRow nrow = ret.NewRow();
            EditInfo_and_Map editMap = getEditInfo_and_Map(wFDiagram.objId);
            log.Debug("checked out" + editMap.editInfo.sord.name);
            List<WFNode> nextNode = getNextNodes(wFDiagram);
            XElement replacement;
            try
            {
                log.Debug("looking for WF address: " + nextNode[0].userName);
                replacement = aDictionary.Find(r => r.Attribute("Department1").Value == nextNode[0].userName);
                if (replacement == null)
                {
                    log.Error("Missing configuration entry for WFaddress " + nextNode[0].userName);
                    return null;
                }
                log.Debug(replacement.ToString());
            }
            catch (Exception ex)
            {
                log.Error("Error finding next node: " + ex.StackTrace);
                return null;
            }

            foreach (DataColumn dc in ret.Columns)
            {
                // ha ObjId a mező, akkor WF id kéne
                String df;
                if (dc.ColumnName == "ObjId")
                {
                    df = wFDiagram.id.ToString();
                }
                else
                {
                    df = (String)dc.ExtendedProperties["Visible"] == "Group" ?
                        newEnvelope().ToString() : getField(dc.ColumnName, editMap);
                }
                if (df.Length > dc.MaxLength)
                {
                    nrow.SetField(dc.ColumnName, df.Substring(0, dc.MaxLength - 1));
                }
                else
                {
                    nrow.SetField(dc, df);
                }
            }
            // update adresses from Workflow-addressing-dictionary
            foreach (XAttribute xa in replacement.Attributes())
            {
                try
                {
                    nrow.SetField(xa.Name.LocalName, xa.Value);

                }
                catch (ArgumentException)
                {
                    //sink
                }
            }

            if (String.IsNullOrEmpty(nodeName) || nodeName.Equals(thisnode.nodeName))
            {
                return nrow;
            }
            return null;
        }

        /// <summary>
        /// Címzettek száma a címzett mezőben
        /// </summary>
        /// <param name="sord"></param>
        /// <returns></returns>
        private static int cntAddresses(Sord sord)
        {
            int cnt = 0;
            XDocument _config = PostaConfig.getPostaConfig().getPConfig();
            ObjKey[] ok = sord.objKeys;
            foreach (XElement field in _config.Element("Postazo").Element("Fields").Elements())
            {
                String eloname = "";
                try
                {
                    eloname = field.Attribute("ELOName").Value;
                    foreach (ObjKey k in ok)
                    {
                        if (k.name == eloname)
                        {
                            if (cnt < k.data.Length)
                            {
                                cnt = k.data.Length;
                            }
                        }
                    }
                }
                catch (Exception)
                {
                }
            }
            return cnt;
        }

        /// <summary>
        /// ELO mező értékei (Array)
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="sord"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        private static String[] getFieldA(String fieldName, Sord sord, int size)
        {
            ObjKey[] ok = sord.objKeys;
            foreach (ObjKey i in ok)
            {
                if (i.name == fieldName)
                {
                    if (i.data.Length == size)
                    {
                        return i.data;
                    }
                    if (i.data.Length == 1)
                    {
                        String[] ret = new string[size];
                        for (int j = 0; j < size; j++)
                        {
                            ret[j] = i.data[0];
                        }
                        return ret;
                    }
                    throw new IllegalArraysizeException();
                }
            }
            String[] rets = new string[size];
            for (int j = 0; j < size; j++)
            {
                rets[j] = (fieldName == "ObjId") ? sord.id.ToString() : "";
            }
            return rets;
        }

        /// <summary>
        /// ELO mező értéke (String)
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="editInfo_and_Map"></param>
        /// <returns></returns>
        internal static String getField(String fieldName, EditInfo_and_Map editInfo_and_Map) 
        {
            log.Debug(fieldName);
            if (fieldName == "ObjId")
            {
                return editInfo_and_Map.editInfo.sord.id.ToString();
            }
            if (fieldName.StartsWith(C_MAPPREFIX))
            {
                string res = null;
                return editInfo_and_Map.extmap.TryGetValue(fieldName, out res) ? res : "";
                //var item = editInfo_and_Map.mapData.items.FirstOrDefault(x => x.key.Equals(fieldName.Substring(C_MAPPREFIX_LEN)));
                //if (item != null)
                //{
                //    return item.value;
                //}
            }
            else
            {
                ObjKey res = null;
                bool f = editInfo_and_Map.okeymap.TryGetValue(fieldName, out res);
                if (f && res != null && res.data != null && res.data.Length > 0)
                    return res.data[0];
                //ObjKey[] ok = editInfo_and_Map.editInfo.sord.objKeys;
                //foreach (ObjKey i in ok)
                //{
                //    if (i.name == fieldName)
                //    {
                //        try
                //        {
                //            log.Debug(i.data[0]);
                //            return i.data[0];
                //        }
                //        catch (Exception)
                //        {
                //            return "";
                //        }
                //    }
                //}
            }
            return "";
//            return fieldName;
        }

        /// <summary>
        /// A workflow első aktív node-ja
        /// </summary>
        /// <param name="wFDiagram"></param>
        /// <param name="activeUserId"></param>
        /// <returns>WFNode</returns>
        private WFNode getFirstActiveWfNode(WFDiagram wFDiagram, int[] activeUserId) 
        {
            foreach (WFNode node in wFDiagram.nodes)
            {
                if (node.isNext == 1)
                {
                    if ((node.designDepartment == activeUserId[0] || node.userId == activeUserId[0]))
                    {
                        try
                        {
                            if (node.department2 == activeUserId[1])
                            {
                                return node;
                            }

                        }
                        catch (IndexOutOfRangeException) //ha nem lenne: activeUserId[1]
                        {
                            return node;
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// ELO userId UserNév alapján
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        private int getUserId(String userName) 
        {
            log.Debug(userName);
            UserInfo[] users = _iXConnection.Ix.checkoutUsers(new String[] {userName}, CheckoutUsersC.ALL_USERS_AND_GROUPS, LockC.NO);
            foreach (UserInfo u in users) 
            {
                if (u.name == userName) 
                {
                    log.Debug("found" + u.id);
                    return u.id; 
                }
            }
            return -1;
        }

        /// <summary>
        /// Sorok összehasonlítása a belső táblában DELEGATE, a sorrend megállapításához
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static int compareRows(DataRow a, DataRow b)
        {
            int ret = 0;
            List<PostaConfigField> f = PostaConfig.getPostaConfig().fields.Where(x=>x.Order != 0).ToList();
            f.Sort(PostaConfig.CompareOrder);
            foreach (PostaConfigField pcf in f)
            {
                ret = String.Compare(a.Field<String>(pcf.ELOName),b.Field<String>(pcf.ELOName));
                if (ret != 0)
                {
                    return ret;
                }
            }
            return ret;
        }

        /// <summary>
        /// DELEGATE az ugyanannak a küldeménykezelőnek címzett levelek automatikus közös borítékba gyűjtéséhez
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static int compareRowsAuto(DataRow a, DataRow b)
        {
            int ret = -1;
            try
            {
                foreach (XElement allowed in PostaConfig.getPostaConfig().getPConfig().Element("Postazo").Element("AutoJoin").Elements())
                {
                    if (a.Field<String>(allowed.Attribute("EloFieldName").Value).Equals(allowed.Attribute("value").Value))
                    {
                        ret = 0;
                    }
                }
                //if (!a.Field<String>("SENDCOMP").Equals("Küldeménykezelők"))
                //{
                //    return -1;
                //}
            }
            catch (Exception) {
                //return -1;
                // allowance policy
                // on error
                // in case of empty XML section as well
                ret = 0;
            }
            if (ret == -1) return ret;

            List<PostaConfigField> f = PostaConfig.getPostaConfig().fields.Where(x => x.Order != 0).ToList();
            f.Sort(PostaConfig.CompareOrder);
            foreach (PostaConfigField pcf in f)
            {
                ret = String.Compare(a.Field<String>(pcf.ELOName), b.Field<String>(pcf.ELOName));
                if (ret != 0)
                {
                    return ret;
                }
            }
            return ret;
        }


        /// <summary>
        /// Boríték ID beállítása a belső táblában
        /// </summary>
        /// <param name="row"></param>
        /// <param name="envelopeNo"></param>
        private void SetEnvelope(DataRow row, UInt32 envelopeNo)
        {
            String env = cfg.fields.First<PostaConfigField>(pcf => pcf.Visible == "Group").ELOName;
            row.SetField<String>(env, envelopeNo.ToString());
            try
            {
                LogDb.getLogDb().logEvent(LogDb.LogdbEventType.Merged, row);
            }
            catch (Exception ex)
            {
                log.Warn("SetEnvelope logEvent", ex);
            }
        }

        /// <summary>
        /// Boríték ID kikeresése a belső táblából
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        private UInt32 GetEnvelope(DataRow row)
        {
            try
            {
                String env = cfg.fields.First<PostaConfigField>(pcf => pcf.Visible == "Group").ELOName;
                return UInt32.Parse(row.Field<String>(env));
            }
            catch (Exception)
            {
                return 0;
            }
        }

        /// <summary>
        /// returns all letters in given envelope
        /// </summary>
        /// <param name="envelopeId">ID of requested envelope</param>
        /// <returns></returns>
        public DataRow[] getLettersOfEnvelope(UInt32 envelopeId)
        {
            try
            {
                String env = cfg.fields.First<PostaConfigField>(pcf => pcf.Visible == "Group").ELOName;
                return myTable.Select(env + " = " + envelopeId.ToString());
            }
            catch (Exception ex)
            {
                log.Warn("getLettersOfEnvelope ", ex);
            }
            return null;
        }

        /// <summary>
        /// Új boríték ID generálása
        /// </summary>
        /// <returns></returns>
        private UInt32 newEnvelope()
        {
            return lastEnvelope++;
            //for (UInt32 i = lastEnvelope; i < myTable.Rows.Count + 2; i++)
            //{
            //    DataRow[] row = myTable.Select("Envelope = '" + i.ToString()+"'");
            //    if (row.Length == 0)
            //    {
            //        lastEnvelope = i;
            //        return i;
            //    }
            //}
            //if (lastEnvelope > 1)
            //{
            //    lastEnvelope = 1;
            //    return newEnvelope();
            //}
            //else
            //{
            //    throw new ArgumentException("Can't found empty envelope #");
            //}
        }

        /// <summary>
        /// Automatikusan összekapcsolható levelek összekapcsolása
        /// </summary>
        /// <param name="toJoin"></param>
        /// <param name="force"></param>
        public void joinGroupAuto(IList<DataRow> toJoin, bool force)
        {
            myTable.BeginLoadData();
            DataRow first = null;
            foreach (DataRow dr in toJoin)
            {
                if (first == null)
                {
                    first = dr;
                }
                else
                {
                    try
                    {
                        if (compareRowsAuto(first, dr) == 0)
                        {
                            SetEnvelope(dr, GetEnvelope(first));
                        }
                    }
                    catch (Exception)
                    {
                        log.Warn("Can't join rows");
                    }
                }
            }
            lastEnvelope = 1;
            myTable.EndLoadData();
        }

        /// <summary>
        /// Levelek összekapcsolása egy borítékba
        /// </summary>
        /// <param name="toJoin"></param>
        /// <param name="force"></param>
        public void joinGroup(IList<DataRow> toJoin, bool force)
        {
            myTable.BeginLoadData();
            DataRow first = null;
            foreach (DataRow dr in toJoin)
            {
                if (first == null)
                {
                    first = dr;
                }
                else
                {
                    try
                    {
                        if (compareRows(first, dr) == 0)
                        {
                            SetEnvelope(dr, GetEnvelope(first));
                        }
                    }
                    catch (Exception) 
                    {
                        log.Warn("Can't join rows");
                    }
                }
            }
            lastEnvelope = 1;
            myTable.EndLoadData();
        }

        /// <summary>
        /// Borítékban lévő levelek szétszedése
        /// </summary>
        /// <param name="toSplit"></param>
        public void splitGroup(IList<DataRow> toSplit)
        {
            myTable.BeginLoadData();
            foreach (DataRow dr in toSplit)
            {
                SetEnvelope(dr, newEnvelope());
            }
            myTable.EndLoadData();
        }

        /// <summary>
        /// Belső tábla sorának törlése (törlés gomb pl)
        /// </summary>
        /// <param name="toDelete"></param>
        public void DeleteRow(DataRow toDelete)
        {
            myTable.BeginLoadData();
            myTable.Rows.Remove(toDelete);
            myTable.EndLoadData();
        }

        /// <summary>
        /// Belső tábla több sorának törlése (törlés gomb pl)
        /// </summary>
        /// <param name="toDelete"></param>
        public void DeleteRows(IList<DataRow> toDelete)
        {
            myTable.BeginLoadData();
            foreach (DataRow dr in toDelete)
            {
                myTable.Rows.Remove(dr);
            }
            myTable.EndLoadData();
        }

        /// <summary>
        /// Minden feltétel adott a postázáshoz, azaz a sor kizöldíthető?
        /// </summary>
        /// <param name="idRowName"></param>
        /// <param name="rowId"></param>
        /// <param name="fieldname"></param>
        /// <param name="valuesExcluded"></param>
        /// <returns></returns>
        public bool isGreenable(String idRowName, String rowId, String fieldname, List<String> valuesExcluded)
        {
            //MessageBox.Show(idRowName + " = " + rowId + " excl: " + fieldname + " in " + valuesExcluded[0]);
            try
            {
                DataRow[] rows;
                try
                {
                    rows = myTable.Select(idRowName + " = " + rowId);
                }
                catch (Exception)
                {
                    rows = myTable.Select(idRowName + " = '" + rowId + "'");
                }
                //MessageBox.Show(rows[0].Field<String>(fieldname));
                if (rows.Length == 1)
                {
                    for (int i = 0; i < valuesExcluded.Count; i++)
                    {
                        if (rows[0].Field<String>(fieldname).Contains(valuesExcluded[i]))
                        {
                            return false;
                        }
                    }
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            } 
        }

        /// <summary>
        /// Belső adattábla sor zöldítése, postázásra jelölése
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="toGreenId"></param>
        /// <returns></returns>
        public bool greene(String fieldName, String toGreenId) {
            //MessageBox.Show(fieldName + " " + toGreenId);
            try
            {
                DataRow[] toGreenRows;
                try
                {
                    toGreenRows = myTable.Select(fieldName + " = " + toGreenId);
                }
                catch (Exception)
                {
                    toGreenRows = myTable.Select(fieldName + " = '" + toGreenId + "'");
                }
                if (toGreenRows.Length == 1) {
                    try
                    {
                        LogDb.getLogDb().logEvent(LogDb.LogdbEventType.Greened, toGreenRows[0]);
                    }
                    catch (Exception ex)
                    {
                        log.Warn("Error DB logging", ex);
                    }
                    if (myTable.Columns.Contains(GREENED))
                    {
                        toGreenRows[0].SetField<String>(GREENED, "true");
                        if (myTable.Columns.Contains(GREEN_ORDER))
                        {
                            toGreenRows[0].SetField<string>(GREEN_ORDER, string.Format("{0:0000000000}", GrOrderValue++));
                        }
                        return true;
                    }
                }
                else
                {
                    MessageBox.Show("Nem azonosítható a vonalkód");
                    return false;
                }
            }
            catch (Exception ex)
            {
                log.Error("elo.green", ex);
            }
            return false;
        }

        /// <summary>
        /// Belső adattábla adatainak (sorok) csoportos beállítása
        /// </summary>
        /// <param name="findFieldName"></param>
        /// <param name="findId"></param>
        /// <param name="setFieldName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool setFieldRowId(String findFieldName, String findId, String setFieldName, String value)
        {
            //MessageBox.Show("fieldName: " + findFieldName + " findId: " + findId + " setFieldName: " + setFieldName + " value: " + value);
            DataRow[] toRows;
            try
            {
                toRows = myTable.Select(findFieldName + " = " + findId);
            }
            catch (Exception)
            {
                try
                {
                    toRows = myTable.Select(findFieldName + " = '" + findId + "'");
                }
                catch (Exception)
                {
                    throw new Exception("RAGSZÁM nem található");
                }
            } 
            if (toRows.Length == 1)
            {
                try
                {
                    toRows[0].SetField<String>(setFieldName, value);
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Belső adattábla adatainak (sorok) adatai közül kivesz egyet
        /// </summary>
        /// <param name="findFieldName"></param>
        /// <param name="findId"></param>
        /// <param name="getFieldName"></param>
        /// <returns>string</returns>
        public String getFieldRowId(String findFieldName, String findId, String getFieldName)
        {
            DataRow[] toRows;
            try
            {
                toRows = myTable.Select(findFieldName + " = " + findId);
            }
            catch (Exception)
            {
                try
                {
                    toRows = myTable.Select(findFieldName + " = '" + findId + "'");
                }
                catch (Exception)
                {
                    throw new Exception("Keresett sor nem található:" + findFieldName + ": " + findId);
                }
            }
            if (toRows.Length == 1)
            {
                try
                {
                    return toRows[0].Field<String>(getFieldName);
                }
                catch (Exception e)
                {
                    log.Warn(e);
                    return "";
                }
            }
            else
            {
                log.Warn("Nem egyedi azonosító:" + findFieldName + ": " + findId);
                return "";
            }
        }

        /// <summary>
        /// DELEGATE: Interfész belső adatok kezelése
        /// Pillanatnyilag csak a GREENED mező
        /// v 3.0: +GREEN_ORDER
        /// </summary>
        /// <param name="dc"></param>
        /// <returns></returns>
        private String calculateInternal(DataColumn dc)
        {
            if ((dc.ExtendedProperties["Visible"] as String) == "Group") 
                return newEnvelope().ToString();
            if (string.IsNullOrEmpty(dc.ColumnName))
            {
                return "";
            }
            if (dc.ColumnName.Equals(GREENED))
            {
                return "false";
            }
            if (dc.ColumnName.Equals(GREEN_ORDER))
            {
                return "false";
            }
            return "";
        }

        /// <summary>
        /// Tábla ellenőrzése, hogy minden eleme zöld = kiküldhető e
        /// </summary>
        /// <returns></returns>
        public bool chkGreens()
        {
            if (!cfg.hasControlfield)
            {
                return true;
            }
 
            foreach (DataRow sor in myTable.Rows)
            {
                if ((sor[GREENED]as String) != "true")
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// for unit testing
        /// </summary>
        /// <param name="shName"></param>
        /// <param name="arcpath"></param>
        /// <param name="mask"></param>
        /// <param name="okeys">dictonary</param>
        /// <returns></returns>
        public int createTestSords(string shName, string arcpath, string mask, Dictionary<String,String> okeys)
        {
            int ret = -1;
            try
            {
                string parentid = createTestPath(arcpath);
                EditInfo ei = _iXConnection.Ix.createSord(parentid, getMaskId(mask), new EditInfoZ(EditInfoC.mbMask, SordC.mbAllIndex));
                ei.mask = _maskCache[mask]; // getMaskId(mask) already loaded it
                ei.sord.type = SordC.LBT_DOCUMENT;
                ei.sord.desc = shName;
                ei.sord.hiddenText = shName;
                ei.sord.details.documentContainer = false;
                ei.sord.maskName = mask;
                ei.sord.mask = Int32.Parse(getMaskId(mask));
                MapData mapData = new MapData();
                mapData.items = new KeyValue[] { };
                ei.sord.name = shName;
                EditInfo_and_Map editInfo_and_Map = new EditInfo_and_Map(ei, mapData);
                foreach (String okname in okeys.Keys)
                {
                    if (okname != null)
                    {
                        if (okeys[okname] != null)
                        {
                            try
                            {
                                setField(okname, editInfo_and_Map, okeys[okname]);
                            }
                            catch (Exception)
                            {
                                //throw;
                            }
                        }
                    }
                }
                ret = _iXConnection.Ix.checkinSord(ei.sord, new SordZ(SordC.mbMask|SordC.mbObjKeys|SordC.mbName|SordC.mbType|SordC.mbAllMembers), LockC.NO);
                if (AllowMapData && ret > 0) // valid objId
                {
                    _iXConnection.Ix.checkinMap(MapDomainC.DOMAIN_SORD, Convert.ToString(ret), ret, editInfo_and_Map.mapData.items, LockC.NO);
                }
            }
            catch (Exception e)
            {
                log.Error("Create Sord failed", e);
                ret = -1;
            }
            return ret;

        }

        public string createTestPath(string arcpath)
        {
            string parentid = null;
            try
            {
                parentid = _iXConnection.Ix.checkoutSord(arcpath, EditInfoC.mbOnlyId, LockC.NO).sord.id.ToString();
            }
            catch
            {
                string parentPath = arcpath.Substring(0, arcpath.LastIndexOf('/'));
                string parentPathId = null;
                if ("ARCPATH:".Equals(parentPath))
                {
                    parentPathId = "1";
                }
                else
                {
                    parentPathId = createTestPath(parentPath);
                }
                EditInfo parentEditInfo = _iXConnection.Ix.createSord(parentPathId,"1",EditInfoC.mbAll);
                parentEditInfo.sord.name = arcpath.Substring(arcpath.LastIndexOf('/') + 1 );
                parentid = _iXConnection.Ix.checkinSord(parentEditInfo.sord, SordC.mbAll, LockC.NO).ToString();
            }
            return parentid;
        }

        /// <summary>
        /// INTERNAL for testing
        /// </summary>
        /// <returns></returns>
        public int CheckCreateOutMask(string outMaskName)
        {
            Dictionary<String, DocMaskLineTemplate> templatesDict = new Dictionary<string, DocMaskLineTemplate>();
            ReadTemplateLinesToDict(templatesDict);

            foreach (PostaConfigField postaConfigField in cfg.eloFields.Values)
            {
                if (!postaConfigField.ELOName.StartsWith("MAP$"))
                    CreateNewLineTemplate(templatesDict, postaConfigField.ELOName);
            }

            string[] unitTestFieldNames = { "DOCSTATUS", "IRATTIPUS", "CONFIDENT", "IKTDATE", "IKTSZERV", "INTHATIDO", "UGYINTEZO", "UGYINTSZERV",
                "TARGY", "TARGYSZAVAK", "RECEDEP", "SAJATPLD", "STOREDEP", "DOCTYPE", "FWDTYPE", "FELADO_CEG", "KEEPTIME", "KEEPTYPE", "PRINTHELY",
                "UZLETAG", "SENDCOMP", "PARTNERAZON", "BARCODE", "ID_DOC_TRACKNO", "POST_DATE_STR"};

            foreach (string n in unitTestFieldNames)
            {
                CreateNewLineTemplate(templatesDict, n);
            }
            CreateNewLineTemplate(templatesDict, "POST_DATE", DocMaskLineC.TYPE_DATE);
            CreateNewLineTemplate(templatesDict, "POST_DATE_ISO", DocMaskLineC.TYPE_ISO_DATE);

            DocMask outMask = null;
            List<string> fields = new List<string>();
            try
            {
                outMask = _iXConnection.Ix.checkoutDocMask(outMaskName, DocMaskC.mbAll, LockC.NO);
                if (outMask.lines.Length > 0)
                    fields = outMask.lines.Select(x => x.key).ToList();
            }
            catch (Exception)
            {
                outMask = _iXConnection.Ix.createDocMask(null);
                outMask.name = outMaskName;
                outMask.details.documentMask = true;
                outMask.details.searchMask = true;
                outMask.details.archivingMode = ArchivingModeC.VERSION;
                outMask.lines = new DocMaskLine[0];
            }
            templatesDict.Clear();
            ReadTemplateLinesToDict(templatesDict);
            var keys = cfg.eloFields.Select(x => x.Key).Union(unitTestFieldNames);
            List<DocMaskLine> masklines = new List<DocMaskLine>(outMask.lines);
            foreach(string templateKey in keys)
            {
                if (! fields.Contains(templateKey))
                {
                    masklines.Add(new DocMaskLine()
                    {
                        key = templateKey,
                        name = templateKey
                    });
                }
            }
            outMask.lines = masklines.ToArray();
            _iXConnection.Ix.checkinDocMask(outMask, DocMaskC.mbAll, LockC.NO);
            return templatesDict.Count;
        }

        private void ReadTemplateLinesToDict(Dictionary<string, DocMaskLineTemplate> templatesDict)
        {
            DocMaskLineTemplate[] templateLines = _iXConnection.Ix.checkoutDocMaskLineTemplates(null, DocMaskLineTemplateC.mbAll, LockC.NO);
            foreach (DocMaskLineTemplate t in templateLines)
            {
                templatesDict[t.key] = t;
            }
        }

        private void CreateNewLineTemplate(Dictionary<string, DocMaskLineTemplate> templatesDict, String fName, int type = DocMaskLineC.TYPE_TEXT)
        {
            if (!templatesDict.ContainsKey(fName) && !fName.StartsWith("MAP$"))
            {
                DocMaskLineTemplate dmlt = new DocMaskLineTemplate
                {
                    key = fName,
                    name = fName,
                    type = type
                };
                CheckInDocMaskLineTemplateOptions cio = new CheckInDocMaskLineTemplateOptions
                {
                    onlyModifiedTemplateMembers = true
                };
                _iXConnection.Ix.checkinDocMaskLineTemplate(dmlt, DocMaskLineTemplateC.mbAll, cio, LockC.NO);
                templatesDict[dmlt.key] = dmlt;
            }
        }


        /// <summary>
        /// INTERNAL
        /// For unit testing only
        /// !!! Keep synced with the test docker config !!!
        /// </summary>
        /// <param name="shName"></param>
        /// <param name="status"></param>
        /// <param name="street"></param>
        /// <param name="irattipus"></param>
        /// <param name="bizalmas"></param>
        /// <param name="iktidopont"></param>
        /// <param name="iktszerv"></param>
        /// <param name="inthatido"></param>
        /// <param name="uname"></param>
        /// <param name="ugyintszerv"></param>
        /// <param name="targy"></param>
        /// <param name="tszavak"></param>
        /// <param name="kuldszerv"></param>
        /// <param name="sajatpld"></param>
        /// <param name="partnnev"></param>
        /// <param name="partnid"></param>
        /// <param name="partirsz"></param>
        /// <param name="partcity"></param>
        /// <param name="storedep"></param>
        /// <param name="kuldmod"></param>
        /// <param name="atadmod"></param>
        /// <param name="ceg"></param>
        /// <param name="postai_level_tipus"></param>
        /// <param name="postahely"></param>
        /// <param name="post_szolg"></param>
        /// <param name="orzesido"></param>
        /// <param name="orzesmod"></param>
        /// <param name="nyomtathely"></param>
        /// <param name="uzletag"></param>
        /// <param name="arcpath"></param>
        /// <param name="mask">ELO document mask</param>
        /// <param name="barcode">document barcode</param>
        /// <param name="utanvet">payment due on delivery</param>
        /// <param name="ertekny">value of package</param>
        /// <param name="kozteruletjelleg">street, road, park, square, blvd, etc</param>
        /// <param name="hazszam">street addres number part</param>
        /// <param name="epulet">building nr</param>
        /// <param name="lepcsohaz">Entrance</param>
        /// <param name="emelet">floor nr</param>
        /// <param name="ajto">door nr</param>
        /// <param name="postafiok">po box</param>
        /// <param name="cim_id">post office database address id</param>
        /// <param name="email">email</param>
        /// <param name="tel">phone nr</param>
        /// <param name="trackno">phone nr</param>
        /// <returns></returns>
        public int createTestSords(string shName, string status, string street, string irattipus, string bizalmas, string iktidopont, string iktszerv,
            string inthatido, string uname, string ugyintszerv, string targy, string tszavak, string kuldszerv, string sajatpld, string partnnev,
            string partnid, string partirsz, string partcity, string storedep, string kuldmod, string atadmod, string ceg, string postai_level_tipus,
            string postahely, string post_szolg, string orzesido, string orzesmod, string nyomtathely, string uzletag, string arcpath, string mask,
            string barcode, string utanvet, string ertekny, string kozteruletjelleg, string hazszam, string epulet, string lepcsohaz, string emelet,
            string ajto, string postafiok, string cim_id, string email, string tel, string trackno)
        {
            Dictionary<String,String> okeys = new Dictionary<String,String>();
            okeys.Add("DOCSTATUS", status);
            okeys.Add("IRATTIPUS", irattipus);
            okeys.Add("CONFIDENT", bizalmas);
            okeys.Add("IKTDATE", iktidopont);
            okeys.Add("IKTSZERV", iktszerv);
            okeys.Add("INTHATIDO", inthatido);
            okeys.Add("UGYINTEZO", uname);
            okeys.Add("UGYINTSZERV", ugyintszerv);
            okeys.Add("TARGY", targy);
            okeys.Add("TARGYSZAVAK", tszavak);
            okeys.Add("RECEDEP", kuldszerv);
            okeys.Add("SAJATPLD", sajatpld);
            okeys.Add("STOREDEP", storedep);
            okeys.Add("DOCTYPE", kuldmod);
            okeys.Add("FWDTYPE", atadmod);
            if (cfg.efjFields.ContainsKey("ugyfel_adatok"))
                okeys.Add(cfg.efjFields["ugyfel_adatok"].ELOName, ceg);
            okeys.Add("KEEPTIME", orzesido);
            okeys.Add("KEEPTYPE", orzesmod);
            okeys.Add("PRINTHELY", nyomtathely);
            okeys.Add("UZLETAG", uzletag);
            if (cfg.efjFields.ContainsKey("cimzett_nev"))
                okeys.Add(cfg.efjFields["cimzett_nev"].ELOName, partnnev);
            //if (cfg.efjFields.ContainsKey("cimzett_cim_id"))
            //    okeys.Add(cfg.efjFields["cimzett_cim_id"].ELOName, partnid);
            if (cfg.efjFields.ContainsKey("cimzett_kozelebbi_cim"))
                okeys.Add(cfg.efjFields["cimzett_kozelebbi_cim"].ELOName, street);
            if (cfg.efjFields.ContainsKey("cimzett_irsz"))
                okeys.Add(cfg.efjFields["cimzett_irsz"].ELOName, partirsz);
            if (cfg.efjFields.ContainsKey("cimzett_hely"))
                okeys.Add(cfg.efjFields["cimzett_hely"].ELOName, partcity);
            okeys.Add("MAP$POST_TIPUS", postai_level_tipus);
            if (cfg.efjFields.ContainsKey("viszonylat"))
                okeys.Add(cfg.efjFields["viszonylat"].ELOName, postahely);
            if (cfg.efjFields.ContainsKey("kulonszolgok"))
                okeys.Add(cfg.efjFields["kulonszolgok"].ELOName, post_szolg);
            okeys.Add("BARCODE", barcode);
            if (cfg.efjFields.ContainsKey("uv_osszeg"))
                okeys.Add(cfg.efjFields["uv_osszeg"].ELOName, utanvet);
            if (cfg.efjFields.ContainsKey("eny_osszeg"))
                okeys.Add(cfg.efjFields["eny_osszeg"].ELOName, ertekny);
            if (cfg.efjFields.ContainsKey("cimzett_kozterulet_jelleg"))
                okeys.Add(cfg.efjFields["cimzett_kozterulet_jelleg"].ELOName, kozteruletjelleg);
            if (cfg.efjFields.ContainsKey("cimzett_hazszam"))
                okeys.Add(cfg.efjFields["cimzett_hazszam"].ELOName, hazszam);
            if (cfg.efjFields.ContainsKey("cimzett_epulet"))
                okeys.Add(cfg.efjFields["cimzett_epulet"].ELOName, epulet);
            if (cfg.efjFields.ContainsKey("cimzett_lepcsohaz"))
                okeys.Add(cfg.efjFields["cimzett_lepcsohaz"].ELOName, lepcsohaz);
            if (cfg.efjFields.ContainsKey("cimzett_emelet"))
                okeys.Add(cfg.efjFields["cimzett_emelet"].ELOName, emelet);
            if (cfg.efjFields.ContainsKey("cimzett_ajto"))
                okeys.Add(cfg.efjFields["cimzett_ajto"].ELOName, ajto);
            if (cfg.efjFields.ContainsKey("cimzett_cim_id"))
                okeys.Add(cfg.efjFields["cimzett_cim_id"].ELOName, cim_id);
            if (cfg.efjFields.ContainsKey("cimzett_email"))
                okeys.Add(cfg.efjFields["cimzett_email"].ELOName, email);
            if (cfg.efjFields.ContainsKey("cimzett_telefon"))
                okeys.Add(cfg.efjFields["cimzett_telefon"].ELOName, tel);
            okeys.Add(cfg.efjFields["azonosito"].ELOName, trackno);
            return createTestSords(shName, arcpath, mask, okeys);
        }

        /// <summary>
        /// for unit testing only
        /// </summary>
        /// <param name="objid"></param>
        /// <param name="fieldname"></param>
        /// <returns></returns>
        public string test_getSordField(String objid, String fieldname)
        {
            try
            {
                EditInfo s = _iXConnection.Ix.checkoutSord(objid, EditInfoC.mbAll, LockC.NO);
                MapData m = null;
                if (AllowMapData && fieldname.StartsWith(C_MAPPREFIX))
                {
                    m = _iXConnection.Ix.checkoutMap(MapDomainC.DOMAIN_SORD, objid, null, LockC.NO);
                }
                EditInfo_and_Map em = new EditInfo_and_Map(s, m);
                return getField(fieldname, em);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// for unit testing only
        /// </summary>
        /// <param name="objid"></param>
        /// <param name="fieldname"></param>
        /// <param name="value"></param>
        public void test_setSordField(String objid, String fieldname, String value)
        {
            EditInfo_and_Map editInfo_and_Map = new EditInfo_and_Map(null,null);
            try
            {
                if (AllowMapData && fieldname.StartsWith(C_MAPPREFIX))
                {
                    MapData m = _iXConnection.Ix.checkoutMap(
                        MapDomainC.DOMAIN_SORD, 
                        objid, 
                        null, 
                        LockC.NO);
                    editInfo_and_Map.mapData = m;
                    KeyValue item = m.items.Where(x => x.key.Equals(fieldname.Substring(C_MAPPREFIX_LEN))).FirstOrDefault();
                    if (item != null)
                    {
                        item.value = value;
                    }
                    else
                    {
                        item = new KeyValue();
                        item.key = fieldname;
                        item.value=value;
                        var newList = m.items.ToList();
                        newList.Add(item);
                        m.items = newList.ToArray();
                    }
                    _iXConnection.Ix.checkinMap(MapDomainC.DOMAIN_SORD, objid, Convert.ToInt32(objid), m.items, LockC.NO);
                }
                else
                {
                    editInfo_and_Map.editInfo = _iXConnection.Ix.checkoutSord(objid, EditInfoC.mbSord, LockC.NO);
                    setField(fieldname, editInfo_and_Map, value);
                    _iXConnection.Ix.checkinSord(editInfo_and_Map.editInfo.sord, SordC.mbAllIndex, LockC.NO);
                }
            }
            catch(Exception ex)
            {
                log.Error("Unit test error:", ex);
            }
        }

        /// <summary>
        /// Converts d to yyyyMMdd formatted string
        /// </summary>
        /// <param name="d">DateTime</param>
        /// <returns></returns>
        public String DateTime2IsoString(DateTime d)
        {
            return d.ToString("yyyyMMdd");
            //String res = "";
            //res += d.Year.ToString();
            //res += lz(d.Month, 2);
            //res += lz(d.Day, 2);
            //return res;
        }

        internal String lz(int i, int len)
        {
            return i.ToString().PadLeft(len, '0');
        }

        internal WFDiagram[] findWorkflowInfo(int sordId, String templateName)
        {
            WFDiagram[] res = null;
            FindResult fr = null;
            try
            {
                FindWorkflowInfo fwi = new FindWorkflowInfo();
                fwi.objId = sordId.ToString();
                fwi.templateId = templateName;
                fr = _iXConnection.Ix.findFirstWorkflows(fwi, 50, WFDiagramC.mbAll);
                res = fr.workflows;
            }
            finally
            {
                if (fr != null)
                {
                    _iXConnection.Ix.findClose(fr.searchId);
                }
            }
            return res;
        }

        /// <summary>
        /// forward the [templateName] type workflow of [sordId] SOrd from 
        /// </summary>
        /// <param name="sordId"></param>
        /// <param name="templateName"></param>
        /// <param name="nodeFrom"></param>
        /// <param name="nodeTo"></param>
        public void wfNext(int sordId, string templateName, string nodeFrom, string nodeTo)
        {
            bool res = false;
            WFDiagram[] wfs = findWorkflowInfo(sordId, templateName);
            if (wfs != null)
            {
                foreach (WFDiagram wfd in wfs)
                {
                    //res |= moveNextIfPostWf(wfd.id.ToString(), nodeFrom, nodeTo, true);
                    res |= unittest_wfNext(wfd, nodeFrom, nodeTo);
                }
            }
            // should have been returned when the wf forwarded
            if (!res) 
                throw new Exception("No such workflow " + templateName + "." + nodeFrom);
        }

        internal bool unittest_wfNext(WFDiagram wfd, string nodeFrom, string nodeTo)
        {
            List<WFNode> nodes = getActiveNodes(wfd);
            foreach(WFNode n in nodes) 
            {
                if (n.name.Equals(nodeFrom)) 
                {
                    WFEditNode en = _iXConnection.Ix.beginEditWorkFlowNode(wfd.id, n.id, LockC.NO);
                    foreach(WFNode sn in en.succNodes)
                    {
                        if(sn.name.Equals(nodeTo))
                        {
                            try 
	                        {
                                _iXConnection.Ix.endEditWorkFlowNode( wfd.id, en.nodeId, false, false, "", "", new int[] {sn.id} );
                                return true;
	                        }
	                        catch (Exception ex)
	                        {
		                        throw new Exception("Error forwarding the workflow", ex);
	                        }
                        }
                    }
                    if (nodeTo == null)
                    {
                        try
                        {
                            _iXConnection.Ix.endEditWorkFlowNode( wfd.id, en.nodeId, false, false, "", "", en.succNodes.Select(x=>x.id).ToArray<int>());
                            return true;
                        }
                        catch (Exception ex)
                        {
                            throw new Exception("Error forwarding the workflow", ex);
                        }
                    }
                    // unlock??
                    _iXConnection.Ix.endEditWorkFlowNode( wfd.id, en.nodeId, false, false, "", "", null);
                }
            }
            return false;
        }
    }
}
