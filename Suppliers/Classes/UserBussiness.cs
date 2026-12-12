using Suppliers.Common;
using Suppliers.ModelViews;
using Suppliers.Repository.User;
using System;
using System.Web;
namespace Suppliers.Classes
{
    public static class UserBussiness
    {
        public static TaminKonandehLogin_VM GetOnlineUser()
        {
            var username = HttpContext.Current.User.Identity.Name;
            IUser user = new UserService();
            return user.getUserByUserName(username);
        }

        public static string ISUserByRole(string UserName,int  UserRoleID)
        {
            IUser user = new UserService();
            return user.IsUserInRole(UserRoleID, UserName);
        }

        
        public static bool ISAccessToReport(string UserName, string ReportName)
        {
            IUser user = new UserService();
            return user.ISAccessToReport(UserName, ReportName);
        }

        public static void  FillLogEvents(string userName, string EventDescription)
        {
            IUser user = new UserService();
            user.FillLogEvents(userName, EventDescription);
        }



    }
}