using Suppliers.Common;
using System;
using System.Web;
using System.Web.Mvc;

namespace Suppliers
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }


        //----Bagheri (HB) 14040216 _Begin
        public static string CurrentDate => Utils.getShamsiDate(DateTime.Now);
        public static string OneMonthAgoDate => Utils.getShamsiDate(DateTime.Now.AddDays(-30));
        //----Bagheri (HB) 14040216 _End
    }



}
