namespace atACC.Production.SubForms
{
    partial class SelectSerialNoView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SelectSerialNoView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.lblproductName = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.txtserialno1 = new atACCFramework.UserControls.TextBoxExt();
            this.txtserialno2 = new atACCFramework.UserControls.TextBoxExt();
            this.lblserialCap2 = new atACCFramework.UserControls.atLabel();
            this.btnadd = new atACCFramework.UserControls.atButton();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.pnlfooter = new atACCFramework.UserControls.atPanel();
            this.dgdetails = new atACCFramework.UserControls.atGridView();
            this.colserialNo1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSerialNo2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.lblqty = new atACCFramework.UserControls.atLabel();
            this.bindgrid = new System.Windows.Forms.BindingSource(this.components);
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnimport = new atACCFramework.UserControls.atButton();
            this.pbar = new System.Windows.Forms.ProgressBar();
            this.lstimenos1 = new System.Windows.Forms.ListBox();
            this.lstimenos2 = new System.Windows.Forms.ListBox();
            this.pnlfooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgdetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindgrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // lblHead
            // 
            resources.ApplyResources(this.lblHead, "lblHead");
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // lblproductName
            // 
            resources.ApplyResources(this.lblproductName, "lblproductName");
            this.lblproductName.Name = "lblproductName";
            this.lblproductName.RequiredField = false;
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // txtserialno1
            // 
            resources.ApplyResources(this.txtserialno1, "txtserialno1");
            this.txtserialno1.BackColor = System.Drawing.SystemColors.Window;
            this.txtserialno1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtserialno1.Format = null;
            this.txtserialno1.isAllowNegative = false;
            this.txtserialno1.isAllowSpecialChar = false;
            this.txtserialno1.isNumbersOnly = false;
            this.txtserialno1.isNumeric = false;
            this.txtserialno1.isTouchable = false;
            this.txtserialno1.Name = "txtserialno1";
            this.txtserialno1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtserialno1.TextChanged += new System.EventHandler(this.txtserialno1_TextChanged);
            this.txtserialno1.Enter += new System.EventHandler(this.txtserialno1_Enter);
            this.txtserialno1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtserialno1_KeyDown);
            this.txtserialno1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtserialno1_KeyUp);
            this.txtserialno1.Leave += new System.EventHandler(this.txtserialno1_Leave);
            this.txtserialno1.Validating += new System.ComponentModel.CancelEventHandler(this.txtserialno1_Validating);
            // 
            // txtserialno2
            // 
            resources.ApplyResources(this.txtserialno2, "txtserialno2");
            this.txtserialno2.BackColor = System.Drawing.SystemColors.Window;
            this.txtserialno2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtserialno2.Format = null;
            this.txtserialno2.isAllowNegative = false;
            this.txtserialno2.isAllowSpecialChar = false;
            this.txtserialno2.isNumbersOnly = false;
            this.txtserialno2.isNumeric = false;
            this.txtserialno2.isTouchable = false;
            this.txtserialno2.Name = "txtserialno2";
            this.txtserialno2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtserialno2.TextChanged += new System.EventHandler(this.txtserialno2_TextChanged);
            this.txtserialno2.Enter += new System.EventHandler(this.txtserialno2_Enter);
            this.txtserialno2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtserialno2_KeyDown);
            this.txtserialno2.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtserialno2_KeyUp);
            this.txtserialno2.Leave += new System.EventHandler(this.txtserialno2_Leave);
            this.txtserialno2.Validating += new System.ComponentModel.CancelEventHandler(this.txtserialno2_Validating);
            // 
            // lblserialCap2
            // 
            resources.ApplyResources(this.lblserialCap2, "lblserialCap2");
            this.lblserialCap2.Name = "lblserialCap2";
            this.lblserialCap2.RequiredField = false;
            // 
            // btnadd
            // 
            this.btnadd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnadd.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnadd, "btnadd");
            this.btnadd.ForeColor = System.Drawing.Color.White;
            this.btnadd.Name = "btnadd";
            this.btnadd.UseVisualStyleBackColor = false;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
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
            // pnlfooter
            // 
            this.pnlfooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlfooter.Controls.Add(this.btnCancel);
            this.pnlfooter.Controls.Add(this.btnOK);
            resources.ApplyResources(this.pnlfooter, "pnlfooter");
            this.pnlfooter.Name = "pnlfooter";
            // 
            // dgdetails
            // 
            this.dgdetails.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgdetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgdetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgdetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgdetails, "dgdetails");
            this.dgdetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgdetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colserialNo1,
            this.colSerialNo2});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgdetails.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgdetails.EnableHeadersVisualStyles = false;
            this.dgdetails.EnterKeyNavigation = false;
            this.dgdetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgdetails.Name = "dgdetails";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgdetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgdetails.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgdetails.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgdetails_RowsRemoved);
            // 
            // colserialNo1
            // 
            this.colserialNo1.DataPropertyName = "serialno1";
            resources.ApplyResources(this.colserialNo1, "colserialNo1");
            this.colserialNo1.Name = "colserialNo1";
            this.colserialNo1.ReadOnly = true;
            // 
            // colSerialNo2
            // 
            this.colSerialNo2.DataPropertyName = "serialno2";
            resources.ApplyResources(this.colSerialNo2, "colSerialNo2");
            this.colSerialNo2.Name = "colSerialNo2";
            this.colSerialNo2.ReadOnly = true;
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // lblqty
            // 
            resources.ApplyResources(this.lblqty, "lblqty");
            this.lblqty.Name = "lblqty";
            this.lblqty.RequiredField = false;
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            // 
            // btnimport
            // 
            this.btnimport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnimport.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnimport, "btnimport");
            this.btnimport.ForeColor = System.Drawing.Color.White;
            this.btnimport.Name = "btnimport";
            this.btnimport.UseVisualStyleBackColor = false;
            this.btnimport.Click += new System.EventHandler(this.btnimport_Click);
            // 
            // pbar
            // 
            resources.ApplyResources(this.pbar, "pbar");
            this.pbar.Name = "pbar";
            // 
            // lstimenos1
            // 
            resources.ApplyResources(this.lstimenos1, "lstimenos1");
            this.lstimenos1.FormattingEnabled = true;
            this.lstimenos1.Name = "lstimenos1";
            // 
            // lstimenos2
            // 
            resources.ApplyResources(this.lstimenos2, "lstimenos2");
            this.lstimenos2.FormattingEnabled = true;
            this.lstimenos2.Name = "lstimenos2";
            // 
            // SelectSerialNoView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lstimenos2);
            this.Controls.Add(this.lstimenos1);
            this.Controls.Add(this.pbar);
            this.Controls.Add(this.btnimport);
            this.Controls.Add(this.lblqty);
            this.Controls.Add(this.atLabel4);
            this.Controls.Add(this.dgdetails);
            this.Controls.Add(this.pnlfooter);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.txtserialno2);
            this.Controls.Add(this.lblserialCap2);
            this.Controls.Add(this.txtserialno1);
            this.Controls.Add(this.atLabel2);
            this.Controls.Add(this.lblproductName);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.lblHead);
            this.Controls.Add(this.btnClose);
            this.KeyPreview = true;
            this.Name = "SelectSerialNoView";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SelectSerialNoView_KeyDown);
            this.pnlfooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgdetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindgrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel lblHead;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atLabel lblproductName;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.TextBoxExt txtserialno1;
        private atACCFramework.UserControls.TextBoxExt txtserialno2;
        private atACCFramework.UserControls.atLabel lblserialCap2;
        private atACCFramework.UserControls.atButton btnadd;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atPanel pnlfooter;
        private atACCFramework.UserControls.atGridView dgdetails;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atLabel lblqty;
        private System.Windows.Forms.BindingSource bindgrid;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private atACCFramework.UserControls.atButton btnimport;
        private System.Windows.Forms.ProgressBar pbar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colserialNo1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSerialNo2;
        private System.Windows.Forms.ListBox lstimenos1;
        private System.Windows.Forms.ListBox lstimenos2;
    }
}