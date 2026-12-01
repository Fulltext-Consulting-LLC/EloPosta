using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Excel = Microsoft.Office.Interop.Excel;
using System.Xml.Linq;
using System.Data;
using ELOPosta.config;
using ELOPosta.db;

namespace ELOPosta.postazo
{
    /// <summary>
    /// Az interfész Excel felé néző oldala
    /// </summary>
    class EloExcel : IPostazo
    {
        private static log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private static int firstLine = 12;
        private static int lastLine = 24;
        private static int xlDown = -4121;
        private static int xlFormatFromLeftOrAbove = 0;
        //private static int exportExcel = 0;
        private Excel.Application xlApp;
        private Excel.Workbook xlWorkbook = null;
        private Excel.Worksheet xlSheet = null;
        private int lineNo;
        //private int pageNo;
        private XDocument _config;
        private SummaryGroupPrototype summaryGroupPrototype;
        private Dictionary<SummaryGroupPrototype, int> summary;

        /// <summary>
        /// konstruktor
        /// </summary>
        /// <remarks>konfiguráció beolvasása, excel template megnyitása</remarks>
        public EloExcel()
        {
            _config = PostaConfig.getPostaConfig().getPConfig();
            xlApp = new Excel.Application();
            lineNo = firstLine;
            //pageNo = 1;
            summaryGroupPrototype = setupSummaryGroups();
            summary = new Dictionary<SummaryGroupPrototype, int>();
        }

        private void mkNewWkBook()
        {
            String inputFile = _config.Element("Postazo").Element("ExcelFileIn").Attribute("text").Value;
            try
            {
                firstLine = Int32.Parse(_config.Element("Postazo").Element("ExcelFileIn").Attribute("firstEffectiveLine").Value);
            }
            catch (Exception e)
            {
                log.Info("Can't parse ExcelFileIn.firstEffectiveLine", e);
            }
            try
            {
                lastLine = Int32.Parse(_config.Element("Postazo").Element("ExcelFileIn").Attribute("lastEffectiveLine").Value);
            }
            catch (Exception e)
            {
                log.Info("Can't parse ExcelFileIn.lastEffectiveLine", e);
            }

            xlWorkbook = xlApp.Workbooks.Open(inputFile, Excel.XlUpdateLinks.xlUpdateLinksNever, true);
            xlSheet = xlWorkbook.Worksheets[1];
            if (xlWorkbook == null)
            {
                throw new ArgumentException("Can't load Excel file " + inputFile);
            }
        }
        
        /// <summary>
        /// Kimenő file nevének legózása
        /// </summary>
        /// <returns>file neve</returns>
        private String outputFileName()
        {
            String ret = _config.Element("Postazo").Element("ExcelFileOut").Attribute("text").Value;
            log.Info("Output filename: " + ret);
            // TIGAZ #1277 START
            // ret = ret.Replace("~DATE~", DateTime.Now.ToShortDateString());
            String dtime = DateTime.Now.ToShortDateString() + DateTime.Now.ToShortTimeString();
            dtime = dtime.Replace(":", "-");
            ret = ret.Replace("~DATE~", dtime);
            // TIGAZ #1277 END
            log.Info("Output filename: " + ret);
            return ret;
        }

        /// <summary>
        /// Új sor az excelbe
        /// </summary>
        /// <param name="rec"></param>
        /// <returns>sorszám</returns>
        public Int64 addRecord(DataRow rec)
        {
            return addRecord(rec, null);
        }
        public Int64 addRecord(DataRow rec, string envelopeText)
        {
            if (xlWorkbook == null)
            {
                mkNewWkBook();
            }
            try
            {
                LogDb.getLogDb().logEvent(LogDb.LogdbEventType.Pushed, rec);
            }
            catch (Exception ex)
            {
                log.Warn("EloWinpa logDb", ex);
            }
            insertXlLineIfNeeded(lineNo);
            try
            {
                Excel.Range c = xlSheet.Cells[lineNo, 1];
                c.set_Value(Excel.XlRangeValueDataType.xlRangeValueDefault, (lineNo - firstLine + 1).ToString());

            }
            catch (Exception e)
            {
                log.Warn("Can't set first column counter.", e);
            } 
            addSummary(rec);
            foreach (XElement field in _config.Element("Postazo").Element("Fields").Elements())
            {
                String v = null;
                String eloname = null;
                String aDictionary = null;
                try
                {
                    v = getAttribute(field,"ExcelCol");
                    eloname = getAttribute(field,"ELOName");
                    aDictionary = getAttribute(field, "Dictionary");
                }
                catch (Exception)
                {
                    v = "";
                }
                if (!String.IsNullOrEmpty(v))
                {
                    try
                    {
                        //#1266
                        string value = rec.Field<String>(eloname);
                        if (envelopeText != null)
                        {
                            if (field.Attribute("onSendingJoinMultiEnvelope") != null)
                            {
                                value = envelopeText;
                            }
                        }
                        Excel.Range c = xlSheet.Cells[lineNo, int.Parse(v)];
                        try
                        {
                            c.set_Value(
                                Excel.XlRangeValueDataType.xlRangeValueDefault,
                                c.get_Value(Excel.XlRangeValueDataType.xlRangeValueDefault) + value + " ");
                        }
                        catch (Exception)
                        {
                            c.set_Value(Excel.XlRangeValueDataType.xlRangeValueDefault, value);
                        }
                        //#1266 /
                        foreach (XElement e in _config.Element("Postazo").Element(aDictionary).Elements())
                        {
                            if (getAttribute(e, "ELOName").Equals(rec.Field<String>(eloname))
                                && !String.IsNullOrWhiteSpace(rec.Field<String>(eloname))
                                && getAttribute(e, "Excel").Equals("NODETAIL"))
                            {
                                //Excel.Range s = xlSheet.Cells[lineNo, 1];
                                //s.set_Value(Excel.XlRangeValueDataType.xlRangeValueDefault, "NODETAIL");
                                throw new NoExcelDetailNeededException();
                            }
                        }
                    }
                    catch (NoExcelDetailNeededException) 
                    {
                        Excel.Range r = xlSheet.Rows[lineNo];
                        r.Delete(Excel.XlDeleteShiftDirection.xlShiftUp);
                        lineNo--;
                    }
                    catch (Exception e)
                    {
                        log.Warn("EloExcel exception:", e);
                        //throw;
                    }
                }
            }
            return lineNo++;
        }

