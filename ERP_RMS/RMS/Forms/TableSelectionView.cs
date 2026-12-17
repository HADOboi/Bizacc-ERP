using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS.Controls;
namespace RMS.Forms
{
    public partial class TableSelectionView : Form
    {
        DataTable dtTables;
        Point MouseDownLocation;
        Button _selectedButton;
        public bool blnForMerge = false;
        public int SelectedTableID { get; set; }
        public string SelectedTableName { get; set; }
        public int iNoofChairs { get; set; }
        int icurrentOrderID;
        DataTable dtFloors;
        public TableSelectionView(int _orderID,bool _blnForMerge=false)
        {
            InitializeComponent();
            blnForMerge = _blnForMerge;
            icurrentOrderID = _orderID;
            PopulateFloors();
            ShowTabData(tabMain.SelectedTab);
        }
        private void PopulateFloors()
        {
            tabMain.TabPages.Clear();
            string sql = "select id,Code,Name from TB_RMS_Floor order by id desc";
            dtFloors = DbHelper.FillData(sql);
            foreach(DataRow drow in dtFloors.Rows)
            {
                CreateNewTabPage(drow);
                
            }
            tabMain.SelectedIndexChanged += TabMain_SelectedIndexChanged;
            try
            {
                tabMain.SelectedTab = tabMain.TabPages["tbp" + Properties.Settings.Default.DefaultFloor];
            }
            catch { }
        }
        private void CreateNewTabPage(DataRow drow)
        {
            TabPage  _tabPage = new TabPage();
            _tabPage.Name = "tbp" + drow["id"].ToString();
            _tabPage.Text= drow["Name"].ToString();
            _tabPage.Tag = drow["id"].ToString();
            tabMain.TabPages.Add(_tabPage);
            
        }

        private void TabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowTabData(tabMain.SelectedTab);
        }

