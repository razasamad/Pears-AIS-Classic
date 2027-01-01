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

        private SyncRecord _SyncRecordUsingThisMethod;
        public SyncRecord SyncRecordUsingThisMethod
        {
            get { return _SyncRecordUsingThisMethod; }
            set { _SyncRecordUsingThisMethod = value; }
        }

        private bool _MaintainControlStatus;

        public ucTopControlsStrip()
        {
            InitializeComponent();
        }

        internal ucTopControlsStrip(
            string titleHeading,
            AddRecord useMethodToAddRecord, SaveRecord useMethodToSaveRecord, SearchRecord useMethodToSearchRecord,
            Control parentControlToIncorporate,
            SyncRecord useMethodToSyncRecord = null)
            : this()
        {
            tslblFormName.Text = titleHeading;

            _SaveUsingThisMethod += useMethodToSaveRecord;
            _SearchUsingThisMethod += useMethodToSearchRecord;
            _AddUsingThisMethod += useMethodToAddRecord;
            _SyncRecordUsingThisMethod += useMethodToSyncRecord;

            if (useMethodToSyncRecord == null)
                tsbtnSync.Visible = false;
            else
            {
                // when allowed SYNC Button, should be visible but disable
                // enable this after selection of Record, using Method 'SetToUpdateMode()'
                tsbtnSync.Visible = true;
                tsbtnSync.Enabled = false;
            }

            //_EnabledTopStripItems = new List<ToolStripButton>();
            _MaintainControlStatus = false;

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
            _MaintainControlStatus = false;

            _SaveUsingThisMethod();

            if (!_MaintainControlStatus)
                SetButtonsStatus(search: true, add: true);
        }

        private void tsbtnAdd_Click(object sender, EventArgs e)
        {
            _MaintainControlStatus = false;

            _AddUsingThisMethod();

            if (!_MaintainControlStatus)
                SetButtonsStatus(search: true, save: true);
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            SetButtonsStatus(search: true, add: true);

            _SearchUsingThisMethod();
        }

        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            _HelpHandler.ClearControls();
        }

        private void tsbtnSync_Click(object sender, EventArgs e)
        {
            _SyncRecordUsingThisMethod();
        }
        #endregion

        #region Methods
        private void LoadIntoParent(Control parentControl)
        {
            parentControl.Controls.Clear();
            parentControl.Controls.Add(this);
            this.Dock = DockStyle.Fill;

            //Size = new Size(parentControl.Size.Width, parentControl.Size.Height);
            Show();
        }

        private void SetButtonsStatus(bool add = false, bool save = false, bool search = false)
        {
            tsbtnAdd.Enabled = add;
            tsbtnSave.Enabled = save;
            tsbtnSearch.Enabled = search;
        }

        public void SetToUpdateMode(bool allowToSync = false)
        {
            tsbtnAdd.Enabled = false;
            tsbtnSave.Enabled = true;
            tsbtnSearch.Enabled = true;

            tsbtnSync.Enabled = allowToSync;
        }

        /// <summary>
        /// This method is used, when error occured during processing,
        /// then system should recover its control last Enable/Disable state
        /// </summary>
        public void AllowToMaintainControlStatus()
        {
            _MaintainControlStatus = true;
        }
        #endregion
    }
}
