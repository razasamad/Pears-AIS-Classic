using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BLL
{
    class BusinessControls : BaseBusiness
    {
        public static DataTable GetPartyDesign(string partyName, int partyDesignID = 0, int partyID = 0)
        {
            DataTable table = ChocosDb.ExecuteDataSet(SPsName.Get_PartyDesign, partyName, partyDesignID, partyID).Tables[0];

            return table;
        }
    }
}
