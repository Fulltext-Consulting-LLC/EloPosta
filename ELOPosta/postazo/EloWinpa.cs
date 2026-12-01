using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Data;
using ELOPosta.db;

namespace ELOPosta.postazo
{
    /// <summary>
    /// Az interfész WinPa felőli oldala
    /// </summary>
    public abstract class EloWinpa : IPostazo
    {
        protected config.PostaConfig _config;
        protected XDocument _configXml;
        protected IDbConnection winpa;
        // Create a logger for use in this class
        protected static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        protected int winpaUserId = 0;
        protected int id_is_identity = 0;

        /// <summary>
        /// konstruktor
        /// </summary>
        /// <remarks>
        /// konfiguráció beolvasása
        /// WinPA adatbázis logon
        /// </remarks>
        //public abstract EloWinpa();
        //{
        //    throw new NotImplementedException("Absztrakt osztály");
        //}

        protected abstract IDbDataAdapter getNewDataAdapter(String qs, IDbConnection _winpa);
        protected abstract IDbCommand getNewDbCommand(String qs, IDbConnection _winpa);

        /// <summary>
        /// Új egyedi azonosító (ha a winpa backend nem FireBird vagy olyan DB ami nem támogatja az auto numbering típust
        /// vagy csak még üres a tábla :o
        /// </summary>
        /// <returns>Eddigi legnagyobb ID az IMPORT_LEVEL táblából + 1</returns>
        private Int64 NextId()
        {
            log.Debug("NextId Begin");
            try
            {
                DataSet ret0 = new DataSet();
                String qs = "SELECT MAX(ID)+1 as ID FROM IMPORT_LEVEL";
                IDbDataAdapter adat = getNewDataAdapter(qs, winpa);
                adat.Fill(ret0);
                try
                {
                    log.Debug("NextId is " + ret0.Tables[0].Rows[0].Field<Int64>("ID"));
                    return ret0.Tables[0].Rows[0].Field<Int64>("ID");
                }
                catch (InvalidCastException)
                {
                    log.Debug("NextId is " + ret0.Tables[0].Rows[0].Field<int>("ID"));
                    return ret0.Tables[0].Rows[0].Field<int>("ID");

                }
            }
            catch (Exception ex)
            {
                log.Warn("NextId generation", ex);
            } 
            return -1;
        }

