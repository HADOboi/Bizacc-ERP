using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Onboarding
{
    public class Onboarding
    {
        

        public static void LoadOnboardingDialog()
        {
           
            new FrmOnboarding().ShowDialog();
        }
        public static void LoadOnboarding()
        {
            new FrmOnboarding().Show();
        }
    }
}
