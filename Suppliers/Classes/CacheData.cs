using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Web;
using System.Web.Caching;
using Suppliers.Models;
using System.Runtime.Caching;

public static class CacheData
{
    
    public static void SetCache()
    {
        ClearCache();
        Suppliers.Models.SaleHistoryEntities db = new SaleHistoryEntities();
        db.Database.CommandTimeout = 3600;
        var data = db.AmareChardahMahaneh.Where(p=>p.TaminKonandeSN== 740.935M);
        IEnumerable<AmareChardahMahaneh> data2 = data.AsEnumerable();
        MemoryCache.Default.Add("AmareChardahMahaneh", data, DateTime.Now.AddMinutes(2000));


    }

    public static void SetCache2()
    {
        ClearCache();
        int c = 0;
        Suppliers.Models.SaleHistoryEntities db = new SaleHistoryEntities();
        db.Database.CommandTimeout = 3600;
        var q = db.Vw_wrpTaminKonandehLogin.GroupBy(p => p.TaminKonandehSN).Select(p => p.Key).ToList();
        foreach (var item in q)
        {
            for (int i = 94; i <= 96; i++)
            {

                List<AmareChardahMahaneh> data = db.AmareChardahMahaneh.Where(p => p.TaminKonandeSN == item && p.Sal == i).ToList<AmareChardahMahaneh>();
                MemoryCache.Default.Add("AmareChardahMahaneh-" + item + "-" + i, data, DateTime.Now.AddMinutes(2000));
                c++;

            }

        }

    }

    public static void SetCache3()
    {
        ClearCache();
        int c = 0;
        Suppliers.Models.SaleHistoryEntities db = new SaleHistoryEntities();
        db.Database.CommandTimeout = 3600;
        var q = db.Vw_wrpTaminKonandehLogin.GroupBy(p => p.TaminKonandehSN).Select(p => p.Key).ToList();
        foreach (var item in q)
        {
            for (int i = 94; i <= 96; i++)
            {

                List<AmalkardeKalaeeyMoshtariyan> data = db.AmalkardeKalaeeyMoshtariyan.Where(p => p.TaminKonandeSN == item && p.Sal == i).ToList<AmalkardeKalaeeyMoshtariyan>();
                MemoryCache.Default.Add("AmalkardeKalaeeyMoshtariyan-" + item + "-" + i, data, DateTime.Now.AddMinutes(2000));
                c++;

            }

        }

    }

    public static void ClearCache()
    {
        List<string> cacheKeys = MemoryCache.Default.Select(kvp => kvp.Key).ToList();
        foreach (string cacheKey in cacheKeys)
        {
            MemoryCache.Default.Remove(cacheKey);
        }
    }
}