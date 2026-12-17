using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CRM.Transactions.Properties;

namespace atACC.CRM.Transactions.User_Controls
{
    public partial class atStarRating : UserControl
    {
        #region Public Variable
        public int RatingNo = 0;
        public int Rating
        {
            get { return RatingNo; }
            set 
            { 
                RatingNo = value;
                if (RatingNo != null)
                {
                    SetRating(RatingNo);
                }
            }
        }
        #endregion

        #region Constructor
        public atStarRating()
        {
            InitializeComponent();
            RatingNo = 0;
        }
        #endregion

        #region Form Events
        private void SetRating(int _Rating)
        {
            if (_Rating == 0)
            {
                pcStar1.Image = Resources.Star2;
                pcStar2.Image = Resources.Star2;
                pcStar3.Image = Resources.Star2;
                pcStar4.Image = Resources.Star2;
                pcStar5.Image = Resources.Star2;
            }
            if (_Rating == 1)
            {
                pcStar1.Image = Resources.Star1;
                pcStar2.Image = Resources.Star2;
                pcStar3.Image = Resources.Star2;
                pcStar4.Image = Resources.Star2;
                pcStar5.Image = Resources.Star2;
            }
            if (_Rating == 2)
            {
                pcStar1.Image = Resources.Star1;
                pcStar2.Image = Resources.Star1;
                pcStar3.Image = Resources.Star2;
                pcStar4.Image = Resources.Star2;
                pcStar5.Image = Resources.Star2;
            }
            if (_Rating == 3)
            {
                pcStar1.Image = Resources.Star1;
                pcStar2.Image = Resources.Star1;
                pcStar3.Image = Resources.Star1;
                pcStar4.Image = Resources.Star2;
                pcStar5.Image = Resources.Star2;
            }
            if (_Rating == 4)
            {
                pcStar1.Image = Resources.Star1;
                pcStar2.Image = Resources.Star1;
                pcStar3.Image = Resources.Star1;
                pcStar4.Image = Resources.Star1;
                pcStar5.Image = Resources.Star2;
            }
            if (_Rating == 5)
            {
                pcStar1.Image = Resources.Star1;
                pcStar2.Image = Resources.Star1;
                pcStar3.Image = Resources.Star1;
                pcStar4.Image = Resources.Star1;
                pcStar5.Image = Resources.Star1;
            }
        }
        private void atStarRating_Load(object sender, EventArgs e)
        {
            Rating = 0;
        }
        private void pcStar1_Click(object sender, EventArgs e)
        {
            if (Rating == 1)
            {
                Rating = 0;
            }
            else
            {
                Rating = 1;
            }
        }
        private void pcStar2_Click(object sender, EventArgs e)
        {
            Rating = 2;
        }
        private void pcStar3_Click(object sender, EventArgs e)
        {
            Rating = 3;
        }
        private void pcStar4_Click(object sender, EventArgs e)
        {
            Rating = 4;
        }
        private void pcStar5_Click(object sender, EventArgs e)
        {
            Rating = 5;
        }
        #endregion
    }
}