        private void ShowTabData(TabPage tbp)
        {
            if (tbp == null) { return; }
            string sql = "SELECT floorImage FROM TB_RMS_Floor WHERE id=" + tbp.Tag.ToString().ToInt32();
            DataTable dtImg = new DataTable();
            dtImg = DbHelper.FillData(sql);
            if (dtImg.Rows.Count > 0)
            {
                if (dtImg.Rows[0]["floorImage"] != DBNull.Value)
                {
                    tbp.BackgroundImage = Common.byteArrayToImage((byte[])dtImg.Rows[0]["floorImage"]);
                    tbp.BackgroundImageLayout = ImageLayout.Stretch;
                }
                else
                {
                    tbp.BackgroundImage = null;
                }
            }
            else
            {
                tbp.BackgroundImage = null;
            }
            PopulateTables(tbp);
        }
        private void PopulateTables(TabPage _tabpage)
        {
            dtTables = new DataTable();
            string sql = @"select id,Name,Description,tableImage,iNoofChairs,iTop,iLeft,iWidth
                    , iHeight,isnull(Booked,0) as Booked from TB_RMS_Table where FK_Floor =" + _tabpage.Tag.ToString().ToInt32() ;
            dtTables = DbHelper.FillData(sql);
            _tabpage.Controls.Clear();
            foreach (DataRow drow in dtTables.Rows)
            {
                Button btn = new Button();
                TableClass tagClass = new TableClass();
                tagClass.id = drow["Id"].ToString().ToInt32();
                tagClass.Name = drow["NAME"].ToString();
                tagClass.iTop = drow["iTop"].ToString().ToInt32();
                tagClass.iLeft = drow["iLeft"].ToString().ToInt32();
                tagClass.iWidth = drow["iWidth"].ToString().ToInt32();
                tagClass.iHeight = drow["iHeight"].ToString().ToInt32();
                tagClass.iNoofChairs = drow["iNoofChairs"].ToString().ToInt32();
                tagClass.iOrderedChairs = Common.getOrderedChairs(icurrentOrderID, tagClass.id);
                tagClass.iBalance = tagClass.iNoofChairs - tagClass.iOrderedChairs;
                tagClass.blnBooked = drow["Booked"].ToString().ToBool();
                Common.AssignStatus(icurrentOrderID, ref tagClass);
                if (tagClass.isHolded)
                {
                    btn.Image = Properties.Resources.hold;
                }
                else if (tagClass.BilledStatus)
                {
                    btn.Image = Properties.Resources.bill;
                }
                else if (tagClass.blnBooked)
                {
                    btn.Image = Properties.Resources.reserved;
                }
                else if (tagClass.iOrderedChairs > 0)
                {
                    btn.Image = Properties.Resources.neworder;
                }
                else
                {
                    btn.Image = null;
                }
                btn.ImageAlign = ContentAlignment.BottomLeft;
                string sCaption = tagClass.Name
                  + Environment.NewLine + " No of Chair: " + tagClass.iNoofChairs.ToString()
                   + Environment.NewLine + " Ordered: " + tagClass.iOrderedChairs.ToString();
                if(tagClass.blnBooked)
                {
                    sCaption += Environment.NewLine + "Reserved";
                }
                else
                {
                    sCaption += Environment.NewLine + " Balance: " + tagClass.iBalance.ToString();
                }
                
                btn.Text = sCaption;
                btn.Tag = tagClass;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                btn.TextAlign = ContentAlignment.MiddleCenter;
                btn.TextImageRelation = TextImageRelation.Overlay;
                btn.Margin = new Padding(1);
                btn.Font = Properties.Settings.Default.TableFont;
                btn.ForeColor = Properties.Settings.Default.TableForeColor;
                if (tagClass.iWidth != 0 && tagClass.iHeight != 0)
                {
                    btn.Width = tagClass.iWidth;
                    btn.Height = tagClass.iHeight;
                }
                else
                {
                    btn.Width = 150;
                    btn.Height = 100;
                }
                if (tagClass.iTop != 0 && tagClass.iLeft != 0)
                {
                    btn.Top = tagClass.iTop;
                    btn.Left = tagClass.iLeft;
                }

                if (drow["tableImage"] != DBNull.Value)
                {
                    byte[] imagedata = (byte[])drow["tableImage"];
                    btn.BackgroundImage = Common.byteArrayToImage(imagedata);
                }
                else
                {
                    btn.BackgroundImage = null;
                }
                btn.BackgroundImageLayout = ImageLayout.Stretch;
                btn.Click += (sndd, eee) =>
                {

                    TableClass _tagclass = (TableClass)btn.Tag;
                    if (_tagclass != null)
                    {
                        if(tagClass.blnBooked)
                        {
                                if (AnimatedMsgBox.Show("Table is reserved are you sure to continue?", "", AnimatedMsgBox.Buttons.YesNo,AnimatedMsgBox.Icon.Question)
                                    == DialogResult.No)
                                {
                                    return;
                                }
                            
                        }
                        txtheight.Text = btn.Height.ToString();
                        txtwidth.Text = btn.Width.ToString();
                        _selectedButton = btn;
                        if (chkdesignmode.Checked) { return; }
                        SelectedTableID = _tagclass.id;
                        SelectedTableName = _tagclass.Name;
                        if (blnForMerge)
                        {
                            if(_tagclass.iNoofChairs==_tagclass.iBalance)
                            {
                                AnimatedMsgBox.Show("You can't merge empty table!");
                                return;
                            }
                            iNoofChairs = _tagclass.iNoofChairs;
                            this.DialogResult = DialogResult.OK;
                        }
                        else
                        {
                            PopulateNumbers(_tagclass.iBalance);
                        }
                    }
                };
                _tabpage.Controls.Add(btn);

            }
            foreach (Control c in _tabpage.Controls)
            {
                c.MouseMove += new MouseEventHandler(button_MouseMove);
                c.MouseDown += new MouseEventHandler(button_MouseDown);
            }

        }
        private void PopulateNumbers(int iNoofChairs)
        {
            pnlNumbers.Controls.Clear();
            for (int i = 1; i <= iNoofChairs; i++)
            {
                AddNumberButton(i);
            }
        }
        private void AddNumberButton(int iNumber)
        {
            atExButton btnItem = new atExButton();
            //btnItem.DisabledImage = Properties.Settings.Default.;
            btnItem.BackColor = System.Drawing.Color.Transparent;
            btnItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            btnItem.Cursor = System.Windows.Forms.Cursors.Hand;
            // btnItem.Icon = null;
            btnItem.Name = "btn_" + iNumber;
            btnItem.Size = new Size(80, 50);
            btnItem.Text = iNumber.ToString();
            btnItem.Tag = iNumber.ToString();
            btnItem.Click += (sndd, eee) =>
            {
                iNoofChairs = iNumber;
                this.DialogResult = DialogResult.OK;
            };
            pnlNumbers.Controls.Add(btnItem);
        }
        private void button_MouseDown(object sender, MouseEventArgs e)
        {
            if (!chkdesignmode.Checked) { return; }
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                MouseDownLocation = e.Location;
            }
        }
        private void button_MouseMove(object sender, MouseEventArgs e)
        {
            if (!chkdesignmode.Checked) { return; }
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                Control control = (Control)sender;
                control.Left = e.X + control.Left - MouseDownLocation.X;
                control.Top = e.Y + control.Top - MouseDownLocation.Y;
            }
        }
       private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void chkdesignmode_CheckedChanged(object sender, EventArgs e)
        {
            pnlDesign.Visible = chkdesignmode.Checked;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            foreach(TabPage tbp in tabMain.TabPages)
            {
                foreach (Control c in tbp.Controls)
                {
                    TableClass _tagClass = (TableClass)c.Tag;
                    if (_tagClass != null)
                    {
                        _tagClass.iWidth = c.Width;
                        _tagClass.iHeight = c.Height;
                        _tagClass.iTop = c.Top;
                        _tagClass.iLeft = c.Left;
                        string sql = @"UPDATE TB_RMS_Table 
                    SET iTop=" + c.Top + @",iLeft=" + c.Left + @",iWidth=" + c.Width + @"
                    ,iHeight=" + c.Height + @" WHERE id=" + _tagClass.id;
                        DbHelper.ExecuteNonQuery(sql);
                    }
                }
            }
            
            MessageBox.Show("Design Saved!");
        }
        private void txtheight_TextChanged(object sender, EventArgs e)
        {


        }
        private void txtwidth_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtwidth_KeyUp(object sender, KeyEventArgs e)
        {
            if (_selectedButton != null && txtwidth.Text.ToInt32() != 0)
            {
                _selectedButton.Width = txtwidth.Text.ToInt32();
            }

        }

        private void txtheight_KeyUp(object sender, KeyEventArgs e)
        {
            if (_selectedButton != null && txtheight.Text.ToInt32() != 0)
            {
                _selectedButton.Height = txtheight.Text.ToInt32();
            }
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.Red;
        }

        private void TableSelectionView_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (tabMain.SelectedTab.Tag == null) { return; }
            Properties.Settings.Default.DefaultFloor = tabMain.SelectedTab.Tag.ToString().ToInt32();
            Properties.Settings.Default.Save();
        }
    }
}
