using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACCFramework.UserControls
{
    public partial class atListView : ListView
    {
        /// <summary>
        /// 
        /// </summary>
        public atListView()
            : base()
        {
            InitializeComponent();
            DoubleBuffered = true;            
        }
        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            HideSelection = true;
        }
        protected override void OnItemSelectionChanged(ListViewItemSelectionChangedEventArgs e)
        {
            base.OnItemSelectionChanged(e);
            if (e.Item.Selected)
            {
                e.Item.BackColor = SystemColors.Highlight;
                e.Item.ForeColor = SystemColors.HighlightText;                
            }
            else if (!e.Item.Selected)
            {
                e.Item.BackColor = Color.White;
                e.Item.ForeColor = Color.Black;
            }
        }
        
    }
}
