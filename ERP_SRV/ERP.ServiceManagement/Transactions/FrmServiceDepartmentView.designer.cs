namespace atACC.ServiceManagement
{
    partial class FrmServiceDepartmentView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmServiceDepartmentView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlServiceDepartment = new atACCFramework.UserControls.atPanel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btNewServiceInvoice = new atACCFramework.UserControls.atButton();
            this.dgServiceInvoice = new atACCFramework.UserControls.atGridView();
            this.Colid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColFK_ServiceDepartmentDTLID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Colslno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColFK_ServiceInvoiceHDRID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColVNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Comments = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnNewSalesInvoice = new atACCFramework.UserControls.atButton();
            this.dgSalesInvoice = new atACCFramework.UserControls.atGridView();
            this.col_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_FK_ServiceDepartmentDTLID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_slno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_FK_SalesInvoiceHDRID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Comment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlCommon2 = new atACCFramework.UserControls.atPanel();
            this.lblEmp = new atACCFramework.UserControls.atLabel();
            this.txtUserField2 = new atACCFramework.UserControls.TextBoxExt();
            this.txtUserField3 = new atACCFramework.UserControls.TextBoxExt();
            this.label5 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.txtUserField4 = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.txtUserField1 = new atACCFramework.UserControls.TextBoxExt();
            this.CmbHdrStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblHdrStatus = new atACCFramework.UserControls.atLabel();
            this.txtDtlRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.cmbDepartment = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbEmployee = new atACCFramework.UserControls.ComboBoxExt();
            this.lblUserField3 = new atACCFramework.UserControls.atLabel();
            this.lblUserField4 = new atACCFramework.UserControls.atLabel();
            this.lblUserField2 = new atACCFramework.UserControls.atLabel();
            this.lblUserField1 = new atACCFramework.UserControls.atLabel();
            this.lblDtlRemarks = new atACCFramework.UserControls.atLabel();
            this.lblDepartment = new atACCFramework.UserControls.atLabel();
            this.pnlCommon1 = new atACCFramework.UserControls.atPanel();
            this.txtCashOrParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.dtpDeliveryDate = new atACCFramework.UserControls.atDateTimePicker();
            this.txtHdrRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.lblHdrRemarks = new atACCFramework.UserControls.atLabel();
            this.txtComplaintItem = new atACCFramework.UserControls.TextBoxExt();
            this.lblComplaintItem = new atACCFramework.UserControls.atLabel();
            this.lblDeliveryDate = new atACCFramework.UserControls.atLabel();
            this.lblComplaint = new atACCFramework.UserControls.atLabel();
            this.txtComplaint = new atACCFramework.UserControls.TextBoxExt();
            this.cmbJobCardNo = new atACCFramework.UserControls.ComboBoxExt();
            this.lblJobCardNo = new atACCFramework.UserControls.atLabel();
            this.bindSalesInvoice = new System.Windows.Forms.BindingSource(this.components);
            this.bindServiceInvoice = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlServiceDepartment.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgServiceInvoice)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgSalesInvoice)).BeginInit();
            this.pnlCommon2.SuspendLayout();
            this.pnlCommon1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindSalesInvoice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindServiceInvoice)).BeginInit();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlServiceDepartment
            // 
            resources.ApplyResources(this.pnlServiceDepartment, "pnlServiceDepartment");
            this.pnlServiceDepartment.BackColor = System.Drawing.SystemColors.Window;
            this.pnlServiceDepartment.Controls.Add(this.panel3);
            this.pnlServiceDepartment.Controls.Add(this.panel2);
            this.pnlServiceDepartment.Controls.Add(this.pnlCommon2);
            this.pnlServiceDepartment.Controls.Add(this.pnlCommon1);
            this.errProvider.SetError(this.pnlServiceDepartment, resources.GetString("pnlServiceDepartment.Error"));
            this.errProvider.SetIconAlignment(this.pnlServiceDepartment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlServiceDepartment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlServiceDepartment, ((int)(resources.GetObject("pnlServiceDepartment.IconPadding"))));
            this.pnlServiceDepartment.Name = "pnlServiceDepartment";
            // 
            // panel3
            // 
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.Controls.Add(this.btNewServiceInvoice);
            this.panel3.Controls.Add(this.dgServiceInvoice);
            this.errProvider.SetError(this.panel3, resources.GetString("panel3.Error"));
            this.errProvider.SetIconAlignment(this.panel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel3, ((int)(resources.GetObject("panel3.IconPadding"))));
            this.panel3.Name = "panel3";
            // 
            // btNewServiceInvoice
            // 
            resources.ApplyResources(this.btNewServiceInvoice, "btNewServiceInvoice");
            this.btNewServiceInvoice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btNewServiceInvoice, resources.GetString("btNewServiceInvoice.Error"));
            this.btNewServiceInvoice.FlatAppearance.BorderSize = 0;
            this.btNewServiceInvoice.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btNewServiceInvoice, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btNewServiceInvoice.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btNewServiceInvoice, ((int)(resources.GetObject("btNewServiceInvoice.IconPadding"))));
            this.btNewServiceInvoice.Name = "btNewServiceInvoice";
            this.btNewServiceInvoice.UseVisualStyleBackColor = false;
            this.btNewServiceInvoice.Click += new System.EventHandler(this.btNewServiceInvoice_Click);
            // 
            // dgServiceInvoice
            // 
            resources.ApplyResources(this.dgServiceInvoice, "dgServiceInvoice");
            this.dgServiceInvoice.AllowUserToOrderColumns = true;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgServiceInvoice.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgServiceInvoice.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgServiceInvoice.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgServiceInvoice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgServiceInvoice.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Colid,
            this.ColFK_ServiceDepartmentDTLID,
            this.Colslno,
            this.ColFK_ServiceInvoiceHDRID,
            this.ColVNo,
            this.Col_Comments});
            this.dgServiceInvoice.EnableHeadersVisualStyles = false;
            this.dgServiceInvoice.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgServiceInvoice, resources.GetString("dgServiceInvoice.Error"));
            this.errProvider.SetIconAlignment(this.dgServiceInvoice, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgServiceInvoice.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgServiceInvoice, ((int)(resources.GetObject("dgServiceInvoice.IconPadding"))));
            this.dgServiceInvoice.LastKey = System.Windows.Forms.Keys.None;
            this.dgServiceInvoice.Name = "dgServiceInvoice";
            this.dgServiceInvoice.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgServiceInvoice.sGridID = null;
            this.dgServiceInvoice.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgServiceInvoice_CellClick);
            this.dgServiceInvoice.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgServiceInvoice_CellDoubleClick);
            this.dgServiceInvoice.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgSalesInvoice_DataError);
            this.dgServiceInvoice.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgServiceInvoice_RowsAdded);
            // 
            // Colid
            // 
            this.Colid.DataPropertyName = "id";
            resources.ApplyResources(this.Colid, "Colid");
            this.Colid.Name = "Colid";
            // 
            // ColFK_ServiceDepartmentDTLID
            // 
            this.ColFK_ServiceDepartmentDTLID.DataPropertyName = "FK_ServiceDepartmentDTLID";
            resources.ApplyResources(this.ColFK_ServiceDepartmentDTLID, "ColFK_ServiceDepartmentDTLID");
            this.ColFK_ServiceDepartmentDTLID.Name = "ColFK_ServiceDepartmentDTLID";
            // 
            // Colslno
            // 
            this.Colslno.DataPropertyName = "slno";
            this.Colslno.FillWeight = 64.11192F;
            resources.ApplyResources(this.Colslno, "Colslno");
            this.Colslno.Name = "Colslno";
            // 
            // ColFK_ServiceInvoiceHDRID
            // 
            this.ColFK_ServiceInvoiceHDRID.DataPropertyName = "FK_ServiceInvoiceHDRID";
            resources.ApplyResources(this.ColFK_ServiceInvoiceHDRID, "ColFK_ServiceInvoiceHDRID");
            this.ColFK_ServiceInvoiceHDRID.Name = "ColFK_ServiceInvoiceHDRID";
            // 
            // ColVNo
            // 
            this.ColVNo.DataPropertyName = "VoucherNo";
            this.ColVNo.FillWeight = 83.60381F;
            resources.ApplyResources(this.ColVNo, "ColVNo");
            this.ColVNo.Name = "ColVNo";
            // 
            // Col_Comments
            // 
            this.Col_Comments.DataPropertyName = "Comments";
            this.Col_Comments.FillWeight = 152.2843F;
            resources.ApplyResources(this.Col_Comments, "Col_Comments");
            this.Col_Comments.Name = "Col_Comments";
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Controls.Add(this.btnNewSalesInvoice);
            this.panel2.Controls.Add(this.dgSalesInvoice);
            this.errProvider.SetError(this.panel2, resources.GetString("panel2.Error"));
            this.errProvider.SetIconAlignment(this.panel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel2, ((int)(resources.GetObject("panel2.IconPadding"))));
            this.panel2.Name = "panel2";
            // 
            // btnNewSalesInvoice
            // 
            resources.ApplyResources(this.btnNewSalesInvoice, "btnNewSalesInvoice");
            this.btnNewSalesInvoice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnNewSalesInvoice, resources.GetString("btnNewSalesInvoice.Error"));
            this.btnNewSalesInvoice.FlatAppearance.BorderSize = 0;
            this.btnNewSalesInvoice.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnNewSalesInvoice, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnNewSalesInvoice.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnNewSalesInvoice, ((int)(resources.GetObject("btnNewSalesInvoice.IconPadding"))));
            this.btnNewSalesInvoice.Name = "btnNewSalesInvoice";
            this.btnNewSalesInvoice.UseVisualStyleBackColor = false;
            this.btnNewSalesInvoice.Click += new System.EventHandler(this.btnNewSalesInvoice_Click);
            // 
            // dgSalesInvoice
            // 
            resources.ApplyResources(this.dgSalesInvoice, "dgSalesInvoice");
            this.dgSalesInvoice.AllowUserToOrderColumns = true;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgSalesInvoice.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dgSalesInvoice.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgSalesInvoice.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgSalesInvoice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgSalesInvoice.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_id,
            this.col_FK_ServiceDepartmentDTLID,
            this.col_slno,
            this.col_FK_SalesInvoiceHDRID,
            this.col_VNo,
            this.col_Comment});
            this.dgSalesInvoice.EnableHeadersVisualStyles = false;
            this.dgSalesInvoice.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgSalesInvoice, resources.GetString("dgSalesInvoice.Error"));
            this.errProvider.SetIconAlignment(this.dgSalesInvoice, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgSalesInvoice.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgSalesInvoice, ((int)(resources.GetObject("dgSalesInvoice.IconPadding"))));
            this.dgSalesInvoice.LastKey = System.Windows.Forms.Keys.None;
            this.dgSalesInvoice.Name = "dgSalesInvoice";
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgSalesInvoice.RowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dgSalesInvoice.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgSalesInvoice.sGridID = null;
            this.dgSalesInvoice.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgSalesInvoice_CellDoubleClick);
            this.dgSalesInvoice.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgSalesInvoice_DataError);
            this.dgSalesInvoice.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgSalesInvoice_RowsRemoved);
            // 
            // col_id
            // 
            this.col_id.DataPropertyName = "id";
            this.col_id.FillWeight = 64.81799F;
            resources.ApplyResources(this.col_id, "col_id");
            this.col_id.Name = "col_id";
            this.col_id.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // col_FK_ServiceDepartmentDTLID
            // 
            this.col_FK_ServiceDepartmentDTLID.DataPropertyName = "FK_ServiceDepartmentDTLID";
            resources.ApplyResources(this.col_FK_ServiceDepartmentDTLID, "col_FK_ServiceDepartmentDTLID");
            this.col_FK_ServiceDepartmentDTLID.Name = "col_FK_ServiceDepartmentDTLID";
            // 
            // col_slno
            // 
            this.col_slno.DataPropertyName = "slno";
            this.col_slno.FillWeight = 54.93561F;
            resources.ApplyResources(this.col_slno, "col_slno");
            this.col_slno.Name = "col_slno";
            // 
            // col_FK_SalesInvoiceHDRID
            // 
            this.col_FK_SalesInvoiceHDRID.DataPropertyName = "FK_SalesInvoiceHDRID";
            resources.ApplyResources(this.col_FK_SalesInvoiceHDRID, "col_FK_SalesInvoiceHDRID");
            this.col_FK_SalesInvoiceHDRID.Name = "col_FK_SalesInvoiceHDRID";
            // 
            // col_VNo
            // 
            this.col_VNo.DataPropertyName = "VoucherNo";
            this.col_VNo.FillWeight = 92.78012F;
            resources.ApplyResources(this.col_VNo, "col_VNo");
            this.col_VNo.Name = "col_VNo";
            // 
            // col_Comment
            // 
            this.col_Comment.DataPropertyName = "Comments";
            this.col_Comment.FillWeight = 152.2843F;
            resources.ApplyResources(this.col_Comment, "col_Comment");
            this.col_Comment.Name = "col_Comment";
            // 
            // pnlCommon2
            // 
            resources.ApplyResources(this.pnlCommon2, "pnlCommon2");
            this.pnlCommon2.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon2.Controls.Add(this.lblEmp);
            this.pnlCommon2.Controls.Add(this.txtUserField2);
            this.pnlCommon2.Controls.Add(this.txtUserField3);
            this.pnlCommon2.Controls.Add(this.label5);
            this.pnlCommon2.Controls.Add(this.lblMandatory3);
            this.pnlCommon2.Controls.Add(this.txtUserField4);
            this.pnlCommon2.Controls.Add(this.lblMandatory2);
            this.pnlCommon2.Controls.Add(this.txtUserField1);
            this.pnlCommon2.Controls.Add(this.CmbHdrStatus);
            this.pnlCommon2.Controls.Add(this.lblHdrStatus);
            this.pnlCommon2.Controls.Add(this.txtDtlRemarks);
            this.pnlCommon2.Controls.Add(this.cmbDepartment);
            this.pnlCommon2.Controls.Add(this.cmbEmployee);
            this.pnlCommon2.Controls.Add(this.lblUserField3);
            this.pnlCommon2.Controls.Add(this.lblUserField4);
            this.pnlCommon2.Controls.Add(this.lblUserField2);
            this.pnlCommon2.Controls.Add(this.lblUserField1);
            this.pnlCommon2.Controls.Add(this.lblDtlRemarks);
            this.pnlCommon2.Controls.Add(this.lblDepartment);
            this.errProvider.SetError(this.pnlCommon2, resources.GetString("pnlCommon2.Error"));
            this.errProvider.SetIconAlignment(this.pnlCommon2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlCommon2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlCommon2, ((int)(resources.GetObject("pnlCommon2.IconPadding"))));
            this.pnlCommon2.Name = "pnlCommon2";
            // 
            // lblEmp
            // 
            resources.ApplyResources(this.lblEmp, "lblEmp");
            this.errProvider.SetError(this.lblEmp, resources.GetString("lblEmp.Error"));
            this.errProvider.SetIconAlignment(this.lblEmp, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmp.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmp, ((int)(resources.GetObject("lblEmp.IconPadding"))));
            this.lblEmp.Name = "lblEmp";
            this.lblEmp.RequiredField = false;
            // 
            // txtUserField2
            // 
            resources.ApplyResources(this.txtUserField2, "txtUserField2");
            this.txtUserField2.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserField2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtUserField2, resources.GetString("txtUserField2.Error"));
            this.txtUserField2.Format = null;
            this.errProvider.SetIconAlignment(this.txtUserField2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtUserField2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtUserField2, ((int)(resources.GetObject("txtUserField2.IconPadding"))));
            this.txtUserField2.isAllowNegative = false;
            this.txtUserField2.isAllowSpecialChar = false;
            this.txtUserField2.isNumbersOnly = false;
            this.txtUserField2.isNumeric = false;
            this.txtUserField2.isTouchable = false;
            this.txtUserField2.Name = "txtUserField2";
            this.txtUserField2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtUserField3
            // 
            resources.ApplyResources(this.txtUserField3, "txtUserField3");
            this.txtUserField3.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserField3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtUserField3, resources.GetString("txtUserField3.Error"));
            this.txtUserField3.Format = null;
            this.errProvider.SetIconAlignment(this.txtUserField3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtUserField3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtUserField3, ((int)(resources.GetObject("txtUserField3.IconPadding"))));
            this.txtUserField3.isAllowNegative = false;
            this.txtUserField3.isAllowSpecialChar = false;
            this.txtUserField3.isNumbersOnly = false;
            this.txtUserField3.isNumeric = false;
            this.txtUserField3.isTouchable = false;
            this.txtUserField3.Name = "txtUserField3";
            this.txtUserField3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.errProvider.SetError(this.label5, resources.GetString("label5.Error"));
            this.label5.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.label5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label5, ((int)(resources.GetObject("label5.IconPadding"))));
            this.label5.Name = "label5";
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.errProvider.SetError(this.lblMandatory3, resources.GetString("lblMandatory3.Error"));
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory3, ((int)(resources.GetObject("lblMandatory3.IconPadding"))));
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // txtUserField4
            // 
            resources.ApplyResources(this.txtUserField4, "txtUserField4");
            this.txtUserField4.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserField4.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtUserField4, resources.GetString("txtUserField4.Error"));
            this.txtUserField4.Format = null;
            this.errProvider.SetIconAlignment(this.txtUserField4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtUserField4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtUserField4, ((int)(resources.GetObject("txtUserField4.IconPadding"))));
            this.txtUserField4.isAllowNegative = false;
            this.txtUserField4.isAllowSpecialChar = false;
            this.txtUserField4.isNumbersOnly = false;
            this.txtUserField4.isNumeric = false;
            this.txtUserField4.isTouchable = false;
            this.txtUserField4.Name = "txtUserField4";
            this.txtUserField4.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.errProvider.SetError(this.lblMandatory2, resources.GetString("lblMandatory2.Error"));
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory2, ((int)(resources.GetObject("lblMandatory2.IconPadding"))));
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // txtUserField1
            // 
            resources.ApplyResources(this.txtUserField1, "txtUserField1");
            this.txtUserField1.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserField1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtUserField1, resources.GetString("txtUserField1.Error"));
            this.txtUserField1.Format = null;
            this.errProvider.SetIconAlignment(this.txtUserField1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtUserField1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtUserField1, ((int)(resources.GetObject("txtUserField1.IconPadding"))));
            this.txtUserField1.isAllowNegative = false;
            this.txtUserField1.isAllowSpecialChar = false;
            this.txtUserField1.isNumbersOnly = false;
            this.txtUserField1.isNumeric = false;
            this.txtUserField1.isTouchable = false;
            this.txtUserField1.Name = "txtUserField1";
            this.txtUserField1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // CmbHdrStatus
            // 
            resources.ApplyResources(this.CmbHdrStatus, "CmbHdrStatus");
            this.CmbHdrStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbHdrStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbHdrStatus.DropDownHeight = 300;
            this.CmbHdrStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.CmbHdrStatus, resources.GetString("CmbHdrStatus.Error"));
            this.CmbHdrStatus.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.CmbHdrStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("CmbHdrStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.CmbHdrStatus, ((int)(resources.GetObject("CmbHdrStatus.IconPadding"))));
            this.CmbHdrStatus.Name = "CmbHdrStatus";
            // 
            // lblHdrStatus
            // 
            resources.ApplyResources(this.lblHdrStatus, "lblHdrStatus");
            this.errProvider.SetError(this.lblHdrStatus, resources.GetString("lblHdrStatus.Error"));
            this.errProvider.SetIconAlignment(this.lblHdrStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHdrStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHdrStatus, ((int)(resources.GetObject("lblHdrStatus.IconPadding"))));
            this.lblHdrStatus.Name = "lblHdrStatus";
            this.lblHdrStatus.RequiredField = false;
            // 
            // txtDtlRemarks
            // 
            resources.ApplyResources(this.txtDtlRemarks, "txtDtlRemarks");
            this.txtDtlRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtDtlRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtDtlRemarks, resources.GetString("txtDtlRemarks.Error"));
            this.txtDtlRemarks.Format = null;
            this.errProvider.SetIconAlignment(this.txtDtlRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDtlRemarks.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtDtlRemarks, ((int)(resources.GetObject("txtDtlRemarks.IconPadding"))));
            this.txtDtlRemarks.isAllowNegative = false;
            this.txtDtlRemarks.isAllowSpecialChar = false;
            this.txtDtlRemarks.isNumbersOnly = false;
            this.txtDtlRemarks.isNumeric = false;
            this.txtDtlRemarks.isTouchable = false;
            this.txtDtlRemarks.Name = "txtDtlRemarks";
            this.txtDtlRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbDepartment
            // 
            resources.ApplyResources(this.cmbDepartment, "cmbDepartment");
            this.cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDepartment.DropDownHeight = 300;
            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbDepartment, resources.GetString("cmbDepartment.Error"));
            this.cmbDepartment.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDepartment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDepartment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbDepartment, ((int)(resources.GetObject("cmbDepartment.IconPadding"))));
            this.cmbDepartment.Name = "cmbDepartment";
            // 
            // cmbEmployee
            // 
            resources.ApplyResources(this.cmbEmployee, "cmbEmployee");
            this.cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployee.DropDownHeight = 300;
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbEmployee, resources.GetString("cmbEmployee.Error"));
            this.cmbEmployee.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbEmployee, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbEmployee.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbEmployee, ((int)(resources.GetObject("cmbEmployee.IconPadding"))));
            this.cmbEmployee.Name = "cmbEmployee";
            // 
            // lblUserField3
            // 
            resources.ApplyResources(this.lblUserField3, "lblUserField3");
            this.errProvider.SetError(this.lblUserField3, resources.GetString("lblUserField3.Error"));
            this.errProvider.SetIconAlignment(this.lblUserField3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserField3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserField3, ((int)(resources.GetObject("lblUserField3.IconPadding"))));
            this.lblUserField3.Name = "lblUserField3";
            this.lblUserField3.RequiredField = false;
            // 
            // lblUserField4
            // 
            resources.ApplyResources(this.lblUserField4, "lblUserField4");
            this.errProvider.SetError(this.lblUserField4, resources.GetString("lblUserField4.Error"));
            this.errProvider.SetIconAlignment(this.lblUserField4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserField4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserField4, ((int)(resources.GetObject("lblUserField4.IconPadding"))));
            this.lblUserField4.Name = "lblUserField4";
            this.lblUserField4.RequiredField = false;
            // 
            // lblUserField2
            // 
            resources.ApplyResources(this.lblUserField2, "lblUserField2");
            this.errProvider.SetError(this.lblUserField2, resources.GetString("lblUserField2.Error"));
            this.errProvider.SetIconAlignment(this.lblUserField2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserField2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserField2, ((int)(resources.GetObject("lblUserField2.IconPadding"))));
            this.lblUserField2.Name = "lblUserField2";
            this.lblUserField2.RequiredField = false;
            // 
            // lblUserField1
            // 
            resources.ApplyResources(this.lblUserField1, "lblUserField1");
            this.errProvider.SetError(this.lblUserField1, resources.GetString("lblUserField1.Error"));
            this.errProvider.SetIconAlignment(this.lblUserField1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserField1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserField1, ((int)(resources.GetObject("lblUserField1.IconPadding"))));
            this.lblUserField1.Name = "lblUserField1";
            this.lblUserField1.RequiredField = false;
            // 
            // lblDtlRemarks
            // 
            resources.ApplyResources(this.lblDtlRemarks, "lblDtlRemarks");
            this.errProvider.SetError(this.lblDtlRemarks, resources.GetString("lblDtlRemarks.Error"));
            this.errProvider.SetIconAlignment(this.lblDtlRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDtlRemarks.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDtlRemarks, ((int)(resources.GetObject("lblDtlRemarks.IconPadding"))));
            this.lblDtlRemarks.Name = "lblDtlRemarks";
            this.lblDtlRemarks.RequiredField = false;
            // 
            // lblDepartment
            // 
            resources.ApplyResources(this.lblDepartment, "lblDepartment");
            this.errProvider.SetError(this.lblDepartment, resources.GetString("lblDepartment.Error"));
            this.errProvider.SetIconAlignment(this.lblDepartment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDepartment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDepartment, ((int)(resources.GetObject("lblDepartment.IconPadding"))));
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.RequiredField = false;
            // 
            // pnlCommon1
            // 
            resources.ApplyResources(this.pnlCommon1, "pnlCommon1");
            this.pnlCommon1.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon1.Controls.Add(this.txtCashOrParty);
            this.pnlCommon1.Controls.Add(this.lblVoucherNo);
            this.pnlCommon1.Controls.Add(this.txtVoucherNo);
            this.pnlCommon1.Controls.Add(this.lblMandatory1);
            this.pnlCommon1.Controls.Add(this.lblCustomer);
            this.pnlCommon1.Controls.Add(this.dtpDeliveryDate);
            this.pnlCommon1.Controls.Add(this.txtHdrRemarks);
            this.pnlCommon1.Controls.Add(this.lblHdrRemarks);
            this.pnlCommon1.Controls.Add(this.txtComplaintItem);
            this.pnlCommon1.Controls.Add(this.lblComplaintItem);
            this.pnlCommon1.Controls.Add(this.lblDeliveryDate);
            this.pnlCommon1.Controls.Add(this.lblComplaint);
            this.pnlCommon1.Controls.Add(this.txtComplaint);
            this.pnlCommon1.Controls.Add(this.cmbJobCardNo);
            this.pnlCommon1.Controls.Add(this.lblJobCardNo);
            this.errProvider.SetError(this.pnlCommon1, resources.GetString("pnlCommon1.Error"));
            this.errProvider.SetIconAlignment(this.pnlCommon1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlCommon1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlCommon1, ((int)(resources.GetObject("pnlCommon1.IconPadding"))));
            this.pnlCommon1.Name = "pnlCommon1";
            // 
            // txtCashOrParty
            // 
            resources.ApplyResources(this.txtCashOrParty, "txtCashOrParty");
            this.txtCashOrParty.BackColor = System.Drawing.SystemColors.Window;
            this.txtCashOrParty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtCashOrParty, resources.GetString("txtCashOrParty.Error"));
            this.txtCashOrParty.Format = null;
            this.errProvider.SetIconAlignment(this.txtCashOrParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCashOrParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCashOrParty, ((int)(resources.GetObject("txtCashOrParty.IconPadding"))));
            this.txtCashOrParty.isAllowNegative = false;
            this.txtCashOrParty.isAllowSpecialChar = false;
            this.txtCashOrParty.isNumbersOnly = false;
            this.txtCashOrParty.isNumeric = false;
            this.txtCashOrParty.isTouchable = false;
            this.txtCashOrParty.Name = "txtCashOrParty";
            this.txtCashOrParty.ReadOnly = true;
            this.txtCashOrParty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.errProvider.SetError(this.lblVoucherNo, resources.GetString("lblVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.lblVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblVoucherNo, ((int)(resources.GetObject("lblVoucherNo.IconPadding"))));
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.txtVoucherNo.DataSource = null;
            this.errProvider.SetError(this.txtVoucherNo, resources.GetString("txtVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.txtVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtVoucherNo, ((int)(resources.GetObject("txtVoucherNo.IconPadding"))));
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.SelectedIndex = -1;
            this.txtVoucherNo.SelectedItem = null;
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.errProvider.SetError(this.lblMandatory1, resources.GetString("lblMandatory1.Error"));
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory1, ((int)(resources.GetObject("lblMandatory1.IconPadding"))));
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblCustomer
            // 
            resources.ApplyResources(this.lblCustomer, "lblCustomer");
            this.errProvider.SetError(this.lblCustomer, resources.GetString("lblCustomer.Error"));
            this.errProvider.SetIconAlignment(this.lblCustomer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCustomer.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCustomer, ((int)(resources.GetObject("lblCustomer.IconPadding"))));
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.RequiredField = false;
            // 
            // dtpDeliveryDate
            // 
            resources.ApplyResources(this.dtpDeliveryDate, "dtpDeliveryDate");
            this.dtpDeliveryDate.BackColor = System.Drawing.Color.Transparent;
            this.dtpDeliveryDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDeliveryDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtpDeliveryDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtpDeliveryDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtpDeliveryDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpDeliveryDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtpDeliveryDate.Checked = true;
            this.dtpDeliveryDate.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtpDeliveryDate, resources.GetString("dtpDeliveryDate.Error"));
            this.dtpDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtpDeliveryDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtpDeliveryDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtpDeliveryDate, ((int)(resources.GetObject("dtpDeliveryDate.IconPadding"))));
            this.dtpDeliveryDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpDeliveryDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpDeliveryDate.Name = "dtpDeliveryDate";
            this.dtpDeliveryDate.Value = new System.DateTime(2019, 8, 21, 10, 25, 26, 853);
            // 
            // txtHdrRemarks
            // 
            resources.ApplyResources(this.txtHdrRemarks, "txtHdrRemarks");
            this.txtHdrRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtHdrRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtHdrRemarks, resources.GetString("txtHdrRemarks.Error"));
            this.txtHdrRemarks.Format = null;
            this.errProvider.SetIconAlignment(this.txtHdrRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtHdrRemarks.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtHdrRemarks, ((int)(resources.GetObject("txtHdrRemarks.IconPadding"))));
            this.txtHdrRemarks.isAllowNegative = false;
            this.txtHdrRemarks.isAllowSpecialChar = false;
            this.txtHdrRemarks.isNumbersOnly = false;
            this.txtHdrRemarks.isNumeric = false;
            this.txtHdrRemarks.isTouchable = false;
            this.txtHdrRemarks.Name = "txtHdrRemarks";
            this.txtHdrRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblHdrRemarks
            // 
            resources.ApplyResources(this.lblHdrRemarks, "lblHdrRemarks");
            this.errProvider.SetError(this.lblHdrRemarks, resources.GetString("lblHdrRemarks.Error"));
            this.errProvider.SetIconAlignment(this.lblHdrRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHdrRemarks.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHdrRemarks, ((int)(resources.GetObject("lblHdrRemarks.IconPadding"))));
            this.lblHdrRemarks.Name = "lblHdrRemarks";
            this.lblHdrRemarks.RequiredField = false;
            // 
            // txtComplaintItem
            // 
            resources.ApplyResources(this.txtComplaintItem, "txtComplaintItem");
            this.txtComplaintItem.BackColor = System.Drawing.SystemColors.Window;
            this.txtComplaintItem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtComplaintItem, resources.GetString("txtComplaintItem.Error"));
            this.txtComplaintItem.Format = null;
            this.errProvider.SetIconAlignment(this.txtComplaintItem, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtComplaintItem.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtComplaintItem, ((int)(resources.GetObject("txtComplaintItem.IconPadding"))));
            this.txtComplaintItem.isAllowNegative = false;
            this.txtComplaintItem.isAllowSpecialChar = false;
            this.txtComplaintItem.isNumbersOnly = false;
            this.txtComplaintItem.isNumeric = false;
            this.txtComplaintItem.isTouchable = false;
            this.txtComplaintItem.Name = "txtComplaintItem";
            this.txtComplaintItem.ReadOnly = true;
            this.txtComplaintItem.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblComplaintItem
            // 
            resources.ApplyResources(this.lblComplaintItem, "lblComplaintItem");
            this.errProvider.SetError(this.lblComplaintItem, resources.GetString("lblComplaintItem.Error"));
            this.errProvider.SetIconAlignment(this.lblComplaintItem, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblComplaintItem.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblComplaintItem, ((int)(resources.GetObject("lblComplaintItem.IconPadding"))));
            this.lblComplaintItem.Name = "lblComplaintItem";
            this.lblComplaintItem.RequiredField = false;
            // 
            // lblDeliveryDate
            // 
            resources.ApplyResources(this.lblDeliveryDate, "lblDeliveryDate");
            this.errProvider.SetError(this.lblDeliveryDate, resources.GetString("lblDeliveryDate.Error"));
            this.errProvider.SetIconAlignment(this.lblDeliveryDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDeliveryDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDeliveryDate, ((int)(resources.GetObject("lblDeliveryDate.IconPadding"))));
            this.lblDeliveryDate.Name = "lblDeliveryDate";
            this.lblDeliveryDate.RequiredField = false;
            // 
            // lblComplaint
            // 
            resources.ApplyResources(this.lblComplaint, "lblComplaint");
            this.errProvider.SetError(this.lblComplaint, resources.GetString("lblComplaint.Error"));
            this.errProvider.SetIconAlignment(this.lblComplaint, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblComplaint.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblComplaint, ((int)(resources.GetObject("lblComplaint.IconPadding"))));
            this.lblComplaint.Name = "lblComplaint";
            this.lblComplaint.RequiredField = false;
            // 
            // txtComplaint
            // 
            resources.ApplyResources(this.txtComplaint, "txtComplaint");
            this.txtComplaint.BackColor = System.Drawing.SystemColors.Window;
            this.txtComplaint.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtComplaint, resources.GetString("txtComplaint.Error"));
            this.txtComplaint.Format = null;
            this.errProvider.SetIconAlignment(this.txtComplaint, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtComplaint.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtComplaint, ((int)(resources.GetObject("txtComplaint.IconPadding"))));
            this.txtComplaint.isAllowNegative = false;
            this.txtComplaint.isAllowSpecialChar = false;
            this.txtComplaint.isNumbersOnly = false;
            this.txtComplaint.isNumeric = false;
            this.txtComplaint.isTouchable = false;
            this.txtComplaint.Name = "txtComplaint";
            this.txtComplaint.ReadOnly = true;
            this.txtComplaint.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbJobCardNo
            // 
            resources.ApplyResources(this.cmbJobCardNo, "cmbJobCardNo");
            this.cmbJobCardNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbJobCardNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbJobCardNo.DropDownHeight = 300;
            this.cmbJobCardNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbJobCardNo, resources.GetString("cmbJobCardNo.Error"));
            this.cmbJobCardNo.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbJobCardNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbJobCardNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbJobCardNo, ((int)(resources.GetObject("cmbJobCardNo.IconPadding"))));
            this.cmbJobCardNo.Name = "cmbJobCardNo";
            this.cmbJobCardNo.SelectedIndexChanged += new System.EventHandler(this.cmbJobCardNo_SelectedIndexChanged);
            // 
            // lblJobCardNo
            // 
            resources.ApplyResources(this.lblJobCardNo, "lblJobCardNo");
            this.errProvider.SetError(this.lblJobCardNo, resources.GetString("lblJobCardNo.Error"));
            this.errProvider.SetIconAlignment(this.lblJobCardNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblJobCardNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblJobCardNo, ((int)(resources.GetObject("lblJobCardNo.IconPadding"))));
            this.lblJobCardNo.Name = "lblJobCardNo";
            this.lblJobCardNo.RequiredField = false;
            // 
            // FrmServiceDepartmentView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlServiceDepartment);
            this.Name = "FrmServiceDepartmentView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.FrmServiceDepartmentView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.FrmServiceDepartmentView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.FrmServiceDepartmentView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.FrmServiceDepartmentView_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.FrmServiceDepartmentView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.FrmServiceDepartmentView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.FrmServiceDepartmentView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.FrmServiceInsuranceView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.FrmServiceDepartmentView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.FrmServiceDepartmentView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.FrmServiceDepartmentView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.FrmServiceDepartmentView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.FrmServiceDepartmentView_atBeforeSearch);
            this.Controls.SetChildIndex(this.pnlServiceDepartment, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlServiceDepartment.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgServiceInvoice)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgSalesInvoice)).EndInit();
            this.pnlCommon2.ResumeLayout(false);
            this.pnlCommon2.PerformLayout();
            this.pnlCommon1.ResumeLayout(false);
            this.pnlCommon1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindSalesInvoice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindServiceInvoice)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlServiceDepartment;
        private atACCFramework.UserControls.atPanel pnlCommon1;
        private atACCFramework.UserControls.ComboBoxExt cmbJobCardNo;
        private atACCFramework.UserControls.atLabel lblJobCardNo;
        private atACCFramework.UserControls.atLabel lblComplaint;
        private atACCFramework.UserControls.TextBoxExt txtComplaint;
        private atACCFramework.UserControls.atLabel lblDeliveryDate;
        private atACCFramework.UserControls.TextBoxExt txtComplaintItem;
        private atACCFramework.UserControls.atLabel lblComplaintItem;
        private atACCFramework.UserControls.atPanel pnlCommon2;
        private atACCFramework.UserControls.TextBoxExt txtDtlRemarks;
        private atACCFramework.UserControls.ComboBoxExt cmbDepartment;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployee;
        private atACCFramework.UserControls.atLabel lblUserField3;
        private atACCFramework.UserControls.atLabel lblUserField4;
        private atACCFramework.UserControls.atLabel lblUserField2;
        private atACCFramework.UserControls.atLabel lblUserField1;
        private atACCFramework.UserControls.atLabel lblDtlRemarks;
        private atACCFramework.UserControls.atLabel lblDepartment;
        private atACCFramework.UserControls.TextBoxExt txtUserField2;
        private atACCFramework.UserControls.TextBoxExt txtUserField3;
        private atACCFramework.UserControls.TextBoxExt txtUserField4;
        private atACCFramework.UserControls.TextBoxExt txtUserField1;
        private atACCFramework.UserControls.ComboBoxExt CmbHdrStatus;
        private atACCFramework.UserControls.atLabel lblHdrStatus;
        private atACCFramework.UserControls.TextBoxExt txtHdrRemarks;
        private atACCFramework.UserControls.atLabel lblHdrRemarks;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private atACCFramework.UserControls.atGridView dgServiceInvoice;
        private atACCFramework.UserControls.atGridView dgSalesInvoice;
        private System.Windows.Forms.BindingSource bindSalesInvoice;
        private System.Windows.Forms.BindingSource bindServiceInvoice;
        private atACCFramework.UserControls.atDateTimePicker dtpDeliveryDate;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.atLabel lblEmp;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory2;
        private atACCFramework.UserControls.atButton btNewServiceInvoice;
        private atACCFramework.UserControls.atButton btnNewSalesInvoice;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtCashOrParty;
        private System.Windows.Forms.DataGridViewTextBoxColumn Colid;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFK_ServiceDepartmentDTLID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Colslno;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFK_ServiceInvoiceHDRID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColVNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Comments;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_FK_ServiceDepartmentDTLID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_slno;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_FK_SalesInvoiceHDRID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Comment;
    }
}