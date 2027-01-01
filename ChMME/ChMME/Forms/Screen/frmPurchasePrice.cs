using System;
using System.Collections.Generic;
using System.Data;
using System.Transactions;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;
using ChMME.UserControls;

namespace ChMME.Forms.Screen
{
    public partial class frmPurchasePrice : Form
    {
        public frmPurchasePrice()
        {
            InitializeComponent();
            FormClosing += new FormClosingEventHandler(frmPurchasePrice_FormClosing);

            ucTopControlsStrip _ucControlStrip = new ucTopControlsStrip("Purchase Price", AddRecord, SaveRecord, SearchRecord, pnlTopControls);
        }

        private void frmPurchasePrice_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.PurchasePrice);
        }

        protected override void AddRecord()
        {
            helpHandler.ClearControls();
        }

        protected override void SearchRecord()
        {
            helpHandler.ClearControls();

            try
            {
                frmSearch searchWindow = new frmSearch(
                                                "Purchase Price",
                                                ProductionBusiness.GetPurchasePrice(),
                                                BusinessGenerics.enmDBTable.PurchasePrice);
                searchWindow.ShowDialog();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        protected override void SaveRecord()
        {
            try
            {
                // get Purchase Price record in XML Format
                string xmlPurchasePrice =
                    Production.GetPurchasePriceXml(
                        threadCostTextBox.Text,
                        zariPriceTextBox.Text,
                        sequencePriceTextBox.Text,
                        purchaseDateDateTimePicker.Value
                        );

                using (TransactionScope tran = new TransactionScope())
                {
                    if (ProductionBusiness.SavePurchasePrice(xmlPurchasePrice))
                    {
                        tran.Complete();

                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));
                    }
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
                _ucControlStrip.AllowToMaintainControlStatus();
            }
        }

        private void frmPurchasePrice_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
        }
    }
}
