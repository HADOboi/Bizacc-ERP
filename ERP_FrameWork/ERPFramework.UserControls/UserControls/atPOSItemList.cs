using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework;
using System.Data.SqlClient;
using System.Reflection;

namespace atACCFramework.UserControls
{
    public partial class atPOSItemList : UserControl
    {
        #region Public Events
        public event POSListClickEventHandler POSListClick;
        public event POSListRemoveEventHandler POSListRemove;
        public string NumberFormat { get; set; }
        #endregion
        #region Constructor
        public atPOSItemList()
        {
            InitializeComponent();
            POSListClick += new POSListClickEventHandler(atPOSItemList_POSListClick);
            POSListRemove += new POSListRemoveEventHandler(atPOSItemList_POSListRemove);
        }

        void atPOSItemList_POSListRemove(object source, POSRemoveItemEventArgs e)
        {
            
        }

        void atPOSItemList_POSListClick(object source, POSItemClickEventArgs e)
        {
            
        }
        #endregion
        #region Override Methods
        public override Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                base.Font = value;
                base.Font = new Font("Open Sans", base.Font.Size);
            }
        }
        #endregion
        #region Private Variables
        List<POSDTL> _DataSource;
        #endregion
        #region Public Properties
        public List<POSDTL> DataSource
        {
            get { return _DataSource; }
            set
            {
                _DataSource = value;
                flowPanel.Controls.Clear();
                if (_DataSource == null) { return; }
                foreach (POSDTL posdtl in value)
                {
                    AddItem(posdtl);
                }
            }

        }
        #endregion
        #region Public Methods
        public atPOSItem AddItem(POSDTL _posdtl)
        {
            atPOSItem item = new atPOSItem();
            item.posdtl = _posdtl;
            item.NumberFormat = NumberFormat;
            item.BindItem();
            item.POSItemClick += new POSItemClickEventHandler(item_POSItemClick);
            item.POSRemoveItem += new POSItemRemoveEventHandler(item_POSRemoveItem);
            if (_DataSource == null)
            {
                _DataSource = new List<POSDTL>();
            }
            if (!_DataSource.Contains(_posdtl))
            {
                _DataSource.Add(_posdtl);
            }
            item.Tag = _posdtl;
            flowPanel.Controls.Add(item);
            return item;
        }
        public void RemoveItem(atPOSItem item)
        {
            if (flowPanel.Contains(item))
            {
                _DataSource.Remove(item.posdtl);
                flowPanel.Controls.Remove(item);
            }
        }
        #endregion
        #region Events
        void item_POSRemoveItem(object source, POSRemoveItemEventArgs e)
        {
            RemoveItem(e.CurrentItem);
            POSListRemove(source, e);
        }
        void item_POSItemClick(object source, POSItemClickEventArgs e)
        {
            POSListClick(source, e);
        }
        #endregion
    }
}
