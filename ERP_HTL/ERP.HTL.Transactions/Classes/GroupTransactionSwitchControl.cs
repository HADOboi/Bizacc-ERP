using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.HTL.Transactions.Classes
{
    public partial class GroupTransactionSwitchControl : UserControl
    {
        bool _Attached;
        #region Constructor
        public GroupTransactionSwitchControl()
        {
            InitializeComponent();
            lnkAttach.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            lnkShowGroup.Visible = false;
        }
        #endregion
        #region Public Properties
        public string LinkText  { set { lnkAttach.Text = value; } }
        public int GroupTransID { get; set; }
        public int GroupTransDTLID { get; set; }
        public int OldGroupTransID { get; set; }
        public int OldGroupTransDTLID { get; set; }
        public string GroupTransVNo { get; set; }
        public bool Attached { get { return _Attached; } set { _Attached = lnkShowGroup.Visible = value; } }
        public bool OldAttached { get; set; }

        public event AttachedEventHandler AttachedChanged;
        #endregion
        #region Public Methods
        public void Clear()
        {
            lnkAttach.Text = "Attach to Group Check In";
            GroupTransID = 0;
            GroupTransDTLID = 0;
            OldGroupTransID = 0;
            OldGroupTransDTLID = 0;
            Attached = OldAttached = false;
        }
        #endregion
        #region Form Events
        private void lnkAttach_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(!Attached)
            {
                GroupCheckInAttach groupCheckInAttach = new GroupCheckInAttach();
                if(groupCheckInAttach.ShowDialog() != DialogResult.OK) { return; }
                GroupTransID = groupCheckInAttach.SelectedID;
                GroupTransVNo = groupCheckInAttach.SelectedVNo;
                GroupTransDTLID = 0;
            }
            Attached = !Attached;
            lnkAttach.Text = Attached ? "Detach from Group Check In" : "Attach to Group Check In";
            if (AttachedChanged != null)
                AttachedChanged(Attached);            
        }

        private void lnkShowGroup_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            GroupCheckInView groupCheckInView = new GroupCheckInView(GroupTransID);
            groupCheckInView.ShowDialog();
        }
        #endregion
    }
    public delegate void AttachedEventHandler(bool blnAttached);
}
