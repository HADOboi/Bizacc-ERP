namespace atACC.ADM.Tools
{
    partial class BarcodeDesignerView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BarcodeDesignerView));
            this.lblPrnfilecap = new atACCFramework.UserControls.atLabel();
            this.lblPrinterCap = new atACCFramework.UserControls.atLabel();
            this.lblTransactionType = new atACCFramework.UserControls.atLabel();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnClose = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.lblPrinter = new atACCFramework.UserControls.atLabel();
            this.errPvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.btnInternalDesigner = new atACCFramework.UserControls.atButton();
            this.grpDesignType = new atACCFramework.UserControls.atGroupBox();
            this.radInternal = new atACCFramework.UserControls.atRadioButton();
            this.radExternal = new atACCFramework.UserControls.atRadioButton();
            this.lblPrnFile = new atACCFramework.UserControls.atLabel();
            this.cmbTransaction = new atACCFramework.UserControls.ComboBoxExt();
            this.btnBrowse = new atACCFramework.UserControls.atButton();
            this.btnPrinter = new atACCFramework.UserControls.atButton();
            this.btnBarcodeFieldList = new atACCFramework.UserControls.atButton();
            this.btnClose1 = new System.Windows.Forms.Button();
            this.atGroupBox1 = new atACCFramework.UserControls.atGroupBox();
            this.grpMain = new atACCFramework.UserControls.atGroupBox();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPvdr)).BeginInit();
            this.grpDesignType.SuspendLayout();
            this.atGroupBox1.SuspendLayout();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblPrnfilecap
            // 
            resources.ApplyResources(this.lblPrnfilecap, "lblPrnfilecap");
            this.lblPrnfilecap.Name = "lblPrnfilecap";
            this.lblPrnfilecap.RequiredField = false;
            // 
            // lblPrinterCap
            // 
            resources.ApplyResources(this.lblPrinterCap, "lblPrinterCap");
            this.lblPrinterCap.Name = "lblPrinterCap";
            this.lblPrinterCap.RequiredField = false;
            // 
            // lblTransactionType
            // 
            resources.ApplyResources(this.lblTransactionType, "lblTransactionType");
            this.lblTransactionType.Name = "lblTransactionType";
            this.lblTransactionType.RequiredField = false;
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblPrinter
            // 
            resources.ApplyResources(this.lblPrinter, "lblPrinter");
            this.lblPrinter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPrinter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPrinter.Name = "lblPrinter";
            this.lblPrinter.RequiredField = false;
            // 
            // errPvdr
            // 
            this.errPvdr.ContainerControl = this;
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // btnInternalDesigner
            // 
            this.btnInternalDesigner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnInternalDesigner.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnInternalDesigner, "btnInternalDesigner");
            this.btnInternalDesigner.ForeColor = System.Drawing.Color.White;
            this.btnInternalDesigner.Name = "btnInternalDesigner";
            this.btnInternalDesigner.UseVisualStyleBackColor = false;
            this.btnInternalDesigner.Click += new System.EventHandler(this.btnInternalDesigner_Click);
            // 
            // grpDesignType
            // 
            this.grpDesignType.BackColor = System.Drawing.Color.Transparent;
            this.grpDesignType.Controls.Add(this.radInternal);
            this.grpDesignType.Controls.Add(this.radExternal);
            resources.ApplyResources(this.grpDesignType, "grpDesignType");
            this.grpDesignType.Name = "grpDesignType";
            this.grpDesignType.TabStop = false;
            // 
            // radInternal
            // 
            resources.ApplyResources(this.radInternal, "radInternal");
            this.radInternal.Checked = true;
            this.radInternal.Name = "radInternal";
            this.radInternal.TabStop = true;
            this.radInternal.UseVisualStyleBackColor = true;
            this.radInternal.CheckedChanged += new System.EventHandler(this.radInternal_CheckedChanged);
            // 
            // radExternal
            // 
            resources.ApplyResources(this.radExternal, "radExternal");
            this.radExternal.Name = "radExternal";
            this.radExternal.UseVisualStyleBackColor = true;
            this.radExternal.CheckedChanged += new System.EventHandler(this.radExternal_CheckedChanged);
            // 
            // lblPrnFile
            // 
            resources.ApplyResources(this.lblPrnFile, "lblPrnFile");
            this.lblPrnFile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPrnFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPrnFile.Name = "lblPrnFile";
            this.lblPrnFile.RequiredField = false;
            // 
            // cmbTransaction
            // 
            this.cmbTransaction.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTransaction.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTransaction.DropDownHeight = 300;
            this.cmbTransaction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbTransaction, "cmbTransaction");
            this.cmbTransaction.FormattingEnabled = true;
            this.cmbTransaction.Name = "cmbTransaction";
            this.cmbTransaction.SelectedIndexChanged += new System.EventHandler(this.cmbTransaction_SelectedIndexChanged);
            this.cmbTransaction.SelectedValueChanged += new System.EventHandler(this.cmbTransaction_SelectedValueChanged);
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnBrowse, "btnBrowse");
            this.btnBrowse.ForeColor = System.Drawing.Color.White;
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // btnPrinter
            // 
            this.btnPrinter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnPrinter.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnPrinter, "btnPrinter");
            this.btnPrinter.ForeColor = System.Drawing.Color.White;
            this.btnPrinter.Name = "btnPrinter";
            this.btnPrinter.UseVisualStyleBackColor = false;
            this.btnPrinter.Click += new System.EventHandler(this.btnPrinter_Click);
            // 
            // btnBarcodeFieldList
            // 
            this.btnBarcodeFieldList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnBarcodeFieldList.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnBarcodeFieldList, "btnBarcodeFieldList");
            this.btnBarcodeFieldList.ForeColor = System.Drawing.Color.White;
            this.btnBarcodeFieldList.Name = "btnBarcodeFieldList";
            this.btnBarcodeFieldList.UseVisualStyleBackColor = false;
            this.btnBarcodeFieldList.Click += new System.EventHandler(this.btnBarcodeFieldList_Click);
            // 
            // btnClose1
            // 
            resources.ApplyResources(this.btnClose1, "btnClose1");
            this.btnClose1.FlatAppearance.BorderSize = 0;
            this.btnClose1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose1.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose1.Name = "btnClose1";
            this.btnClose1.UseVisualStyleBackColor = true;
            this.btnClose1.Click += new System.EventHandler(this.btnClose1_Click);
            this.btnClose1.MouseEnter += new System.EventHandler(this.btnClose1_MouseEnter);
            this.btnClose1.MouseLeave += new System.EventHandler(this.btnClose1_MouseLeave);
            // 
            // atGroupBox1
            // 
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.cmbTransaction);
            this.atGroupBox1.Controls.Add(this.lblTransactionType);
            resources.ApplyResources(this.atGroupBox1, "atGroupBox1");
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.TabStop = false;
            // 
            // grpMain
            // 
            this.grpMain.BackColor = System.Drawing.Color.Transparent;
            this.grpMain.Controls.Add(this.btnInternalDesigner);
            this.grpMain.Controls.Add(this.lblPrinterCap);
            this.grpMain.Controls.Add(this.btnPrinter);
            this.grpMain.Controls.Add(this.btnBrowse);
            this.grpMain.Controls.Add(this.lblPrinter);
            this.grpMain.Controls.Add(this.lblPrnfilecap);
            this.grpMain.Controls.Add(this.btnBarcodeFieldList);
            this.grpMain.Controls.Add(this.lblPrnFile);
            resources.ApplyResources(this.grpMain, "grpMain");
            this.grpMain.Name = "grpMain";
            this.grpMain.TabStop = false;
            // 
            // BarcodeDesignerView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.grpMain);
            this.Controls.Add(this.atGroupBox1);
            this.Controls.Add(this.atLabel5);
            this.Controls.Add(this.grpDesignType);
            this.Controls.Add(this.btnClose1);
            this.Controls.Add(this.pnlFooter);
            this.Name = "BarcodeDesignerView";
            this.Load += new System.EventHandler(this.BarcodeDesignerView_Load);
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errPvdr)).EndInit();
            this.grpDesignType.ResumeLayout(false);
            this.grpDesignType.PerformLayout();
            this.atGroupBox1.ResumeLayout(false);
            this.atGroupBox1.PerformLayout();
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblPrnfilecap;
        private atACCFramework.UserControls.atLabel lblPrinterCap;
        private atACCFramework.UserControls.atLabel lblTransactionType;
        private System.Windows.Forms.Panel pnlFooter;
        private atACCFramework.UserControls.atLabel lblPrinter;
        private System.Windows.Forms.ErrorProvider errPvdr;
        private atACCFramework.UserControls.atLabel atLabel5;
        private System.Windows.Forms.Button btnClose1;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atButton btnClose;
        private atACCFramework.UserControls.atButton btnBarcodeFieldList;
        private atACCFramework.UserControls.ComboBoxExt cmbTransaction;
        private atACCFramework.UserControls.atButton btnBrowse;
        private atACCFramework.UserControls.atButton btnPrinter;
        private atACCFramework.UserControls.atLabel lblPrnFile;
        private atACCFramework.UserControls.atGroupBox grpDesignType;
        private atACCFramework.UserControls.atRadioButton radInternal;
        private atACCFramework.UserControls.atRadioButton radExternal;
        private atACCFramework.UserControls.atButton btnInternalDesigner;
        private atACCFramework.UserControls.atGroupBox atGroupBox1;
        private atACCFramework.UserControls.atGroupBox grpMain;
    }
}