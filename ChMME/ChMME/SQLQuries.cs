using System.Text;

namespace ChMME
{
    class SQLQuries
    {
        StringBuilder cmd = new StringBuilder();

        public const string Get_Party = "Select PkPartyID, PartyName From Party Where '{0}' = '' Or PartyName like '{0}'";

        public const string Get_OrderInvoice =
                                        "Select Odr.OrderCost, IsNull(SUM(Inv.InvoiceAmount),0) 'PrevInvoiceAmt' " +
                                        "From [Order] Odr " +
                                        "Left Join Invoice Inv On Inv.FkOrderID = Odr.PkOrderID " +
                                        "Where Odr.PkOrderID = {0} Group By Odr.PkOrderID, Odr.OrderCost";

    }
}
