using System.Text;

namespace ChMME
{
    class SQLQuries
    {
        StringBuilder cmd = new StringBuilder();

        public const string Get_Party = "Select PkPartyID, PartyName From Party Where '{0}' = '' Or PartyName like '{0}' And {1} <= 0 Or PkPartyID = {1}";

        public const string Get_OrderInvoice =
                                        "Select Odr.OrderCost, IsNull(SUM(Inv.InvoiceAmount),0) 'PrevInvoiceAmt' " +
                                        "From [Order] Odr " +
                                        "Left Join Invoice Inv On Inv.FkOrderID = Odr.PkOrderID " +
                                        "Where Odr.PkOrderID = {0} Group By Odr.PkOrderID, Odr.OrderCost";

        public const string Get_LastRowNumber = "Select Top(1) ROW_NUMBER() Over(Order By [Pk{0}ID]) Number From [{0}] Order By Number Desc";
    }
}
