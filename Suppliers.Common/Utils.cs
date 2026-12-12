using System;
using System.Collections.Generic;
using System.Globalization;


namespace Suppliers.Common
{
    public static class Utils
    {
        public static string getDateWithoutslash(this string date)
        {
            return date.Replace("/", string.Empty);
        }
        public static string getShamsiDate(DateTime date)
        {
            PersianCalendar persianCalendar = new PersianCalendar();
            return $"{persianCalendar.GetYear(date)}/{persianCalendar.GetMonth(date).ToString("00")}/{ persianCalendar.GetDayOfMonth(date).ToString("00")}"; 
                
        }
        public static int getCurrentShamsiMah(this DateTime date)
        {
            PersianCalendar persianCalendar = new PersianCalendar();
            return persianCalendar.GetMonth(date);
        }
        public static int getCurrentShamsiSal(this DateTime date)
        {
            PersianCalendar persianCalendar = new PersianCalendar();
            return persianCalendar.GetYear(date);
        }
        public static IEnumerable<decimal> getDecimalListSerialSNs(string StringWithComma)
        {
            List<decimal> vs = new List<decimal>();
            var strings = StringWithComma.Split(',');
            if(strings.Length == 0)
            {
                return null;
            }
            foreach(string SN in strings)
            {
                vs.Add(Convert.ToDecimal(SN));
            }
            return vs;
        }
        public static string AddSlashToDateString(this string noSlashdate)
        {
            if (string.IsNullOrEmpty(noSlashdate))
                return "";
            if(noSlashdate.Length == 8)
            {
                return  noSlashdate.Substring(0 ,4) +  "/" + noSlashdate.Substring(4 , 2) + "/" + noSlashdate.Substring(6 , 2) ;
            }
            else if(noSlashdate.Length == 6)
            {
                return noSlashdate.Substring(0, 2) + "/" + noSlashdate.Substring(2, 2) + "/" + noSlashdate.Substring(4, 2);
            }
            return string.Empty;
        }
        /// <summary>
        /// اول ماه شمسی
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string getFirstDayOfMonthShamsi()
        {
            return getShamsiDate(DateTime.Now).getDateWithoutslash().Substring(0, 6) + "01";
        }
        public static string convertPersianDateToMilady(this string persianDate)
        {
            var DateParts = persianDate.Split('/');
            var d = new DateTime(int.Parse(DateParts[0]), int.Parse( DateParts[1]), int.Parse( DateParts[2]) , new PersianCalendar());
            return $"{d.Year}-{d.Month}-{d.Day}";
        }
    }
    
}
