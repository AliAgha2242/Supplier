using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Suppliers.ModelViews;
using Dapper;
using Suppliers.Repository.DB;
using System.Data.SqlClient;

namespace Suppliers.Repository.Foroosh
{
    public interface IRavandForoosh
    {
        /// <summary>
     /// گزارش روند فروش
     /// </summary>
     /// <param name="TaminKonandehSNs"></param>
     /// <param name="VahedeTejariSNs"></param>
     /// <param name="KalaSNs"></param>
     /// <param name="StartDate"></param>
     /// <param name="EndDate"></param>
     /// <param name="TypeShobe"></param>
     /// <param name="TypeRooz"></param>
     /// <param name="FactorDateIsChecked"></param>
     /// <returns></returns>
        Task<List<RavandeForoosh_VM>> GetRavandeForoosh(string TaminKonandehSNs, string VahedeTejariSNs, string KalaSNs, string StartDate, string EndDate, int? TypeShobe, int? TypeRooz, int? FactorDateIsChecked);
        /// <summary>
        /// گزارش روند فروش
        /// </summary>
        /// <param name="TaminKonandehSNs"></param>
        /// <param name="VahedeTejariSNs"></param>
        /// <param name="KalaSNs"></param>
        /// <param name="StartDate"></param>
        /// <param name="EndDate"></param>
        /// <param name="TypeShobe"></param>
        /// <param name="TypeRooz"></param>
        /// <param name="FactorDateIsChecked"></param>
        /// <returns></returns>
        List<RavandeForoosh_VM> _GetRavandeForoosh(string TaminKonandehSNs, string VahedeTejariSNs, string KalaSNs, string StartDate, string EndDate, int? TypeShobe, int? TypeRooz, int? FactorDateIsChecked);
    }
    public class RavandForooshService : IRavandForoosh
    {
        public async Task<List<RavandeForoosh_VM>> GetRavandeForoosh(string TaminKonandehSNs, string VahedeTejariSNs, string KalaSNs, string StartDate, string EndDate, int? TypeShobe, int? TypeRooz, int? FactorDateIsChecked)
        {
            string cmdName = string.Empty;
            if (FactorDateIsChecked.GetValueOrDefault() == 0)
                cmdName = "_rpSPG_RavandeForooshByDateDarkhast";
            else
                cmdName = "_rpSPG_RavandeForoosh";

            using (suppliersDataBase dataBase = new suppliersDataBase())
            {
                var result = await dataBase.DbConnection.QueryAsync<RavandeForoosh_VM>(sql: cmdName,
                     param: new
                     {
                         @KalaSN = KalaSNs,
                         @VahedeTejariSN = VahedeTejariSNs
                     ,
                         @TaminKonandehSN = TaminKonandehSNs
                     ,
                         @FromDate = StartDate,
                         @ToDate = EndDate
                     ,
                         @TypeShobe = TypeShobe,
                         @TypeRooz = TypeRooz
                     }
                     , commandType: System.Data.CommandType.StoredProcedure);
                return result.ToList();
            }


        }

        public List<RavandeForoosh_VM> _GetRavandeForoosh(string TaminKonandehSNs, string VahedeTejariSNs, string KalaSNs, string StartDate, string EndDate, int? TypeShobe, int? TypeRooz, int? FactorDateIsChecked)
        {
            string cmdName = string.Empty;
            if (FactorDateIsChecked.GetValueOrDefault() == 0)
                cmdName = "_rpSPG_RavandeForooshByDateDarkhast";
            else
                cmdName = "_rpSPG_RavandeForoosh";
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @KalaSN = KalaSNs });
            parameters.AddDynamicParams(new { @VahedeTejariSN = VahedeTejariSNs });
            parameters.AddDynamicParams(new { @TaminKonandehSN = TaminKonandehSNs });
            parameters.AddDynamicParams(new { @FromDate = StartDate });
            parameters.AddDynamicParams(new { @ToDate = EndDate });
            parameters.AddDynamicParams(new { @TypeShobe = TypeShobe });
            parameters.AddDynamicParams(new { @TypeRooz = TypeRooz });

            try
            {
                using (suppliersDataBase dataBase = new suppliersDataBase())
                {
                    
                    var result = dataBase.DbConnection.Query<RavandeForoosh_VM>(sql: cmdName, param: parameters, commandType: System.Data.CommandType.StoredProcedure
                         );
                    if(dataBase.DbConnection.State == System.Data.ConnectionState.Open)
                    {
                        dataBase.DbConnection.Close();
                    }
                    return result.OrderByDescending(f=>f.IsSum).OrderBy(s=>s.KalaSN).ToList();
                }
            }
            catch(Exception ex)
            {
                return null;
            }
            

        }
    }
}