        /// <summary>
        /// Kiküldve funkció: Excelben ez nem értelmezhető
        /// </summary>
        /// <returns></returns>
        /// <exception>Az Excel alapú postakönyv nem tölthető vissza!</exception>
        public DataTable sent()
        {
            throw new NotImplementedException("Az Excel alapú postakönyv nem tölthető vissza!");
        }

        /// <summary>
        /// Excel bezárása
        /// </summary>
        public void saveandclose()
        {
            if (xlWorkbook != null)
            {
                printSummary();
                xlWorkbook.SaveAs(outputFileName());
                xlWorkbook.Close();
                xlWorkbook = null;
            }
        }

        /// <summary>
        /// Excel bezárása
        /// </summary>
        public void done()
        {
            if (xlApp != null)
            {
                xlApp.DisplayAlerts = true;
                xlApp.Quit();
                System.Runtime.InteropServices.Marshal.ReleaseComObject(xlApp);
                xlApp = null;
            }

            // Clean up memory so Excel can shut down.
            GC.Collect();
            GC.WaitForPendingFinalizers();

            // The GC needs to be called twice in order to get the
            // Finalizers called - the first time in, it simply makes
            // a list of what is to be finalized, the second time in,
            // it actually the finalizing. Only then will the
            // object do its automatic ReleaseComObject.
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        /// <summary>
        /// dummy, excelnél nem kell
        /// </summary>
        /// <param name="id"></param>
        /// <returns>true</returns>
        public bool sentConfirmed(int id)
        {
            return true;
        }

        private void addSummary(DataRow rec) 
        {
            SummaryGroupPrototype key = (SummaryGroupPrototype)summaryGroupPrototype.Clone();
            for (int i = 0; i < summaryGroupPrototype.list.Count; i++)
            {
                key.list.Add(rec.Field<String>(summaryGroupPrototype.list.ElementAt<String>(i)));
            }
            int cnt;
            try
            {
                cnt = summary[key];
            }
            catch (Exception) 
            {
                cnt = 0;
            }
            if (cnt == 0)
            {
                summary.Add(key, 1);
            }
            else
            {
                summary[key]++;
            }
        }

        private SummaryGroupPrototype setupSummaryGroups()
        {
            SummaryGroupPrototype ret = new SummaryGroupPrototype();
            foreach (XElement field in _config.Element("Postazo").Element("Fields").Elements())
            {
                String eloname = null;
                String v = null;
                try
                {
                    v = field.Attribute("ExcelGrp").Value;
                    eloname = field.Attribute("ELOName").Value;
                    if ("True".Equals(v))
                    {
                        ret.list.Add(eloname);
                    }
                }
                catch (Exception)
                {
                    //SINK
                }
            }
            return ret;
        }

        private void printSummary()
        {
            // aláhúzás
            // NODETAIL eldobálás és lineNo beállítás
            // Összesítő
            insertXlLineIfNeededIncerementLineNo(lineNo);
            insertXlLineIfNeededIncerementLineNo(lineNo);
            foreach (SummaryGroupPrototype key in summary.Keys)
            {
                insertXlLineIfNeeded(lineNo);
                Excel.Range c2 = xlSheet.Cells[lineNo, 2];
                Excel.Range c3 = xlSheet.Cells[lineNo, 3];
                String keyname = "Összesítés: " + key.ToString();
                c2.set_Value(Excel.XlRangeValueDataType.xlRangeValueDefault, keyname);
                c3.set_Value(Excel.XlRangeValueDataType.xlRangeValueDefault, summary[key].ToString());
                lineNo++;
            }
        }

        private int insertXlLineIfNeededIncerementLineNo(int _lineNo)
        {
            insertXlLineIfNeeded(_lineNo);
            return _lineNo++;
        }

        private void insertXlLineIfNeeded(int _lineNo)
        {
            if (_lineNo > lastLine)
            {
                //oExcel.sheets(1).rows(i + firstLine).Insert(Shift:=xlDown, CopyOrigin:=xlFormatFromLeftOrAbove)
                ((Excel.Range)xlSheet.Rows[_lineNo + 1]).Insert(xlDown, xlFormatFromLeftOrAbove);
                ((Excel.Range)xlSheet.Rows[_lineNo + 1]).FormulaArray = ((Excel.Range)xlSheet.Rows[firstLine + 1]).FormulaArray;
                ((Excel.Range)xlSheet.Rows[_lineNo + 1]).Style = ((Excel.Range)xlSheet.Rows[firstLine + 1]).Style;
                // Borders property is Read Only??
                // ((Excel.Range)xlSheet.Rows[_lineNo + 1]).Borders = ((Excel.Range)xlSheet.Rows[firstLine + 1]).Borders;
                // 2012.02.19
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
        public string getObjId(DataRow sor)
        {
            //in excel it's not possible
            return null;
        }

        public bool test_sent()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// tells the field ID used for the tracking number
        /// </summary>
        string IPostazo.tracknoFieldName
        {
            get
            {
                return "2";
            }
        }
    }
}
