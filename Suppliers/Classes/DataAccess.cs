using Suppliers.Models;
using System.Linq;

namespace Suppliers.Classes
{
    public class DataAccess
    {
        SaleHistoryEntities db = new SaleHistoryEntities();

        public Vw_wrpTaminKonandehLogin GetUserByUserName(string username)
        {
            var test = db.Vw_wrpTaminKonandehLogin.AsNoTracking();
            return db.Vw_wrpTaminKonandehLogin.AsNoTracking().Where(p => p.UserName.CompareTo(username) == 0).FirstOrDefault();
        }

        public string ISUserByRole(string UserName, int UserRoleID)
        {
            //db.Vw_wrpTaminKonandehLogin_Role.AsNoTracking().Where(p => p.UserName.CompareTo(username) == 0 && p => p.RoleID.CompareTo(UserRoleID) == 0).FirstOrDefault();
            return  db.IsUserInRole(UserRoleID,UserName).FirstOrDefault();
               
        }

        public bool ISAccessToReport(string UserName, string ReportName)
        {
            var TaminkonandehSN = GetUserByUserName(UserName).TaminKonandehSN;
            var RolesOfUser = db.TblDetailAccessTaminKonandeh.Where(p => p.TaminKonandehSN == TaminkonandehSN).Select(p => p.GroupAccessTaminKonandehSN).ToList();
            var ReportOfUser = db.TblDetailAccessReport.Where(p => RolesOfUser.Any(q => q == p.GroupAccessTaminKonandehSN)).Select(p=>p.ReportName).ToList();

            return ReportOfUser.Any(p=>p== ReportName);

        }

        public void FillLogEvents(string userName, string EventDescription)
        {
            db.FillLogEvents(userName, EventDescription);
        }

    }
}