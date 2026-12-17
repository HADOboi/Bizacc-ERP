namespace atACC.ANI.Transactions.SubForms
{
    partial class PurchaseReturnAdjustmentView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PurchaseReturnAdjustmentView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.dgAdjustment = new atACCFramework.UserControls.atGridView();
            this.col_AddorLess = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Account = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.lbltotal = new atACCFramework.UserControls.atNumericLabel();
            this.lbltot = new atACCFramework.UserControls.atLabel();
            this.bindAdjustment = new System.Windows.Forms.BindingSource(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.atPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgAdjustment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindAdjustment)).BeginInit();
            this.SuspendLayout();
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.btnCancel);
            this.atPanel1.Controls.Add(this.btnOK);
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.Name = "atPanel1";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // dgAdjustment
            // 
            this.dgAdjustment.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgAdjustment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgAdjustment, "dgAdjustment");
            this.dgAdjustment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgAdjustment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgAdjustment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgAdjustment.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_AddorLess,
            this.col_Account,
            this.col_Value});
            this.dgAdjustment.EnableHeadersVisualStyles = false;
            this.dgAdjustment.EnterKeyNavigation = false;
            this.dgAdjustment.LastKey = System.Windows.Forms.Keys.None;
            this.dgAdjustment.Name = "dgAdjustment";
            this.dgAdjustment.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgAdjustment_CellEndEdit);
            this.dgAdjustment.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgAdjustment_CellValidating);
            this.dgAdjustment.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgAdjustment_DataError);
            this.dgAdjustment.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgAdjustment_RowsRemoved);
            // 
            // col_AddorLess
            // 
            this.col_AddorLess.DataPropertyName = "FK_MVAddorLess";
            this.col_AddorLess.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_AddorLess.FillWeight = 38.07107F;
            this.col_AddorLess.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_AddorLess, "col_AddorLess");
            this.col_AddorLess.Name = "col_AddorLess";
            // 
            // col_Account
            // 
            this.col_Account.DataPropertyName = "FK_AccountID";
            this.col_Account.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_Account.FillWeight = 197.1109F;
            this.col_Account.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_Account, "col_Account");
            this.col_Account.Name = "col_Account";
            // 
            // col_Value
            // 
            this.col_Value.DataPropertyName = "Value";
            this.col_Value.FillWeight = 64.81799F;
            resources.ApplyResources(this.col_Value, "col_Value");
            this.col_Value.Name = "col_Value";
            this.col_Value.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Value.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // lbltotal
            // 
            this.lbltotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbltotal, "lbltotal");
            this.lbltotal.ForeColor = System.Drawing.Color.Black;
            this.lbltotal.Format = "N2";
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.RequiredField = false;
            this.lbltotal.UseCompatibleTextRendering = true;
            this.lbltotal.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lbltot
            // 
            resources.ApplyResources(this.lbltot, "lbltot");
            this.lbltot.Name = "lbltot";
            this.lbltot.RequiredField = false;
            // 
            // bindAdjustment
            // 
            this.bindAdjustment.AddingNew += new System.ComponentModel.AddingNewEventHandler(this.bindAdjustment_AddingNew);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // PurchaseReturnAdjustmentView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.atLabel5);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.lbltot);
            this.Controls.Add(this.dgAdjustment);
            this.Controls.Add(this.atPanel1);
            this.KeyPreview = true;
            this.Name = "PurchaseReturnAdjustmentView";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PurchaseReturnAdjustmentView_FormClosing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PurchaseReturnAdjustmentView_KeyDown);
            this.atPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgAdjustment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindAdjustment)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atGridView dgAdjustment;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.atNumericLabel lbltotal;
        private atACCFramework.UserControls.atLabel lbltot;
        private System.Windows.Forms.BindingSource bindAdjustment;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_AddorLess;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Account;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Value;
        private System.Windows.Forms.Button btnClose;
    }
}