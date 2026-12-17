namespace atACC.ADM.Tools
{
	partial class LanguageEditorView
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
			if(disposing && (components != null))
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LanguageEditorView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cbForms = new atACCFramework.UserControls.ComboBoxExt();
            this.cbLanguage = new atACCFramework.UserControls.ComboBoxExt();
            this.lblLanguage = new atACCFramework.UserControls.atLabel();
            this.dgvLanguageStrings = new atACCFramework.UserControls.atGridView();
            this.atGroupBox1 = new atACCFramework.UserControls.atGroupBox();
            this.rdoWindow = new atACCFramework.UserControls.atRadioButton();
            this.rdoGeneral = new atACCFramework.UserControls.atRadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLanguageStrings)).BeginInit();
            this.atGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbForms
            // 
            resources.ApplyResources(this.cbForms, "cbForms");
            this.cbForms.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbForms.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbForms.DropDownHeight = 300;
            this.cbForms.FormattingEnabled = true;
            this.cbForms.Name = "cbForms";
            // 
            // cbLanguage
            // 
            resources.ApplyResources(this.cbLanguage, "cbLanguage");
            this.cbLanguage.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbLanguage.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbLanguage.DropDownHeight = 300;
            this.cbLanguage.FormattingEnabled = true;
            this.cbLanguage.Name = "cbLanguage";
            // 
            // lblLanguage
            // 
            resources.ApplyResources(this.lblLanguage, "lblLanguage");
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.RequiredField = false;
            // 
            // dgvLanguageStrings
            // 
            resources.ApplyResources(this.dgvLanguageStrings, "dgvLanguageStrings");
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvLanguageStrings.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLanguageStrings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLanguageStrings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvLanguageStrings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLanguageStrings.EnableHeadersVisualStyles = false;
            this.dgvLanguageStrings.EnterKeyNavigation = false;
            this.dgvLanguageStrings.LastKey = System.Windows.Forms.Keys.None;
            this.dgvLanguageStrings.Name = "dgvLanguageStrings";
            // 
            // atGroupBox1
            // 
            resources.ApplyResources(this.atGroupBox1, "atGroupBox1");
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.rdoWindow);
            this.atGroupBox1.Controls.Add(this.rdoGeneral);
            this.atGroupBox1.Controls.Add(this.cbLanguage);
            this.atGroupBox1.Controls.Add(this.lblLanguage);
            this.atGroupBox1.Controls.Add(this.cbForms);
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.TabStop = false;
            // 
            // rdoWindow
            // 
            resources.ApplyResources(this.rdoWindow, "rdoWindow");
            this.rdoWindow.Name = "rdoWindow";
            this.rdoWindow.UseVisualStyleBackColor = true;
            this.rdoWindow.CheckedChanged += new System.EventHandler(this.rdoWindow_CheckedChanged);
            // 
            // rdoGeneral
            // 
            resources.ApplyResources(this.rdoGeneral, "rdoGeneral");
            this.rdoGeneral.Checked = true;
            this.rdoGeneral.Name = "rdoGeneral";
            this.rdoGeneral.TabStop = true;
            this.rdoGeneral.UseVisualStyleBackColor = true;
            this.rdoGeneral.CheckedChanged += new System.EventHandler(this.rdoGeneral_CheckedChanged);
            // 
            // LanguageEditorView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.atGroupBox1);
            this.Controls.Add(this.dgvLanguageStrings);
            this.Name = "LanguageEditorView";
            this.Load += new System.EventHandler(this.LanguageEditorView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLanguageStrings)).EndInit();
            this.atGroupBox1.ResumeLayout(false);
            this.atGroupBox1.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

		private atACCFramework.UserControls.ComboBoxExt cbForms;
		private atACCFramework.UserControls.ComboBoxExt cbLanguage;
		private atACCFramework.UserControls.atLabel lblLanguage;
		private atACCFramework.UserControls.atGridView dgvLanguageStrings;
		private atACCFramework.UserControls.atGroupBox atGroupBox1;
		private atACCFramework.UserControls.atRadioButton rdoWindow;
		private atACCFramework.UserControls.atRadioButton rdoGeneral;
	}
}