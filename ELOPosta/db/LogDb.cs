using EloixClient.IndexServer;
using ELOPosta.config;
using ELOPosta.elo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace ELOPosta.db
{
    class LogDb : IDisposable
    {
        protected XDocument _config;
        protected SqlConnection conn;
        // Create a logger for use in this class
        protected static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private static LogDb _logdb;
        public enum LogdbEventType { Error, Greened, Merged, Pushed, SentSord, SentEnvelope }
        private string _ws; //workstation & username
        private string _pu; //elopostauser
        private Dictionary<LogdbEventType, string> insertStringDictionary;

        public static LogDb getLogDb()
        {
            if(_logdb == null)
                _logdb = new LogDb();
            return _logdb;
        }

        private LogDb()
        {
            _ws = getWsFailover();
            log.Info("Initializing Log DB");
            _config = PostaConfig.getPostaConfig().getPConfig();
            _pu = _config.Element("Postazo").Element("serviceUser").Attribute("text").Value;
            SqlConnectionStringBuilder connStr = new SqlConnectionStringBuilder();
            System.Xml.Linq.XElement logdbconfig = _config.Element("Postazo").Element("logdb");

            if (logdbconfig != null && logdbconfig.HasAttributes)
            {
                foreach (System.Xml.Linq.XAttribute xa in logdbconfig.Attributes())
                {
                    switch (xa.Name.LocalName.ToLower())
                    {
                        case "url":
                            log.Debug("db url: " + xa.Value);
                            connStr.ConnectionString = xa.Value;
                            break;
                        case "server":
                            log.Debug("db server: " + xa.Value);
                            connStr.DataSource = xa.Value;
                            break;
                        case "database":
                            log.Debug("db name: " + xa.Value);
                            connStr.InitialCatalog = xa.Value;
                            break;
                        case "user":
                            log.Debug("db user: " + xa.Value);
                            connStr.UserID = xa.Value;
                            break;
                        case "pwd":
                            log.Debug("db password (encrypted): " + xa.Value);
                            connStr.Password = PwdHandler.decrypt(xa.Value);
                            break;
                        default:
                            log.Warn("db config item ignored: " + xa.Name);
                            break;
                    } // switch
                } // foreach
            } // hasAttributes
            else
            { // !hasAttributes || null
                log.Info("No LogDb Connection config");
                conn = null;
                return;
            }
            //log.Debug("Connection string: " + connStr.ToString());
            conn = new SqlConnection(connStr.ToString());
            try
            {
                conn.Open();
            }
            catch (Exception ex)
            {
                log.Error(ex.StackTrace);
                System.Windows.MessageBox.Show("Napló adatbázis elérhetetlen" + logdbconfig.ToString(System.Xml.Linq.SaveOptions.DisableFormatting));
                throw new Exception("Napló adatbázis elérhetetlen");
            } 
            if (conn.State != System.Data.ConnectionState.Open) 
            {
                log.Error("LogDb Connection state: " + conn.State);
                throw new Exception("Log adatbázis elérhetetlen");
            }
            log.Info("Log DB initialized");
            log.Info("Log DB event types");
            insertStringDictionary = new Dictionary<LogdbEventType, string>();
            try
            {
                foreach (XElement le in logdbconfig.Element("events").Elements("event"))
                {
                    insertStringDictionary.Add((LogdbEventType)System.Enum.Parse(typeof(LogdbEventType), le.Attribute("name").Value), le.Attribute("insertcmd").Value);
                }
            }
            catch (Exception ex)
            {
                log.Warn("Error reading eventlogdb configuruation", ex);
            }
        }

        public void logEvent(LogdbEventType t, EditInfo_and_Map editInfo_and_Map)
        {
            if (conn == null) return;
            string insertCmd = insertStringDictionary[t];
            insertCmd = logEvent_part1(insertCmd, editInfo_and_Map);
            string[] xx = insertCmd.Split(new string[] { "%" }, StringSplitOptions.RemoveEmptyEntries);
            if (xx != null)
            {
                //take uneven ones
                for (int i = 1; i < xx.Length; i += 2)
                {
                    if (xx[i] != null && xx[i].Length>0)
                    {
                        string value = ELOHelper.getField(xx[i], editInfo_and_Map);
                        if (value != null)
                        {
                            insertCmd = insertCmd.Replace("%" + xx[i] + "%", value.ToString());
                        }
                        else
                        {
                            insertCmd = insertCmd.Replace("%" + xx[i] + "%", ""); // default error value
                        }
                    }
                }
            }
            SqlCommand insert = new SqlCommand(insertCmd, conn);
            int res = insert.ExecuteNonQuery();
            log.Debug("Insert command result: " + res);
        }

        public void logEvent(LogdbEventType t, DataRow sor)
        {
            if (conn == null) return;
            string insertCmd = insertStringDictionary[t];
            insertCmd = logEvent_part1(insertCmd,sor);
            string[] xx = insertCmd.Split(new string[] { "%" }, StringSplitOptions.RemoveEmptyEntries);
            if (xx != null)
            {
                //take uneven ones
                for (int i = 1; i < xx.Length; i += 2)
                {
                    if (xx[i] != null && xx[i].Length > 0)
                    {
                        string value = null;
                        value = ELOHelper.getFieldFromDatarow(xx[i], sor);
                        if (value != null)
                        {
                            insertCmd = insertCmd.Replace("%" + xx[i] + "%", value.ToString());
                        }
                        else
                        {
                            insertCmd = insertCmd.Replace("%" + xx[i] + "%", ""); // default error value
                        }
                    }
                }
            }
            SqlCommand insert = new SqlCommand(insertCmd, conn);
            int res = insert.ExecuteNonQuery();
            log.Debug("Insert command result: " + res);

        }

        private string logEvent_part1(string insertCmd, EditInfo_and_Map editInfo_and_Map)
        {
            insertCmd = insertCmd.Replace("%%WORKSTATION%%", _ws);
            insertCmd = insertCmd.Replace("%%SERVICEUSER%%", _pu);
            string[] xx = insertCmd.Split(new string[] { "%%" }, StringSplitOptions.RemoveEmptyEntries);
            if (xx != null)
            {
                //take uneven ones
                for (int i = 1; i < xx.Length; i += 2)
                {
                    if (xx[i].Contains(':'))
                    {

                        string[] yy = xx[i].Split(':');
                        string filter = ELOHelper.getField(yy[1], editInfo_and_Map);
                        object value = tryGetValue(yy[0], "value='"+filter+"'", "id");
                        if (value != null)
                        {
                            insertCmd = insertCmd.Replace("%%" + xx[i] + "%%", value.ToString());
                        }
                        else
                        {
                            insertCmd = insertCmd.Replace("%%" + xx[i] + "%%", "1"); // default error value
                        }
                    }
                }
            }
            return insertCmd;
        }

        private string logEvent_part1(string insertCmd, DataRow r)
        {
            insertCmd = insertCmd.Replace("%%WORKSTATION%%", _ws);
            insertCmd = insertCmd.Replace("%%SERVICEUSER%%", _pu);
            string[] xx = insertCmd.Split(new string[] { "%%" }, StringSplitOptions.RemoveEmptyEntries);
            if (xx != null)
            {
                //take uneven ones
                for (int i = 1; i < xx.Length; i += 2)
                {
                    if (xx[i].Contains(':'))
                    {
                        string[] yy = xx[i].Split(':');
                        string filter = r[yy[1]].ToString();
                        object value = tryGetValue(yy[0], "value='" + filter + "'", "id");
                        if (value != null)
                        {
                            insertCmd = insertCmd.Replace("%%" + xx[i] + "%%", value.ToString());
                        }
                        else
                        {
                            insertCmd = insertCmd.Replace("%%" + xx[i] + "%%", "1"); // default error value
                        }
                    }
                }
            }
            return insertCmd;
        }   

        private string getWsFailover()
        {
            try
            {
                return new System.Security.Principal.WindowsPrincipal(System.Security.Principal.WindowsIdentity.GetCurrent()).Identity.Name;
            }
            catch (Exception)
            {
                try
                {
                    return System.Environment.GetEnvironmentVariable("COMPUTERNAME");
                }
                catch (Exception)
                {
                    return System.Environment.MachineName;
                }
            }
        }
        public DataTable GetDataTable(string sQuery)
        {
            if (conn == null) return null;
            //SqlConnection sc = null;
            DataTable oRS = new DataTable();
            try
            {
                SqlDataAdapter oDA = new SqlDataAdapter(sQuery, conn);
                oDA.Fill(oRS);
                //sc.Close();
            }
            catch (Exception e)
            {
                log.Error("SQL Error:", e);
            }
            return oRS;
        }

        public object tryGetValue(String table, String filter, String field)
        {
            string qs = "SELECT " + field + " FROM " + table;
            if (filter != null) qs += " WHERE " + filter;
            DataTable dt = GetDataTable(qs);
            if (dt.Rows.Count == 1)
            {
                try
                {
                    return dt.Rows[0][field];
                }
                catch (Exception)
                {
                    return null;
                }
            }
            return null;
        }

        #region IDisposable Support
        private bool disposedValue = false; // To detect redundant calls

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    conn.Dispose();
                    // TODO: dispose managed state (managed objects).
                }

                // TODO: free unmanaged resources (unmanaged objects) and override a finalizer below.
                // TODO: set large fields to null.

                disposedValue = true;
            }
        }

        // TODO: override a finalizer only if Dispose(bool disposing) above has code to free unmanaged resources.
        // ~LogDb() {
        //   // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
        //   Dispose(false);
        // }

        // This code added to correctly implement the disposable pattern.
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
            Dispose(true);
            // TODO: uncomment the following line if the finalizer is overridden above.
            // GC.SuppressFinalize(this);
        }
        #endregion
    }
}
