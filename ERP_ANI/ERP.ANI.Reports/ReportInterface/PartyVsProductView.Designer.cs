namespace atACC.ANI.Reports
{
    partial class PartyVsProductView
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
            this.pnlHead = new atACCFramework.UserControls.atPanel();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBy = new atACCFramework.UserControls.atPanel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.rbtGroupwise = new atACCFramework.UserControls.atRadioButton();
            this.rbtProductwise = new atACCFramework.UserControls.atRadioButton();
            this.atGroupBox2 = new atACCFramework.UserControls.atGroupBox();
            this.cmbPartyGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.textBoxExt2 = new atACCFramework.UserControls.TextBoxExt();
            this.radProduct = new atACCFramework.UserControls.atRadioButton();
            this.radProductGroup = new atACCFramework.UserControls.atRadioButton();
            this.radAllProduct = new atACCFramework.UserControls.atRadioButton();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.atGroupBox1 = new atACCFramework.UserControls.atGroupBox();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.radPartyGroup = new atACCFramework.UserControls.atRadioButton();
            this.radAllParty = new atACCFramework.UserControls.atRadioButton();
            this.radParty = new atACCFramework.UserControls.atRadioButton();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHead.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBy.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.atGroupBox2.SuspendLayout();
            this.atGroupBox1.SuspendLayout();
            this.atPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHead
            // 
            this.pnlHead.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHead.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHead.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHead.Controls.Add(this.lblHeading);
            this.pnlHead.Location = new System.Drawing.Point(1, 1);
            this.pnlHead.Name = "pnlHead";
            this.pnlHead.Size = new System.Drawing.Size(763, 35);
            this.pnlHead.TabIndex = 4;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblHeading.Location = new System.Drawing.Point(6, 6);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            this.lblHeading.Size = new System.Drawing.Size(143, 20);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Party Vs Product";
            // 
            // pnlOptionalBar
            // 
            this.pnlOptionalBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBy);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.pnlOptionalBar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.pnlOptionalBar.Location = new System.Drawing.Point(1, 35);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Size = new System.Drawing.Size(131, 212);
            this.pnlOptionalBar.TabIndex = 12;
            // 
            // pnlSearchBy
            // 
            this.pnlSearchBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSearchBy.Controls.Add(this.lblSearchBy);
            this.pnlSearchBy.Location = new System.Drawing.Point(-1, -1);
            this.pnlSearchBy.Name = "pnlSearchBy";
            this.pnlSearchBy.Size = new System.Drawing.Size(131, 28);
            this.pnlSearchBy.TabIndex = 0;
            // 
            // lblSearchBy
            // 
            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblSearchBy.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSearchBy.Location = new System.Drawing.Point(9, 5);
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            this.lblSearchBy.Size = new System.Drawing.Size(99, 15);
            this.lblSearchBy.TabIndex = 0;
            this.lblSearchBy.Text = "Report Format";
            // 
            // pnlSearchBylist
            // 
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSearchBylist.Controls.Add(this.rbtGroupwise);
            this.pnlSearchBylist.Controls.Add(this.rbtProductwise);
            this.pnlSearchBylist.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.pnlSearchBylist.Location = new System.Drawing.Point(-1, 26);
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            this.pnlSearchBylist.Size = new System.Drawing.Size(131, 68);
            this.pnlSearchBylist.TabIndex = 1;
            // 
            // rbtGroupwise
            // 
            this.rbtGroupwise.AutoSize = true;
            this.rbtGroupwise.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rbtGroupwise.Location = new System.Drawing.Point(10, 34);
            this.rbtGroupwise.Name = "rbtGroupwise";
            this.rbtGroupwise.Size = new System.Drawing.Size(71, 19);
            this.rbtGroupwise.TabIndex = 1;
            this.rbtGroupwise.Text = "Detailed";
            this.rbtGroupwise.UseVisualStyleBackColor = true;
            // 
            // rbtProductwise
            // 
            this.rbtProductwise.AutoSize = true;
            this.rbtProductwise.Checked = true;
            this.rbtProductwise.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rbtProductwise.Location = new System.Drawing.Point(10, 9);
            this.rbtProductwise.Name = "rbtProductwise";
            this.rbtProductwise.Size = new System.Drawing.Size(96, 19);
            this.rbtProductwise.TabIndex = 0;
            this.rbtProductwise.TabStop = true;
            this.rbtProductwise.Text = "Summarised";
            this.rbtProductwise.UseVisualStyleBackColor = true;
            // 
            // atGroupBox2
            // 
            this.atGroupBox2.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox2.Controls.Add(this.cmbPartyGroup);
            this.atGroupBox2.Controls.Add(this.textBoxExt2);
            this.atGroupBox2.Controls.Add(this.radProduct);
            this.atGroupBox2.Controls.Add(this.radProductGroup);
            this.atGroupBox2.Controls.Add(this.radAllProduct);
            this.atGroupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.atGroupBox2.Location = new System.Drawing.Point(310, 1);
            this.atGroupBox2.Name = "atGroupBox2";
            this.atGroupBox2.Size = new System.Drawing.Size(315, 124);
            this.atGroupBox2.TabIndex = 14;
            this.atGroupBox2.TabStop = false;
            this.atGroupBox2.Text = "Product/Product Group";
            // 
            // cmbPartyGroup
            // 
            this.cmbPartyGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPartyGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPartyGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPartyGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPartyGroup.FormattingEnabled = true;
            this.cmbPartyGroup.Location = new System.Drawing.Point(86, 59);
            this.cmbPartyGroup.Name = "cmbPartyGroup";
            this.cmbPartyGroup.Size = new System.Drawing.Size(220, 23);
            this.cmbPartyGroup.TabIndex = 21;
            // 
            // textBoxExt2
            // 
            this.textBoxExt2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxExt2.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxExt2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxExt2.Format = null;
            this.textBoxExt2.isAllowNegative = false;
            this.textBoxExt2.isAllowSpecialChar = false;
            this.textBoxExt2.isNumeric = false;
            this.textBoxExt2.isTouchable = false;
            this.textBoxExt2.Location = new System.Drawing.Point(86, 32);
            this.textBoxExt2.Name = "textBoxExt2";
            this.textBoxExt2.Size = new System.Drawing.Size(220, 21);
            this.textBoxExt2.TabIndex = 21;
            this.textBoxExt2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // radProduct
            // 
            this.radProduct.AutoSize = true;
            this.radProduct.Checked = true;
            this.radProduct.Location = new System.Drawing.Point(13, 32);
            this.radProduct.Name = "radProduct";
            this.radProduct.Size = new System.Drawing.Size(67, 19);
            this.radProduct.TabIndex = 17;
            this.radProduct.TabStop = true;
            this.radProduct.Text = "Product";
            this.radProduct.UseVisualStyleBackColor = true;
            // 
            // radProductGroup
            // 
            this.radProductGroup.AutoSize = true;
            this.radProductGroup.Location = new System.Drawing.Point(13, 61);
            this.radProductGroup.Name = "radProductGroup";
            this.radProductGroup.Size = new System.Drawing.Size(59, 19);
            this.radProductGroup.TabIndex = 16;
            this.radProductGroup.Text = "Group";
            this.radProductGroup.UseVisualStyleBackColor = true;
            // 
            // radAllProduct
            // 
            this.radAllProduct.AutoSize = true;
            this.radAllProduct.Location = new System.Drawing.Point(13, 90);
            this.radAllProduct.Name = "radAllProduct";
            this.radAllProduct.Size = new System.Drawing.Size(38, 19);
            this.radAllProduct.TabIndex = 18;
            this.radAllProduct.Text = "All";
            this.radAllProduct.UseVisualStyleBackColor = true;
            // 
            // ucrDatePicker
            // 
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            this.ucrDatePicker.Location = new System.Drawing.Point(99, 127);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.Size = new System.Drawing.Size(419, 76);
            this.ucrDatePicker.TabIndex = 8;
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            // 
            // atGroupBox1
            // 
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.cmbProductGroup);
            this.atGroupBox1.Controls.Add(this.radPartyGroup);
            this.atGroupBox1.Controls.Add(this.radAllParty);
            this.atGroupBox1.Controls.Add(this.radParty);
            this.atGroupBox1.Controls.Add(this.txtProductName);
            this.atGroupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.atGroupBox1.Location = new System.Drawing.Point(3, 1);
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.Size = new System.Drawing.Size(303, 124);
            this.atGroupBox1.TabIndex = 13;
            this.atGroupBox1.TabStop = false;
            this.atGroupBox1.Text = "Party/Party Group";
            // 
            // cmbProductGroup
            // 
            this.cmbProductGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProductGroup.FormattingEnabled = true;
            this.cmbProductGroup.Location = new System.Drawing.Point(77, 59);
            this.cmbProductGroup.Name = "cmbProductGroup";
            this.cmbProductGroup.Size = new System.Drawing.Size(220, 23);
            this.cmbProductGroup.TabIndex = 15;
            // 
            // radPartyGroup
            // 
            this.radPartyGroup.AutoSize = true;
            this.radPartyGroup.Location = new System.Drawing.Point(12, 60);
            this.radPartyGroup.Name = "radPartyGroup";
            this.radPartyGroup.Size = new System.Drawing.Size(59, 19);
            this.radPartyGroup.TabIndex = 20;
            this.radPartyGroup.Text = "Group";
            this.radPartyGroup.UseVisualStyleBackColor = true;
            // 
            // radAllParty
            // 
            this.radAllParty.AutoSize = true;
            this.radAllParty.Location = new System.Drawing.Point(12, 89);
            this.radAllParty.Name = "radAllParty";
            this.radAllParty.Size = new System.Drawing.Size(38, 19);
            this.radAllParty.TabIndex = 19;
            this.radAllParty.Text = "All";
            this.radAllParty.UseVisualStyleBackColor = true;
            // 
            // radParty
            // 
            this.radParty.AutoSize = true;
            this.radParty.Checked = true;
            this.radParty.Location = new System.Drawing.Point(11, 31);
            this.radParty.Name = "radParty";
            this.radParty.Size = new System.Drawing.Size(52, 19);
            this.radParty.TabIndex = 15;
            this.radParty.TabStop = true;
            this.radParty.Text = "Party";
            this.radParty.UseVisualStyleBackColor = true;
            // 
            // txtProductName
            // 
            this.txtProductName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductName.Format = null;
            this.txtProductName.isAllowNegative = false;
            this.txtProductName.isAllowSpecialChar = false;
            this.txtProductName.isNumeric = false;
            this.txtProductName.isTouchable = false;
            this.txtProductName.Location = new System.Drawing.Point(77, 31);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(220, 21);
            this.txtProductName.TabIndex = 13;
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atPanel1
            // 
            this.atPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.atPanel1.Controls.Add(this.atGroupBox2);
            this.atPanel1.Controls.Add(this.atGroupBox1);
            this.atPanel1.Controls.Add(this.ucrDatePicker);
            this.atPanel1.Location = new System.Drawing.Point(134, 38);
            this.atPanel1.Name = "atPanel1";
            this.atPanel1.Size = new System.Drawing.Size(630, 209);
            this.atPanel1.TabIndex = 21;
            // 
            // PartyVsProductView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(767, 302);
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlHead);
            this.Controls.Add(this.atPanel1);
            this.Name = "PartyVsProductView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultLocation;
            this.Text = "PartyVsProductView";
            this.Controls.SetChildIndex(this.atPanel1, 0);
            this.Controls.SetChildIndex(this.pnlHead, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHead.ResumeLayout(false);
            this.pnlHead.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBy.ResumeLayout(false);
            this.pnlSearchBy.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.atGroupBox2.ResumeLayout(false);
            this.atGroupBox2.PerformLayout();
            this.atGroupBox1.ResumeLayout(false);
            this.atGroupBox1.PerformLayout();
            this.atPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlHead;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBy;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atRadioButton rbtGroupwise;
        private atACCFramework.UserControls.atRadioButton rbtProductwise;
        private atACCFramework.UserControls.atGroupBox atGroupBox2;
        private atACCFramework.UserControls.TextBoxExt textBoxExt2;
        private atACCFramework.UserControls.atRadioButton radProduct;
        private atACCFramework.UserControls.atRadioButton radProductGroup;
        private atACCFramework.UserControls.atRadioButton radAllProduct;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atGroupBox atGroupBox1;
        private atACCFramework.UserControls.atRadioButton radPartyGroup;
        private atACCFramework.UserControls.atRadioButton radAllParty;
        private atACCFramework.UserControls.atRadioButton radParty;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.ComboBoxExt cmbPartyGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbProductGroup;
    }
}