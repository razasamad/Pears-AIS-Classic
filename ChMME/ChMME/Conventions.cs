using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME
{
    /// <summary>
    /// Naming Conventions of this system
    /// </summary>
    public class Conventions
    {
        /// <summary>
        /// Name of all Titles used in this system
        /// </summary>
        public static Dictionary<enmTitles, string> Titles =
            new Dictionary<enmTitles, string>() {

                {enmTitles.OrderStitches,  "Order Stitches"},
                {enmTitles.PartyNames,     "Parties"},
                {enmTitles.SearchGrid,     "Search"},
                {enmTitles.InvoiceLines,   "Invoice Lines"},
                {enmTitles.Invoices,       "Invoice"},
                {enmTitles.PartyDesigns,   "Design"},
                {enmTitles.PurchaseRate,   "Purchase Rate"},
            };
        public enum enmTitles { OrderStitches, PartyNames, SearchGrid, InvoiceLines, Invoices, PartyDesigns, PurchaseRate }


        /// <summary>
        /// Name of all Database Tables
        /// </summary>
        public static Dictionary<enmDBTables, string> DBTables =
            new Dictionary<enmDBTables, string>()
            {
                {enmDBTables.Production,  "Production"}
            };
        public enum enmDBTables { Production }


        /// <summary>
        /// Name of all Database Tables Columns
        /// </summary>
        public static Dictionary<enmDBColumns, string> DBColumns =
            new Dictionary<enmDBColumns, string>()
            {
                {enmDBColumns.PartyName,  "PartyName"}
            };
        public enum enmDBColumns { PartyName }


        /// <summary>
        /// Name of all UI Grid Columns
        /// </summary>
        public static Dictionary<string, string> GridColumns =
            new Dictionary<string, string>()
            {
            };


        /// <summary>
        /// Name of all UI DataTable Columns
        /// </summary>
        public static Dictionary<string, string> DataTableColumns =
            new Dictionary<string, string>()
            {
            };
    }
}