        /// <summary>
        /// DataRow -> adatbázis írás
        /// </summary>
        /// <param name="rec"></param>
        /// <remarks>Vannak nem automatikusan átemelendő adatok
        /// RAGSZAM
        /// ALLAPOT
        /// KOLTSEGHELY_KOD és a szótárral támogatottak
        /// Ezeknek a végső formára hozása is itt történik
        /// </remarks>
        /// <returns>WinPa ID</returns>
        public Int64 addRecord(DataRow rec)
        {
            return addRecord(rec, null);
        }
        public Int64 addRecord(DataRow rec, string envelopeText)
        {
            log.Debug("addRecord Begin");
            if (envelopeText != null && envelopeText is string)
            {
                log.Debug("Közös borték vonalkódja:" + envelopeText);
            }
            try
            {
                LogDb.getLogDb().logEvent(LogDb.LogdbEventType.Pushed, rec);
            }
            catch (Exception ex)
            {
                log.Warn("EloWinpa logDb", ex);
            }
            String sqltext0 = "";
            String sqltext1 = "";
            if (envelopeText != null)
            {

            }
            foreach (XElement field in _configXml.Element("Postazo").Element("Fields").Elements())
            {
                String eloname = "";
                String winpaname = "";
                String value = "";
                String aDictionary = "";
                bool noAutoCopy = false;
                Boolean quoted = true;
                try
                {
                    try
                    {
                        eloname = getAttribute(field,"ELOName");
                        winpaname = getAttribute(field, "WinPaGDB");
                        noAutoCopy = "1".Equals(getAttribute(field, "NoAutoCopy"));
                        aDictionary = getAttribute(field, "Dictionary");
                    }
                    catch (Exception)
                    {
                    }
                    if (String.IsNullOrEmpty(eloname) || String.IsNullOrEmpty(winpaname))
                    {
                        continue;
                    }

                    value = rec.Field<String>(eloname);
                    //#1266
                    if (envelopeText != null)
                    {
                        if (field.Attribute("onSendingJoinMultiEnvelope") != null) 
                        {
                            log.Debug("Közös boríték vonalkódja: '" + value + "' helyett '" + envelopeText + "'");
                            value = envelopeText;
                        }
                    }
                    //#1266 /
                    switch (winpaname)
                    {
                        case "OBJ_ID":
                        case "ELO_OBJID":
                        case "SULY":
                        case "ID_USER":
                        case "UV_ERTEK":
                        case "ERTEKNY":
                            quoted = false;
                            break;
                    }
                    try
                    {
                        if (winpaname.Equals("RAGSZAM") && value.Length == 16)
                        {
                            value = value.Substring(6, 9);
                        }
                        else
                        {
                            if (winpaname.Equals("RAGSZAM"))
                            {
                                value = "NULL";
                                quoted = false;
                            }
                        }
                    }
                    catch (Exception) { }
                    if (noAutoCopy)
                    {
                        switch (winpaname)
                        {
                            case "ALLAPOT":
                                value = "1";
                                break;
                            case "KOLTSEGHELY_KOD":
                                value = "";
                                log.Debug("Költséghely kód: eloname="+eloname);
                                String d1 = rec.Field<String>(eloname);
                                log.Debug("Költséghely kód: d1="+d1);
                                log.Debug(aDictionary);
                                foreach (XElement d in _configXml.Element("Postazo").Element(aDictionary).Elements("DictionaryElement")) 
                                {
                                    log.Debug("  - " + getAttribute(d, "ELOName"));
                                    if (d1.StartsWith(getAttribute(d,"ELOName"))) {
                                        log.Debug(" IS " + getAttribute(d, "WinPaGDB"));
                                        value = getAttribute(d,"WinPaGDB");
                                    }
                                }
                                break;
                            default:
                                value = "";
                                String d2 = rec.Field<String>(eloname);
                                log.Debug("eloname="+eloname);
                                log.Debug("winpaname="+winpaname);
                                log.Debug("d2="+d2);
                                foreach (XElement d in _configXml.Element("Postazo").Element(aDictionary).Elements("DictionaryElement")) 
                                {
                                    if (getAttribute(d,"ELOName").Equals(d2)) {
                                        value = getAttribute(d,"WinPaGDB");
                                    }
                                }
                                break;
                        }
                    }
                    if (!String.IsNullOrEmpty(sqltext0))
                    {
                        sqltext0 += ", ";
                        sqltext1 += ", ";
                    }
                    sqltext0 += winpaname;
                    if (String.IsNullOrEmpty(value))
                    {
                        sqltext1 += "NULL";
                    }
                    else
                    {
                        //escape single quotes
                        if (value.IndexOf("'") > 0)
                        {
                            value = value.Replace("'", "''");
                        }
                        if (quoted)
                        {
                            sqltext1 += "'" + value + "'";
                        }
                        else
                        {
                            sqltext1 += value;
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex.Message);
                    log.Error(ex.StackTrace);
                }
            }
            Int64 newId = NextId();
            String qs;
            qs = mkInsert(newId, sqltext0, sqltext1);
            log.Debug("SQL: " + qs);
            try
            {
                IDbCommand insertCmd = getNewDbCommand(qs, winpa);
                if (id_is_identity == 1)
                {
                    newId = (int)insertCmd.ExecuteScalar();
                }
                else
                {
                    insertCmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                log.Error("Postazo database access error: " + ex);
                throw;
            }
            log.Debug("addRecord End");
            return newId;
        }

        public DataTable sent()
        {
            DataSet ret = new DataSet();
            String qs = querySent(winpaUserId.ToString());
            IDbDataAdapter adat = getNewDataAdapter(qs, winpa);
            adat.Fill(ret);
            return ret.Tables[0];
        }

        protected abstract string querySent(string winpaUserId);
        protected abstract string mkInsert(Int64 newId, string sqltext0, string sqltext1);

        /// <summary>
        /// Kiküldve állapot visszaírása WinPa-ba
        /// </summary>
        /// <param name="id">WinPA ID</param>
        /// <returns>true: sikerült</returns>
        public bool sentConfirmed(int id)
        {
            String qs = "";
            try
            {
                qs = "UPDATE IMPORT_LEVEL SET ALLAPOT = '3' WHERE ID=" + id.ToString();
                IDbCommand cmd = getNewDbCommand(qs, winpa);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                log.Warn("Database update failed: " + qs, ex);
                return false;
            }
        }

        /// <summary>
        /// TEST function
        /// 
        /// Simulate the WinPa post-book creation for integration testing purposes
        /// </summary>
        /// <returns></returns>
        public bool test_sent()
        {
            String qs = "";
            try
            {
                qs = "UPDATE IMPORT_LEVEL SET ALLAPOT = '2' WHERE ALLAPOT= '1'";
                IDbCommand cmd = getNewDbCommand(qs, winpa);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                log.Warn("Database update failed: " + qs, ex);
                return false;
            }
        }
        /// <summary>
        /// üres dummy
        /// </summary>
        public void done()
        {
            //winpa.Close();
        }

        /// <summary>
        /// Kikeres egy attributumot xe XElementből
        /// </summary>
        /// <param name="xe"></param>
        /// <param name="elemName"></param>
        /// <returns></returns>
        private String getAttribute(XElement xe, String elemName)
        {
            String ret = "";
            try
            {
                if (xe.Attribute(elemName) != null)
                {
                    ret = xe.Attribute(elemName).Value;
                }

            }
            catch (Exception)
            {
            } 
            return ret;
        }

        public void saveandclose()
        { 
        }

        public abstract string getObjId(DataRow sor);

        /// <summary>
        /// tells the field ID used for the tracking number
        /// </summary>
        string IPostazo.tracknoFieldName {
            get
            {
                return "RAGSZAM";
            }
        }

    }
}
