using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ChMME;

namespace ChMME.UserControls
{
    public partial class ucTopControlsStrip : UserControl
    {
        List<ToolStripButton> _EnabledTopStripItems;

        private HelperFunction _HelpHandler;

        private SaveRecord _SaveUsingThisMethod;
        public SaveRecord SaveUsingThisMethod
        {
            get { return _SaveUsingThisMethod; }
            set { _SaveUsingThisMethod = value; }
        }

        private AddRecord _AddUsingThisMethod;
        public AddRecord AddUsingThisMethod
        {
            get { return _AddUsingThisMethod; }
            set { _AddUsingThisMethod = value; }
        }

        private SearchRecord _SearchUsingThisMethod;
        public SearchRecord SearchUsingThisMethod
        {
            get { return _SearchUsingThisMethod; }
            set { _SearchUsingThisMethod = value; }
        }

        public ucTopControlsStrip()
        {
            InitializeComponent();
        }

        internal ucTopControlsStrip(
            string titleHeading,
            AddRecord useMethodToAddRecord, SaveRecord useMethodToSaveRecord, SearchRecord useMethodToSearchRecord,
            Control parentControlToIncorporate,
            bool CanSync = false)
            : this()
        {
            tslblFormName.Text = titleHeading;

            _SaveUsingThisMethod += useMethodToSaveRecord;
            _SearchUsingThisMethod += useMethodToSearchRecord;
            _AddUsingThisMethod += useMethodToAddRecord;

            tsbtnSync.Visible = CanSync;

            _EnabledTopStripItems = new List<ToolStripButton>();

            // use method to Clear all controls,
            // which are placing inside PanelBody
            Form parentForm = (Form)parentControlToIncorporate.Parent;
            _HelpHandler = parentForm.helpHandler;
            _HelpHandler.RegisterControls(parentForm.Controls.Find("pnlBody", false)[0]);


            LoadIntoParent(parentControlToIncorporate);
        }

        #region Events
        private void ucTopControlsStrip_Load(object sender, EventArgs e)
        {

        }

        private void tsbtnSave_Click(object sender, EventArgs e)
        {
            _EnabledTopStripItems.Clear();
            _EnabledTopStripItems.Add(tsbtnSearch);
            _EnabledTopStripItems.Add(tsbtnAdd);

            SetButtonsStatus(search: true, add: true);
            _SaveUsingThisMethod();
        }

        private void tsbtnAdd_Click(object sender, EventArgs e)
        {
            _EnabledTopStripItems.Clear();
            _EnabledTopStripItems.Add(tsbtnSearch);
            _EnabledTopStripItems.Add(tsbtnSave);

            SetButtonsStatus(search: true, save: true);
            _AddUsingThisMethod();
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            _EnabledTopStripItems.Clear();
            _EnabledTopStripItems.Add(tsbtnSearch);
            _EnabledTopStripItems.Add(tsbtnAdd);

            SetButtonsStatus(search: true, add: true);
            _SearchUsingThisMethod();
        }

        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            _HelpHandler.ClearControls();
        }

        private void tsbtnSync_Click(object sender, EventArgs e)
        {

        }
        #endregion

        #region Methods
        private void SetButtonsStatus(bool add = false, bool save = false, bool search = false)
        {
            tsbtnAdd.Enabled = add;
            tsbtnSave.Enabled = save;
            tsbtnSearch.Enabled = search;
        }

        private void LoadIntoParent(Control parentControl)
        {
            parentControl.Controls.Clear();
            parentControl.Controls.Add(this);
            this.Dock = DockStyle.Fill;

            //Size = new Size(parentControl.Size.Width, parentControl.Size.Height);
            Show();
        }

        public void RevertTopControlStatus()
        {
            SetButtonsStatus();

            foreach (ToolStripButton button in _EnabledTopStripItems)
            {
                button.Enabled = true;
            }
        }
        #endregion
    }
}
