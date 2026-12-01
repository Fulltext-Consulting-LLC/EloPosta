using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace ELOPosta.config
{
    /// <summary>
    /// Config tábla sora
    /// </summary>
    public class PostaConfigField
    {
        /// <summary>
        /// id: xml  fields sor egyedi azonosítója, sorszáma
        /// </summary>
        public String id { get; set; }
        /// <summary>
        /// Req: required = "K"ötelező, "O"pcionális
        /// </summary>
        public String Req { get; set; }
        /// <summary>
        /// Dir: direction = "E"LO adata vagy "P"ostázó adata, illetve "S"zinkronizálandó
        /// </summary>
        public String Dir { get; set; }
        /*
        /// <summary>
        /// ExcelCol: Excel postakönyv oszlop száma
        /// </summary>
        public String ExcelCol { get; set; }
        /// <summary>
        /// WinPaGDB: Winpa (7.3-tól) adatmező neve
        /// </summary>
        public String WinPaGDB { get; set; }
        /// <summary>
        /// WinPaGDB: Winpa (7.3-tól) adatmező neve
        /// </summary>
        public String efj { get; set; }
        */
        /// <summary>
        /// Adatbázis verzió alapján, a postázó DB adatmező neve (WinPaGdb = "x", ExcelCol ="x", vagy efj = "x")
        /// </summary>
        public String PostazoFieldName { get; set; }
        /// <summary>
        /// ELOName: ELO Keywording form database groupname 
        /// or MAP key
        /// </summary>
        public String ELOName { get; set; }
        /// <summary>
        /// Visible: True/False/Detail láthatóság az interfész GUI-n
        /// </summary>
        public String Visible { get; set; }
        /// <summary>
        /// Az export során a megadott hossznál csonkolja az adatot (opcionális, 2010. 03. 31 óta)
        /// </summary>
        public String maxLength { get; set; }
        /// <summary>
        /// toPrePay: a státusz mező tartalma átadás előtt 
        /// </summary>
        public String toPrePay { get; set; }
        /// <summary>
        /// processing: a státusz mező tartalma átadás után
        /// </summary>
        public String processing { get; set; }
        /// <summary>
        /// PrePayed: a státusz mező tartalma visszatöltés után
        /// </summary>
        public String PrePayed { get; set; }
        /// <summary>
        /// A mező megfeleltetés egyértelmű vagy nem
        /// </summary>
        public String NoAutoCopy { get; set; }
        /// <summary>
        /// field name on GUI
        /// </summary>
        public String VisibleName { get; set; }
        /// <summary>
        /// field order on GUI
        /// </summary>
        public UInt32 Order { get; set; }
        /// <summary>
        /// A mezőhöz rendelt szótár neve
        /// </summary>
        public String Dictionary { get; set; }
        /// <summary>
        /// A mezőhöz rendelt szótár
        /// </summary>
        public List<XElement> aDictionary { get; set; }
        /// <summary>
        /// Szeperátor karakter vonalkódok közé
        /// </summary>
        public String onSendingJoinMultiEnvelope { get; set; }
        /// <summary>
        /// ELO azonosító jelzése
        /// </summary>
        public bool eloUniqueKey { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public PostaConfigField() 
        { 
            id = null;
            Req = null;
            Dir = null;
            ELOName = null;
            PostazoFieldName = null;
            Visible = null;
            maxLength = null;
            toPrePay = null;
            processing = null;
            PrePayed = null;
            NoAutoCopy = null;
            VisibleName = null;
            Order = 0;
            Dictionary = null;
            onSendingJoinMultiEnvelope = null;
            eloUniqueKey = false;
            aDictionary = null;
        }
        /// <summary>
        /// Is the paramater name an ELO group name
        /// </summary>
        /// <param name="name"></param>
        /// <returns>true if it is</returns>
        public bool isName(String name)
        {
            return (ELOName == name);
        }
    }
}
