namespace atACC.UI
{
    partial class frmDashboard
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
                DashboardSingleton.Instance = null;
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDashboard));
            this.trvMenue = new System.Windows.Forms.TreeView();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.pnlCharts = new atACCFramework.UserControls.atPanel();
            this.chrtmain = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlMenuDetails = new atACCFramework.UserControls.atPanel();
            this.atLabel7 = new atACCFramework.UserControls.atLabel();
            this.cmbModule = new atACCFramework.UserControls.ComboBoxExt();
            this.lblMenuID = new atACCFramework.UserControls.atLabel();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.txtParentID = new atACCFramework.UserControls.TextBoxExt();
            this.btnRefresh = new atACCFramework.UserControls.atButton();
            this.btnClose = new atACCFramework.UserControls.atButton();
            this.chkStatus = new atACCFramework.UserControls.atCheckBox();
            this.chkIsDialog = new atACCFramework.UserControls.atCheckBox();
            this.chkisForm = new atACCFramework.UserControls.atCheckBox();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.txtClassName = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.txtAssemblyName = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.txtMenuCaption = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.btnSave = new atACCFramework.UserControls.atButton();
            this.txtDisplayPosition = new atACCFramework.UserControls.TextBoxExt();
            this.txtMenuName = new atACCFramework.UserControls.TextBoxExt();
            this.atPanel4 = new atACCFramework.UserControls.atPanel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lstAllmenus = new System.Windows.Forms.ListBox();
            this.atPanel2 = new atACCFramework.UserControls.atPanel();
            this.pnlFavourite = new atACCFramework.UserControls.TouchableFlowLayoutPanel(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.picBox = new System.Windows.Forms.PictureBox();
            this.bndAllmenus = new System.Windows.Forms.BindingSource(this.components);
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.imageList = new System.Windows.Forms.ImageList(this.components);
            this.tooltips = new System.Windows.Forms.ToolTip(this.components);
            this.picLogin = new System.Windows.Forms.PictureBox();
            this.lnkEmployeeName = new System.Windows.Forms.LinkLabel();
            this.picCompanyLogo = new System.Windows.Forms.PictureBox();
            this.atPanel1.SuspendLayout();
            this.pnlCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chrtmain)).BeginInit();
            this.pnlMenuDetails.SuspendLayout();
            this.atPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.atPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bndAllmenus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCompanyLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // trvMenue
            // 
            this.trvMenue.BackColor = System.Drawing.Color.White;
            this.trvMenue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.trvMenue.Dock = System.Windows.Forms.DockStyle.Left;
            this.trvMenue.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.trvMenue.Location = new System.Drawing.Point(0, 0);
            this.trvMenue.Margin = new System.Windows.Forms.Padding(2);
            this.trvMenue.Name = "trvMenue";
            this.trvMenue.Size = new System.Drawing.Size(289, 581);
            this.trvMenue.TabIndex = 0;
            this.trvMenue.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.trvMenue_AfterSelect);
            this.trvMenue.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.trvMenue_NodeMouseClick);
            this.trvMenue.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.trvMenue_NodeMouseDoubleClick);
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.pnlCharts);
            this.atPanel1.Controls.Add(this.pnlMenuDetails);
            this.atPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.atPanel1.Location = new System.Drawing.Point(289, 107);
            this.atPanel1.Name = "atPanel1";
            this.atPanel1.Size = new System.Drawing.Size(780, 219);
            this.atPanel1.TabIndex = 5;
            // 
            // pnlCharts
            // 
            this.pnlCharts.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCharts.Controls.Add(this.chrtmain);
            this.pnlCharts.Location = new System.Drawing.Point(5, 6);
            this.pnlCharts.Name = "pnlCharts";
            this.pnlCharts.Size = new System.Drawing.Size(418, 208);
            this.pnlCharts.TabIndex = 1;
            // 
            // chrtmain
            // 
            chartArea1.Name = "ChartArea1";
            this.chrtmain.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chrtmain.Legends.Add(legend1);
            this.chrtmain.Location = new System.Drawing.Point(9, 8);
            this.chrtmain.Name = "chrtmain";
            series1.BorderColor = System.Drawing.Color.Transparent;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chrtmain.Series.Add(series1);
            this.chrtmain.Size = new System.Drawing.Size(360, 192);
            this.chrtmain.TabIndex = 0;
            this.chrtmain.Text = "chart1";
            // 
            // pnlMenuDetails
            // 
            this.pnlMenuDetails.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMenuDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMenuDetails.Controls.Add(this.atLabel7);
            this.pnlMenuDetails.Controls.Add(this.cmbModule);
            this.pnlMenuDetails.Controls.Add(this.lblMenuID);
            this.pnlMenuDetails.Controls.Add(this.atLabel6);
            this.pnlMenuDetails.Controls.Add(this.txtParentID);
            this.pnlMenuDetails.Controls.Add(this.btnRefresh);
            this.pnlMenuDetails.Controls.Add(this.btnClose);
            this.pnlMenuDetails.Controls.Add(this.chkStatus);
            this.pnlMenuDetails.Controls.Add(this.chkIsDialog);
            this.pnlMenuDetails.Controls.Add(this.chkisForm);
            this.pnlMenuDetails.Controls.Add(this.atLabel5);
            this.pnlMenuDetails.Controls.Add(this.txtClassName);
            this.pnlMenuDetails.Controls.Add(this.atLabel4);
            this.pnlMenuDetails.Controls.Add(this.txtAssemblyName);
            this.pnlMenuDetails.Controls.Add(this.atLabel3);
            this.pnlMenuDetails.Controls.Add(this.txtMenuCaption);
            this.pnlMenuDetails.Controls.Add(this.atLabel2);
            this.pnlMenuDetails.Controls.Add(this.atLabel1);
            this.pnlMenuDetails.Controls.Add(this.btnSave);
            this.pnlMenuDetails.Controls.Add(this.txtDisplayPosition);
            this.pnlMenuDetails.Controls.Add(this.txtMenuName);
            this.pnlMenuDetails.Location = new System.Drawing.Point(431, 6);
            this.pnlMenuDetails.Name = "pnlMenuDetails";
            this.pnlMenuDetails.Size = new System.Drawing.Size(339, 208);
            this.pnlMenuDetails.TabIndex = 0;
            this.pnlMenuDetails.Visible = false;
            // 
            // atLabel7
            // 
            this.atLabel7.AutoSize = true;
            this.atLabel7.Location = new System.Drawing.Point(42, 123);
            this.atLabel7.Name = "atLabel7";
            this.atLabel7.RequiredField = false;
            this.atLabel7.Size = new System.Drawing.Size(42, 13);
            this.atLabel7.TabIndex = 25;
            this.atLabel7.Text = "Module";
            // 
            // cmbModule
            // 
            this.cmbModule.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbModule.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbModule.DropDownHeight = 300;
            this.cmbModule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbModule.Font = new System.Drawing.Font("Open Sans", 8.25F);
            this.cmbModule.FormattingEnabled = true;
            this.cmbModule.IntegralHeight = false;
            this.cmbModule.Location = new System.Drawing.Point(92, 120);
            this.cmbModule.Name = "cmbModule";
            this.cmbModule.Size = new System.Drawing.Size(237, 23);
            this.cmbModule.TabIndex = 6;
            // 
            // lblMenuID
            // 
            this.lblMenuID.AutoSize = true;
            this.lblMenuID.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuID.ForeColor = System.Drawing.Color.Red;
            this.lblMenuID.Location = new System.Drawing.Point(10, 151);
            this.lblMenuID.Name = "lblMenuID";
            this.lblMenuID.RequiredField = false;
            this.lblMenuID.Size = new System.Drawing.Size(15, 15);
            this.lblMenuID.TabIndex = 23;
            this.lblMenuID.Text = "--";
            // 
            // atLabel6
            // 
            this.atLabel6.AutoSize = true;
            this.atLabel6.Location = new System.Drawing.Point(36, 104);
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            this.atLabel6.Size = new System.Drawing.Size(52, 13);
            this.atLabel6.TabIndex = 22;
            this.atLabel6.Text = "Parent ID";
            // 
            // txtParentID
            // 
            this.txtParentID.BackColor = System.Drawing.SystemColors.Window;
            this.txtParentID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtParentID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtParentID.Format = null;
            this.txtParentID.isAllowNegative = false;
            this.txtParentID.isAllowSpecialChar = false;
            this.txtParentID.isNumeric = false;
            this.txtParentID.isTouchable = false;
            this.txtParentID.Location = new System.Drawing.Point(92, 101);
            this.txtParentID.Name = "txtParentID";
            this.txtParentID.Size = new System.Drawing.Size(237, 13);
            this.txtParentID.TabIndex = 5;
            this.txtParentID.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtParentID.WaterMark = null;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(240, 177);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(89, 23);
            this.btnRefresh.TabIndex = 20;
            this.btnRefresh.Text = "&Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(157, 177);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 19;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // chkStatus
            // 
            this.chkStatus.AutoSize = true;
            this.chkStatus.Location = new System.Drawing.Point(253, 152);
            this.chkStatus.Name = "chkStatus";
            this.chkStatus.Size = new System.Drawing.Size(56, 17);
            this.chkStatus.TabIndex = 18;
            this.chkStatus.Text = "Status";
            this.chkStatus.UseVisualStyleBackColor = true;
            // 
            // chkIsDialog
            // 
            this.chkIsDialog.AutoSize = true;
            this.chkIsDialog.Location = new System.Drawing.Point(177, 152);
            this.chkIsDialog.Name = "chkIsDialog";
            this.chkIsDialog.Size = new System.Drawing.Size(67, 17);
            this.chkIsDialog.TabIndex = 17;
            this.chkIsDialog.Text = "Is Dialog";
            this.chkIsDialog.UseVisualStyleBackColor = true;
            // 
            // chkisForm
            // 
            this.chkisForm.AutoSize = true;
            this.chkisForm.Location = new System.Drawing.Point(112, 152);
            this.chkisForm.Name = "chkisForm";
            this.chkisForm.Size = new System.Drawing.Size(60, 17);
            this.chkisForm.TabIndex = 16;
            this.chkisForm.Text = "Is Form";
            this.chkisForm.UseVisualStyleBackColor = true;
            // 
            // atLabel5
            // 
            this.atLabel5.AutoSize = true;
            this.atLabel5.Location = new System.Drawing.Point(25, 85);
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            this.atLabel5.Size = new System.Drawing.Size(63, 13);
            this.atLabel5.TabIndex = 15;
            this.atLabel5.Text = "Class Name";
            // 
            // txtClassName
            // 
            this.txtClassName.BackColor = System.Drawing.SystemColors.Window;
            this.txtClassName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtClassName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtClassName.Format = null;
            this.txtClassName.isAllowNegative = false;
            this.txtClassName.isAllowSpecialChar = false;
            this.txtClassName.isNumeric = false;
            this.txtClassName.isTouchable = false;
            this.txtClassName.Location = new System.Drawing.Point(92, 82);
            this.txtClassName.Name = "txtClassName";
            this.txtClassName.Size = new System.Drawing.Size(237, 13);
            this.txtClassName.TabIndex = 4;
            this.txtClassName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtClassName.WaterMark = null;
            // 
            // atLabel4
            // 
            this.atLabel4.AutoSize = true;
            this.atLabel4.Location = new System.Drawing.Point(6, 66);
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            this.atLabel4.Size = new System.Drawing.Size(82, 13);
            this.atLabel4.TabIndex = 13;
            this.atLabel4.Text = "Assembly Name";
            // 
            // txtAssemblyName
            // 
            this.txtAssemblyName.BackColor = System.Drawing.SystemColors.Window;
            this.txtAssemblyName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAssemblyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAssemblyName.Format = null;
            this.txtAssemblyName.isAllowNegative = false;
            this.txtAssemblyName.isAllowSpecialChar = false;
            this.txtAssemblyName.isNumeric = false;
            this.txtAssemblyName.isTouchable = false;
            this.txtAssemblyName.Location = new System.Drawing.Point(92, 63);
            this.txtAssemblyName.Name = "txtAssemblyName";
            this.txtAssemblyName.Size = new System.Drawing.Size(237, 13);
            this.txtAssemblyName.TabIndex = 3;
            this.txtAssemblyName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAssemblyName.WaterMark = null;
            // 
            // atLabel3
            // 
            this.atLabel3.AutoSize = true;
            this.atLabel3.Location = new System.Drawing.Point(15, 28);
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            this.atLabel3.Size = new System.Drawing.Size(73, 13);
            this.atLabel3.TabIndex = 11;
            this.atLabel3.Text = "Menu Caption";
            // 
            // txtMenuCaption
            // 
            this.txtMenuCaption.BackColor = System.Drawing.SystemColors.Window;
            this.txtMenuCaption.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMenuCaption.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMenuCaption.Format = null;
            this.txtMenuCaption.isAllowNegative = false;
            this.txtMenuCaption.isAllowSpecialChar = false;
            this.txtMenuCaption.isNumeric = false;
            this.txtMenuCaption.isTouchable = false;
            this.txtMenuCaption.Location = new System.Drawing.Point(92, 25);
            this.txtMenuCaption.Name = "txtMenuCaption";
            this.txtMenuCaption.Size = new System.Drawing.Size(237, 13);
            this.txtMenuCaption.TabIndex = 1;
            this.txtMenuCaption.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtMenuCaption.WaterMark = null;
            // 
            // atLabel2
            // 
            this.atLabel2.AutoSize = true;
            this.atLabel2.Location = new System.Drawing.Point(23, 9);
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            this.atLabel2.Size = new System.Drawing.Size(65, 13);
            this.atLabel2.TabIndex = 9;
            this.atLabel2.Text = "Menu Name";
            // 
            // atLabel1
            // 
            this.atLabel1.AutoSize = true;
            this.atLabel1.Location = new System.Drawing.Point(7, 47);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            this.atLabel1.Size = new System.Drawing.Size(81, 13);
            this.atLabel1.TabIndex = 8;
            this.atLabel1.Text = "Display Position";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(79, 177);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // txtDisplayPosition
            // 
            this.txtDisplayPosition.BackColor = System.Drawing.SystemColors.Window;
            this.txtDisplayPosition.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDisplayPosition.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDisplayPosition.Format = null;
            this.txtDisplayPosition.isAllowNegative = false;
            this.txtDisplayPosition.isAllowSpecialChar = false;
            this.txtDisplayPosition.isNumeric = false;
            this.txtDisplayPosition.isTouchable = false;
            this.txtDisplayPosition.Location = new System.Drawing.Point(92, 44);
            this.txtDisplayPosition.Name = "txtDisplayPosition";
            this.txtDisplayPosition.Size = new System.Drawing.Size(237, 13);
            this.txtDisplayPosition.TabIndex = 2;
            this.txtDisplayPosition.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDisplayPosition.WaterMark = null;
            this.txtDisplayPosition.Enter += new System.EventHandler(this.txtDisplayPosition_Enter);
            this.txtDisplayPosition.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDisplayPosition_KeyDown);
            // 
            // txtMenuName
            // 
            this.txtMenuName.BackColor = System.Drawing.SystemColors.Window;
            this.txtMenuName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMenuName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMenuName.Format = null;
            this.txtMenuName.isAllowNegative = false;
            this.txtMenuName.isAllowSpecialChar = false;
            this.txtMenuName.isNumeric = false;
            this.txtMenuName.isTouchable = false;
            this.txtMenuName.Location = new System.Drawing.Point(92, 6);
            this.txtMenuName.Name = "txtMenuName";
            this.txtMenuName.Size = new System.Drawing.Size(237, 13);
            this.txtMenuName.TabIndex = 0;
            this.txtMenuName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtMenuName.WaterMark = null;
            // 
            // atPanel4
            // 
            this.atPanel4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.atPanel4.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.atPanel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.atPanel4.Controls.Add(this.pictureBox3);
            this.atPanel4.Controls.Add(this.txtSearch);
            this.atPanel4.Controls.Add(this.lstAllmenus);
            this.atPanel4.Location = new System.Drawing.Point(845, 326);
            this.atPanel4.Name = "atPanel4";
            this.atPanel4.Size = new System.Drawing.Size(224, 255);
            this.atPanel4.TabIndex = 8;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackgroundImage = global::atACC.UI.Properties.Resources.seaarch1;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox3.Location = new System.Drawing.Point(8, 9);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(209, 26);
            this.pictureBox3.TabIndex = 5;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(6, 43);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(213, 20);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lstAllmenus
            // 
            this.lstAllmenus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lstAllmenus.BackColor = System.Drawing.Color.White;
            this.lstAllmenus.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstAllmenus.Font = new System.Drawing.Font("Arial", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstAllmenus.ForeColor = System.Drawing.Color.Blue;
            this.lstAllmenus.FormattingEnabled = true;
            this.lstAllmenus.HorizontalScrollbar = true;
            this.lstAllmenus.ItemHeight = 15;
            this.lstAllmenus.Location = new System.Drawing.Point(8, 68);
            this.lstAllmenus.Name = "lstAllmenus";
            this.lstAllmenus.Size = new System.Drawing.Size(209, 180);
            this.lstAllmenus.TabIndex = 4;
            this.lstAllmenus.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstAllmenus_MouseDoubleClick);
            // 
            // atPanel2
            // 
            this.atPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.atPanel2.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.atPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.atPanel2.Controls.Add(this.pnlFavourite);
            this.atPanel2.Controls.Add(this.pictureBox1);
            this.atPanel2.Location = new System.Drawing.Point(289, 326);
            this.atPanel2.Name = "atPanel2";
            this.atPanel2.Size = new System.Drawing.Size(557, 255);
            this.atPanel2.TabIndex = 6;
            // 
            // pnlFavourite
            // 
            this.pnlFavourite.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFavourite.AutoScroll = true;
            this.pnlFavourite.BackColor = System.Drawing.Color.Transparent;
            this.pnlFavourite.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlFavourite.Location = new System.Drawing.Point(6, 44);
            this.pnlFavourite.Name = "pnlFavourite";
            this.pnlFavourite.Size = new System.Drawing.Size(543, 204);
            this.pnlFavourite.TabIndex = 4;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::atACC.UI.Properties.Resources.favourite2;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox1.Location = new System.Drawing.Point(4, 9);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(209, 26);
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // picBox
            // 
            this.picBox.BackgroundImage = global::atACC.UI.Properties.Resources.fff;
            this.picBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.picBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.picBox.Location = new System.Drawing.Point(289, 0);
            this.picBox.Name = "picBox";
            this.picBox.Size = new System.Drawing.Size(780, 107);
            this.picBox.TabIndex = 1;
            this.picBox.TabStop = false;
            // 
            // bndAllmenus
            // 
            this.bndAllmenus.AllowNew = false;
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            // 
            // imageList
            // 
            this.imageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList.ImageStream")));
            this.imageList.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList.Images.SetKeyName(0, "OEM.ICO");
            // 
            // picLogin
            // 
            this.picLogin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picLogin.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picLogin.BackgroundImage")));
            this.picLogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLogin.Location = new System.Drawing.Point(976, 6);
            this.picLogin.Name = "picLogin";
            this.picLogin.Size = new System.Drawing.Size(87, 95);
            this.picLogin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLogin.TabIndex = 9;
            this.picLogin.TabStop = false;
            // 
            // lnkEmployeeName
            // 
            this.lnkEmployeeName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lnkEmployeeName.AutoSize = true;
            this.lnkEmployeeName.Location = new System.Drawing.Point(940, 52);
            this.lnkEmployeeName.Name = "lnkEmployeeName";
            this.lnkEmployeeName.Size = new System.Drawing.Size(19, 13);
            this.lnkEmployeeName.TabIndex = 10;
            this.lnkEmployeeName.TabStop = true;
            this.lnkEmployeeName.Text = "----";
            this.lnkEmployeeName.Visible = false;
            this.lnkEmployeeName.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkEmployeeName_LinkClicked);
            // 
            // picCompanyLogo
            // 
            this.picCompanyLogo.Location = new System.Drawing.Point(292, 4);
            this.picCompanyLogo.Name = "picCompanyLogo";
            this.picCompanyLogo.Size = new System.Drawing.Size(533, 100);
            this.picCompanyLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCompanyLogo.TabIndex = 11;
            this.picCompanyLogo.TabStop = false;
            this.picCompanyLogo.Visible = false;
            // 
            // frmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1069, 581);
            this.Controls.Add(this.picCompanyLogo);
            this.Controls.Add(this.lnkEmployeeName);
            this.Controls.Add(this.picLogin);
            this.Controls.Add(this.atPanel4);
            this.Controls.Add(this.atPanel2);
            this.Controls.Add(this.atPanel1);
            this.Controls.Add(this.picBox);
            this.Controls.Add(this.trvMenue);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.Load += new System.EventHandler(this.frmDashboard_Load);
            this.atPanel1.ResumeLayout(false);
            this.pnlCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chrtmain)).EndInit();
            this.pnlMenuDetails.ResumeLayout(false);
            this.pnlMenuDetails.PerformLayout();
            this.atPanel4.ResumeLayout(false);
            this.atPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.atPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bndAllmenus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCompanyLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picBox;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ListBox lstAllmenus;
        private System.Windows.Forms.BindingSource bndAllmenus;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atPanel atPanel2;
        private atACCFramework.UserControls.atPanel atPanel4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox3;
        public System.Windows.Forms.TreeView trvMenue;
        private atACCFramework.UserControls.TextBoxExt txtDisplayPosition;
        private atACCFramework.UserControls.atPanel pnlMenuDetails;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atButton btnSave;
        private atACCFramework.UserControls.TextBoxExt txtMenuName;
        private atACCFramework.UserControls.atButton btnClose;
        private atACCFramework.UserControls.atCheckBox chkStatus;
        private atACCFramework.UserControls.atCheckBox chkIsDialog;
        private atACCFramework.UserControls.atCheckBox chkisForm;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.TextBoxExt txtClassName;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.TextBoxExt txtAssemblyName;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.TextBoxExt txtMenuCaption;
        private atACCFramework.UserControls.atButton btnRefresh;
        private atACCFramework.UserControls.atLabel lblMenuID;
        private atACCFramework.UserControls.atLabel atLabel6;
        private atACCFramework.UserControls.TextBoxExt txtParentID;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private atACCFramework.UserControls.atLabel atLabel7;
        private atACCFramework.UserControls.ComboBoxExt cmbModule;
        private System.Windows.Forms.ImageList imageList;
        private atACCFramework.UserControls.TouchableFlowLayoutPanel pnlFavourite;
        private System.Windows.Forms.ToolTip tooltips;
        private atACCFramework.UserControls.atPanel pnlCharts;
        private System.Windows.Forms.DataVisualization.Charting.Chart chrtmain;
        public System.Windows.Forms.PictureBox picLogin;
        public System.Windows.Forms.LinkLabel lnkEmployeeName;
        public System.Windows.Forms.PictureBox picCompanyLogo;
    }
}