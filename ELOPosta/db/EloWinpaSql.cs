using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using ELOPosta.postazo;
using ELOPosta.config;
using ELOPosta.elo;

namespace ELOPosta.db
{
    class EloWinpaSql:EloWinpa
    {
        private static string tablename = "IMPORT_LEVEL";
        private static string id_col = "ID";

        public EloWinpaSql()
        {
            log.Info("Initializing WinPA DB");
            _config = PostaConfig.getPostaConfig();
            _configXml = _config.getPConfig();
            SqlConnectionStringBuilder connStr = new SqlConnectionStringBuilder();
            System.Xml.Linq.XElement winpagdbconfig = _configXml.Element("Postazo").Element("WinPaSQL");

            if (winpagdbconfig != null && winpagdbconfig.HasAttributes)
            {
                foreach (System.Xml.Linq.XAttribute xa in winpagdbconfig.Attributes())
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
                        case "winpauserid":
                            log.Debug("winpa user id: " + xa.Value);
                            winpaUserId = int.Parse(xa.Value);
                            break;
                        default:
                            log.Warn("db config item ignored: " + xa.Name);
                            break;
                    } // switch
                } // foreach
            } // hasAttributes
            log.Debug("Connection string: " + connStr.ToString());
            winpa = new SqlConnection(connStr.ToString());
            try
            {
                winpa.Open();
                var chk = getNewDbCommand(String.Format("select columnproperty(object_id('{0}'),'{1}','IsIdentity')", tablename, id_col), winpa);
                id_is_identity = (int)chk.ExecuteScalar();
            }
            catch (Exception ex)
            {
                log.Error(ex.StackTrace);
                System.Windows.MessageBox.Show("WinPA adatbázis elérhetetlen" + winpagdbconfig.ToString(System.Xml.Linq.SaveOptions.DisableFormatting));
                throw new Exception("WinPA adatbázis elérhetetlen");
            } 
            if (winpa.State != System.Data.ConnectionState.Open) 
            {
                log.Error("WinPA Connection state: " + winpa.State);
                throw new Exception("WinPA adatbázis elérhetetlen");
            }
            log.Info("WinPA DB initialized");
        }

        protected override IDbDataAdapter getNewDataAdapter(String qs, IDbConnection _winpa)
        {
            return new SqlDataAdapter(qs, (SqlConnection)_winpa);
        }

        protected override IDbCommand getNewDbCommand(String qs, IDbConnection _winpa)
        {
            return new SqlCommand(qs, (SqlConnection)_winpa);
        }

        public override string getObjId(DataRow sor)
        {
            try
            {
                if (sor.Table.Columns[_config.eloFields["ObjId"].PostazoFieldName].DataType == typeof(System.Single))
                {
                    return sor.Field<Single>(_config.eloFields["ObjId"].PostazoFieldName).ToString("0");
                }
                if (sor.Table.Columns[_config.eloFields["ObjId"].PostazoFieldName].DataType == typeof(System.Int32))
                {
                    return sor.Field<Int32>(_config.eloFields["ObjId"].PostazoFieldName).ToString();
                }
                if (sor.Table.Columns[_config.eloFields["ObjId"].PostazoFieldName].DataType == typeof(System.Int64))
                {
                    return sor.Field<Int64>(_config.eloFields["ObjId"].PostazoFieldName).ToString();
                }
                if (sor.Table.Columns[_config.eloFields["ObjId"].PostazoFieldName].DataType == typeof(System.Double))
                {
                    return Convert.ToInt64(sor.Field<Double>(_config.eloFields["ObjId"].PostazoFieldName)).ToString();
                }
                if (sor.Table.Columns[_config.eloFields["ObjId"].PostazoFieldName].DataType == typeof(System.String))
                {
                    return sor.Field<String>(_config.eloFields["ObjId"].PostazoFieldName);
                }
                log.Warn(String.Format("WinPA ObjID, datatype: {0}",sor.Table.Columns[_config.eloFields["ObjId"].PostazoFieldName].DataType));
            }
            catch (Exception ex)
            {
                try
                {
                    log.Warn(String.Format("WinPA ObjID, datatype: {0}", sor.Table.Columns[_config.eloFields["ObjId"].PostazoFieldName].DataType));
                    return sor.Field<string>(_config.eloFields["ObjId"].PostazoFieldName);
                }
                catch (Exception ex2)
                {
                    log.Error("OBJ_ID extraction: " + ex.Message + " " + ex2.Message);
                }
            }
            return null;
        }
        protected override string querySent(string winpaUserId)
        {
            //String qs = "SELECT [id], [id_user] ,[iktatoszam] ,[obj_id], [stamp] ,[koltseg] ,[ragszam] ,[koltseghely_kod] ,[nev] ,[telepules]";
            //qs += ",[cim],[irsz],[szolgaltatasok],[allapot],[rendeltetesi_hely],[kuldemeny_tipus],[suly],[orszag_nev] ,[orszag_kod] ,[uv_ertek] ,[ertekny] ";
            ////qs += " from IMPORT_LEVEL where ALLAPOT = '2' and obj_id is not null and ID_USER=" + winpaUserId.ToString();
            //qs += " from IMPORT_LEVEL where ALLAPOT = '2' and ID_USER=" + winpaUserId;
            //return qs;
            return "SELECT * from IMPORT_LEVEL where ALLAPOT = '2' and ID_USER=" + winpaUserId;
        }
        protected override string mkInsert(Int64 newId, string sqltext0, string sqltext1)
        {
            if (id_is_identity == 1)
            {
                return "INSERT INTO IMPORT_LEVEL (" + sqltext0 + ", ID_USER) OUTPUT INSERTED.ID VALUES (" + sqltext1 + ", " + winpaUserId.ToString() + " )";
            }
            else
            {
                if (newId > -1)
                {
                    //qs = "INSERT INTO IMPORT_LEVEL (ID," + sqltext0 + ", ID_USER) VALUES (" + newId.ToString() + ", " + sqltext1 + ",0 )";
                    return "INSERT INTO IMPORT_LEVEL (ID," + sqltext0 + ", ID_USER) VALUES (" + newId.ToString() + ", " + sqltext1 + ", " + winpaUserId.ToString() + " )";
                }
                else
                {
                    //qs = "INSERT INTO IMPORT_LEVEL (ID, " + sqltext0 + ", ID_USER) VALUES ( 1," + sqltext1 + ",0 )";
                    newId = 1;
                    return "INSERT INTO IMPORT_LEVEL (ID, " + sqltext0 + ", ID_USER) VALUES ( 1," + sqltext1 + ", " + winpaUserId.ToString() + " )";
                }
            }
        }
    }
}
