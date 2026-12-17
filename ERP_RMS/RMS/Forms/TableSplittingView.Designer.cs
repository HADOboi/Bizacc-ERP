
namespace RMS.Forms
{
    partial class TableSplittingView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TableSplittingView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCloseAdnlDisc = new System.Windows.Forms.Button();
            this.skyPanel2 = new RMS.Controls.SkyPanel();
            this.dgItems = new System.Windows.Forms.DataGridView();
            this.colslno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colpcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colpname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFreeQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.btnCustomer = new System.Windows.Forms.Button();
            this.lblsourcetable = new System.Windows.Forms.Label();
            this.btnTable = new System.Windows.Forms.Button();
            this.lblperc = new System.Windows.Forms.Label();
            this.lbldesttable = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblhead = new RMS.Controls.SkyLabel();
            this.panel1.SuspendLayout();
            this.skyPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).BeginInit();
            this.skyPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.panel1.Controls.Add(this.btnCancel);
            this.panel1.Controls.Add(this.btnOK);
            this.panel1.Name = "panel1";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCloseAdnlDisc
            // 
            resources.ApplyResources(this.btnCloseAdnlDisc, "btnCloseAdnlDisc");
            this.btnCloseAdnlDisc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.btnCloseAdnlDisc.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnCloseAdnlDisc.FlatAppearance.BorderSize = 0;
            this.btnCloseAdnlDisc.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnCloseAdnlDisc.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnCloseAdnlDisc.ForeColor = System.Drawing.Color.Red;
            this.btnCloseAdnlDisc.Name = "btnCloseAdnlDisc";
            this.btnCloseAdnlDisc.TabStop = false;
            this.btnCloseAdnlDisc.UseVisualStyleBackColor = false;
            this.btnCloseAdnlDisc.Click += new System.EventHandler(this.btnCloseAdnlDisc_Click);
            // 
            // skyPanel2
            // 
            resources.ApplyResources(this.skyPanel2, "skyPanel2");
            this.skyPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel2.Controls.Add(this.dgItems);
            this.skyPanel2.Name = "skyPanel2";
            // 
            // dgItems
            // 
            resources.ApplyResources(this.dgItems, "dgItems");
            this.dgItems.AllowUserToAddRows = false;
            this.dgItems.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgItems.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgItems.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgItems.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgItems.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colslno,
            this.colpcode,
            this.colpname,
            this.colQty,
            this.colUnit,
            this.colFreeQty,
            this.colRate,
            this.colNetAmount,
            this.colselect});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Open Sans", 9F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgItems.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgItems.GridColor = System.Drawing.SystemColors.Control;
            this.dgItems.Name = "dgItems";
            this.dgItems.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgItems.RowHeadersVisible = false;
            this.dgItems.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgItems.RowTemplate.Height = 35;
            // 
            // colslno
            // 
            this.colslno.DataPropertyName = "SlNo";
            this.colslno.FillWeight = 30.18542F;
            resources.ApplyResources(this.colslno, "colslno");
            this.colslno.Name = "colslno";
            this.colslno.ReadOnly = true;
            // 
            // colpcode
            // 
            this.colpcode.DataPropertyName = "ProductCode";
            resources.ApplyResources(this.colpcode, "colpcode");
            this.colpcode.Name = "colpcode";
            this.colpcode.ReadOnly = true;
            // 
            // colpname
            // 
            this.colpname.DataPropertyName = "ProductName";
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colpname.DefaultCellStyle = dataGridViewCellStyle3;
            this.colpname.FillWeight = 174.3004F;
            resources.ApplyResources(this.colpname, "colpname");
            this.colpname.Name = "colpname";
            this.colpname.ReadOnly = true;
            // 
            // colQty
            // 
            this.colQty.DataPropertyName = "Qty";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colQty.DefaultCellStyle = dataGridViewCellStyle4;
            this.colQty.FillWeight = 71.59125F;
            resources.ApplyResources(this.colQty, "colQty");
            this.colQty.Name = "colQty";
            this.colQty.ReadOnly = true;
            // 
            // colUnit
            // 
            this.colUnit.DataPropertyName = "UnitName";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colUnit.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.colUnit, "colUnit");
            this.colUnit.Name = "colUnit";
            this.colUnit.ReadOnly = true;
            // 
            // colFreeQty
            // 
            this.colFreeQty.DataPropertyName = "FreeQty";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colFreeQty.DefaultCellStyle = dataGridViewCellStyle6;
            resources.ApplyResources(this.colFreeQty, "colFreeQty");
            this.colFreeQty.Name = "colFreeQty";
            this.colFreeQty.ReadOnly = true;
            // 
            // colRate
            // 
            this.colRate.DataPropertyName = "Rate";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colRate.DefaultCellStyle = dataGridViewCellStyle7;
            this.colRate.FillWeight = 97.0194F;
            resources.ApplyResources(this.colRate, "colRate");
            this.colRate.Name = "colRate";
            this.colRate.ReadOnly = true;
            // 
            // colNetAmount
            // 
            this.colNetAmount.DataPropertyName = "NetAmount";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colNetAmount.DefaultCellStyle = dataGridViewCellStyle8;
            this.colNetAmount.FillWeight = 126.9036F;
            resources.ApplyResources(this.colNetAmount, "colNetAmount");
            this.colNetAmount.Name = "colNetAmount";
            this.colNetAmount.ReadOnly = true;
            // 
            // colselect
            // 
            this.colselect.DataPropertyName = "Select";
            resources.ApplyResources(this.colselect, "colselect");
            this.colselect.Name = "colselect";
            // 
            // skyPanel1
            // 
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.BackColor = System.Drawing.Color.White;
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.btnCustomer);
            this.skyPanel1.Controls.Add(this.lblsourcetable);
            this.skyPanel1.Controls.Add(this.btnTable);
            this.skyPanel1.Controls.Add(this.lblperc);
            this.skyPanel1.Controls.Add(this.lbldesttable);
            this.skyPanel1.Controls.Add(this.label1);
            this.skyPanel1.Name = "skyPanel1";
            // 
            // btnCustomer
            // 
            resources.ApplyResources(this.btnCustomer, "btnCustomer");
            this.btnCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnCustomer.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnCustomer.FlatAppearance.BorderSize = 0;
            this.btnCustomer.ForeColor = System.Drawing.Color.White;
            this.btnCustomer.Name = "btnCustomer";
            this.btnCustomer.UseVisualStyleBackColor = false;
            this.btnCustomer.Click += new System.EventHandler(this.btnCustomer_Click);
            // 
            // lblsourcetable
            // 
            resources.ApplyResources(this.lblsourcetable, "lblsourcetable");
            this.lblsourcetable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblsourcetable.ForeColor = System.Drawing.Color.Black;
            this.lblsourcetable.Name = "lblsourcetable";
            // 
            // btnTable
            // 
            resources.ApplyResources(this.btnTable, "btnTable");
            this.btnTable.BackColor = System.Drawing.Color.Transparent;
            this.btnTable.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnTable.FlatAppearance.BorderSize = 0;
            this.btnTable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnTable.Name = "btnTable";
            this.btnTable.UseVisualStyleBackColor = false;
            this.btnTable.Click += new System.EventHandler(this.btnTable_Click);
            // 
            // lblperc
            // 
            resources.ApplyResources(this.lblperc, "lblperc");
            this.lblperc.ForeColor = System.Drawing.Color.Black;
            this.lblperc.Name = "lblperc";
            // 
            // lbldesttable
            // 
            resources.ApplyResources(this.lbldesttable, "lbldesttable");
            this.lbldesttable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbldesttable.ForeColor = System.Drawing.Color.Black;
            this.lbldesttable.Name = "lbldesttable";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // lblhead
            // 
            resources.ApplyResources(this.lblhead, "lblhead");
            this.lblhead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblhead.ForeColor = System.Drawing.Color.White;
            this.lblhead.Name = "lblhead";
            // 
            // TableSplittingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.skyPanel2);
            this.Controls.Add(this.btnCloseAdnlDisc);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.skyPanel1);
            this.Controls.Add(this.lblhead);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "TableSplittingView";
            this.panel1.ResumeLayout(false);
            this.skyPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).EndInit();
            this.skyPanel1.ResumeLayout(false);
            this.skyPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.SkyLabel lblhead;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblperc;
        private System.Windows.Forms.Label lblsourcetable;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbldesttable;
        private System.Windows.Forms.Button btnTable;
        public System.Windows.Forms.Button btnCloseAdnlDisc;
        private Controls.SkyPanel skyPanel1;
        private Controls.SkyPanel skyPanel2;
        public System.Windows.Forms.Button btnCustomer;
        private System.Windows.Forms.DataGridView dgItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colslno;
        private System.Windows.Forms.DataGridViewTextBoxColumn colpcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colpname;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFreeQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetAmount;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colselect;
    }
}