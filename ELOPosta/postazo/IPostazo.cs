using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace ELOPosta.postazo
{
    /// <summary>
    /// A Winpa és Excel oldalak közös interfésze
    /// </summary>
    public interface IPostazo
    {
        /// <summary>
        /// Új rekord a postázónak
        /// </summary>
        /// <param name="rec"></param>
        /// <returns>Postázón belüli ID</returns>
        Int64 addRecord(DataRow rec);
        /// <summary>
        /// Új rekord a postázónak
        /// </summary>
        /// <param name="rec"></param>
        /// <param name="envelopeText">boríték azonosító</param>
        /// <returns>Postázón belüli ID</returns>
        Int64 addRecord(DataRow rec, string envelopeText);
        /// <summary>
        /// Add summary, save it, etc
        /// </summary>
        void saveandclose();
        /// <summary>
        /// Postázó lezárható
        /// </summary>
        void done();
        /// <summary>
        /// Kiküldött elemek elkérése a Postázótól
        /// Postázónak átadva állapotból Kiküldött állapotba állítgható ELOban
        /// </summary>
        /// <returns></returns>
        DataTable sent();
        /// <summary>
        /// Kiküldött Állpot visszaírva. Rendben.
        /// </summary>
        /// <param name="id">Postázó ID</param>
        /// <returns></returns>
        bool sentConfirmed(int id);
        /// <summary>
        /// returns the elo id (either object or workflow) extracted from DataRow and converted to string
        /// </summary>
        /// <param name="sor">DataRow to process</param>
        /// <returns>Id, or null if no such ID exists</returns>
        string getObjId(DataRow sor);
        /// <summary>
        /// tells the field ID used for the tracking number
        /// </summary>
        string tracknoFieldName { get; }
        /// <summary>
        /// TEST function
        /// 
        /// Simulate the WinPa post-book creation for integration testing purposes
        /// </summary>
        /// <returns></returns>
        bool test_sent();
    }
}
