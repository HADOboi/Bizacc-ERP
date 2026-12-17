namespace atACC.ADM.Reports
{
    partial class LoadingListView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoadingListView));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.radDeliveryNote = new atACCFramework.UserControls.atRadioButton();
            this.radSalesInvoice = new atACCFramework.UserControls.atRadioButton();
            this.grpCommon1 = new atACCFramework.UserControls.atGroupBox();
            this.chkallsalesType = new System.Windows.Forms.CheckBox();
            this.chkallSalesMan = new System.Windows.Forms.CheckBox();
            this.lblSalesType = new atACCFramework.UserControls.atLabel();
            this.cmbsalestype = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSalesman = new atACCFramework.UserControls.atLabel();
            this.cmbsalesman = new atACCFramework.UserControls.ComboBoxExt();
            this.grpCommon2 = new atACCFramework.UserControls.atGroupBox();
            this.radAll = new atACCFramework.UserControls.atRadioButton();
            this.cmbgroup = new atACCFramework.UserControls.ComboBoxExt();
            this.radGroup = new atACCFramework.UserControls.atRadioButton();
            this.cmbparty = new atACCFramework.UserControls.ComboBoxExt();
            this.radParty = new atACCFramework.UserControls.atRadioButton();
            this.reportCriteria = new atACCFramework.UserControls.ucReportCriteria();
            this.chkallvouchers = new System.Windows.Forms.CheckBox();
            this.btnShowInvoices = new atACCFramework.UserControls.atButton();
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.lstinvoices = new System.Windows.Forms.CheckedListBox();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.atPanel3 = new atACCFramework.UserControls.atPanel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblReportof = new atACCFramework.UserControls.atLabel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.grpCommon1.SuspendLayout();
            this.grpCommon2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            this.atPanel1.SuspendLayout();
            this.atPanel3.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // radDeliveryNote
            // 
            resources.ApplyResources(this.radDeliveryNote, "radDeliveryNote");
            this.radDeliveryNote.Name = "radDeliveryNote";
            this.radDeliveryNote.UseVisualStyleBackColor = true;
            // 
            // radSalesInvoice
            // 
            resources.ApplyResources(this.radSalesInvoice, "radSalesInvoice");
            this.radSalesInvoice.Checked = true;
            this.radSalesInvoice.Name = "radSalesInvoice";
            this.radSalesInvoice.TabStop = true;
            this.radSalesInvoice.UseVisualStyleBackColor = true;
            // 
            // grpCommon1
            // 
            this.grpCommon1.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon1.Controls.Add(this.chkallsalesType);
            this.grpCommon1.Controls.Add(this.chkallSalesMan);
            this.grpCommon1.Controls.Add(this.lblSalesType);
            this.grpCommon1.Controls.Add(this.cmbsalestype);
            this.grpCommon1.Controls.Add(this.lblSalesman);
            this.grpCommon1.Controls.Add(this.cmbsalesman);
            resources.ApplyResources(this.grpCommon1, "grpCommon1");
            this.grpCommon1.Name = "grpCommon1";
            this.grpCommon1.TabStop = false;
            // 
            // chkallsalesType
            // 
            resources.ApplyResources(this.chkallsalesType, "chkallsalesType");
            this.chkallsalesType.Checked = true;
            this.chkallsalesType.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkallsalesType.Name = "chkallsalesType";
            this.chkallsalesType.UseVisualStyleBackColor = true;
            this.chkallsalesType.CheckedChanged += new System.EventHandler(this.chkallsalesType_CheckedChanged);
            // 
            // chkallSalesMan
            // 
            resources.ApplyResources(this.chkallSalesMan, "chkallSalesMan");
            this.chkallSalesMan.Checked = true;
            this.chkallSalesMan.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkallSalesMan.Name = "chkallSalesMan";
            this.chkallSalesMan.UseVisualStyleBackColor = true;
            this.chkallSalesMan.CheckedChanged += new System.EventHandler(this.chkallSalesMan_CheckedChanged);
            // 
            // lblSalesType
            // 
            resources.ApplyResources(this.lblSalesType, "lblSalesType");
            this.lblSalesType.Name = "lblSalesType";
            this.lblSalesType.RequiredField = false;
            // 
            // cmbsalestype
            // 
            this.cmbsalestype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbsalestype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbsalestype.DropDownHeight = 300;
            this.cmbsalestype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbsalestype, "cmbsalestype");
            this.cmbsalestype.FormattingEnabled = true;
            this.cmbsalestype.Name = "cmbsalestype";
            // 
            // lblSalesman
            // 
            resources.ApplyResources(this.lblSalesman, "lblSalesman");
            this.lblSalesman.Name = "lblSalesman";
            this.lblSalesman.RequiredField = false;
            // 
            // cmbsalesman
            // 
            this.cmbsalesman.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbsalesman.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbsalesman.DropDownHeight = 300;
            this.cmbsalesman.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbsalesman, "cmbsalesman");
            this.cmbsalesman.FormattingEnabled = true;
            this.cmbsalesman.Name = "cmbsalesman";
            // 
            // grpCommon2
            // 
            this.grpCommon2.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon2.Controls.Add(this.radAll);
            this.grpCommon2.Controls.Add(this.cmbgroup);
            this.grpCommon2.Controls.Add(this.radGroup);
            this.grpCommon2.Controls.Add(this.cmbparty);
            this.grpCommon2.Controls.Add(this.radParty);
            resources.ApplyResources(this.grpCommon2, "grpCommon2");
            this.grpCommon2.Name = "grpCommon2";
            this.grpCommon2.TabStop = false;
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.radAll.Name = "radAll";
            this.radAll.UseVisualStyleBackColor = true;
            // 
            // cmbgroup
            // 
            this.cmbgroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbgroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbgroup.DropDownHeight = 300;
            this.cmbgroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbgroup, "cmbgroup");
            this.cmbgroup.FormattingEnabled = true;
            this.cmbgroup.Name = "cmbgroup";
            // 
            // radGroup
            // 
            resources.ApplyResources(this.radGroup, "radGroup");
            this.radGroup.Name = "radGroup";
            this.radGroup.UseVisualStyleBackColor = true;
            // 
            // cmbparty
            // 
            this.cmbparty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbparty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbparty.DropDownHeight = 300;
            this.cmbparty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbparty, "cmbparty");
            this.cmbparty.FormattingEnabled = true;
            this.cmbparty.Name = "cmbparty";
            // 
            // radParty
            // 
            resources.ApplyResources(this.radParty, "radParty");
            this.radParty.Checked = true;
            this.radParty.Name = "radParty";
            this.radParty.TabStop = true;
            this.radParty.UseVisualStyleBackColor = true;
            // 
            // reportCriteria
            // 
            this.reportCriteria.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.reportCriteria, "reportCriteria");
            this.reportCriteria.FromDate = new System.DateTime(2019, 2, 18, 11, 27, 10, 821);
            this.reportCriteria.Name = "reportCriteria";
            this.reportCriteria.ToDate = new System.DateTime(2019, 2, 18, 11, 27, 10, 821);
            // 
            // chkallvouchers
            // 
            resources.ApplyResources(this.chkallvouchers, "chkallvouchers");
            this.chkallvouchers.Name = "chkallvouchers";
            this.chkallvouchers.UseVisualStyleBackColor = true;
            this.chkallvouchers.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // btnShowInvoices
            // 
            this.btnShowInvoices.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnShowInvoices.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnShowInvoices, "btnShowInvoices");
            this.btnShowInvoices.ForeColor = System.Drawing.Color.White;
            this.btnShowInvoices.Name = "btnShowInvoices";
            this.btnShowInvoices.UseVisualStyleBackColor = false;
            this.btnShowInvoices.Click += new System.EventHandler(this.btnShowInvoices_Click);
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            // 
            // lstinvoices
            // 
            this.lstinvoices.FormattingEnabled = true;
            resources.ApplyResources(this.lstinvoices, "lstinvoices");
            this.lstinvoices.Name = "lstinvoices";
            // 
            // atPanel1
            // 
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.atPanel3);
            this.atPanel1.Controls.Add(this.lblReportof);
            this.atPanel1.Controls.Add(this.btnSeperator0);
            this.atPanel1.Controls.Add(this.btnSeperator1);
            this.atPanel1.Name = "atPanel1";
            // 
            // atPanel3
            // 
            this.atPanel3.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel3.Controls.Add(this.radDeliveryNote);
            this.atPanel3.Controls.Add(this.btnSeperator2);
            this.atPanel3.Controls.Add(this.radSalesInvoice);
            resources.ApplyResources(this.atPanel3, "atPanel3");
            this.atPanel3.Name = "atPanel3";
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblReportof
            // 
            resources.ApplyResources(this.lblReportof, "lblReportof");
            this.lblReportof.Name = "lblReportof";
            this.lblReportof.RequiredField = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // btnSeperator1
            // 
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpCommon1);
            this.pnlMain.Controls.Add(this.grpCommon2);
            this.pnlMain.Controls.Add(this.btnShowInvoices);
            this.pnlMain.Controls.Add(this.reportCriteria);
            this.pnlMain.Controls.Add(this.lstinvoices);
            this.pnlMain.Controls.Add(this.chkallvouchers);
            this.pnlMain.Name = "pnlMain";
            // 
            // LoadingListView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.atPanel1);
            this.Name = "LoadingListView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.LoadingListView_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.LoadingListView_atDesignClick);
            this.Load += new System.EventHandler(this.LoadingListView_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.atPanel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.grpCommon1.ResumeLayout(false);
            this.grpCommon1.PerformLayout();
            this.grpCommon2.ResumeLayout(false);
            this.grpCommon2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            this.atPanel3.ResumeLayout(false);
            this.atPanel3.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atRadioButton radDeliveryNote;
        private atACCFramework.UserControls.atRadioButton radSalesInvoice;
        private atACCFramework.UserControls.atGroupBox grpCommon1;
        private atACCFramework.UserControls.atLabel lblSalesType;
        private atACCFramework.UserControls.ComboBoxExt cmbsalestype;
        private atACCFramework.UserControls.atLabel lblSalesman;
        private atACCFramework.UserControls.ComboBoxExt cmbsalesman;
        private atACCFramework.UserControls.atGroupBox grpCommon2;
        private atACCFramework.UserControls.atRadioButton radAll;
        private atACCFramework.UserControls.ComboBoxExt cmbgroup;
        private atACCFramework.UserControls.atRadioButton radGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbparty;
        private atACCFramework.UserControls.atRadioButton radParty;
        private atACCFramework.UserControls.ucReportCriteria reportCriteria;
        private System.Windows.Forms.CheckBox chkallvouchers;
        private atACCFramework.UserControls.atButton btnShowInvoices;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private System.Windows.Forms.CheckedListBox lstinvoices;
        private System.Windows.Forms.CheckBox chkallsalesType;
        private System.Windows.Forms.CheckBox chkallSalesMan;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atPanel atPanel3;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblReportof;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atPanel pnlMain;
    }
}