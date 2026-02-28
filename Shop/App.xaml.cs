using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Shop
{
    public partial class App : Application
    {
        public static int CurrentUserID { get; set; }
        public static string CurrentUserLogin { get; set; }
        public static int CurrentUserRoleID { get; set; }
        public static string CurrentUserRole { get; set; }
        public static int? CurrentCustomerID { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            CurrentUserID = 0;
            CurrentUserLogin = string.Empty;
            CurrentUserRoleID = 0;
            CurrentUserRole = string.Empty;
            CurrentCustomerID = null;
        }
    }
}