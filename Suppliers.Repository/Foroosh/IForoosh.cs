using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Suppliers.ModelViews;
using Suppliers.Repository.DB;
using Dapper;
using System.Data;

namespace Suppliers.Repository.Foroosh
{

    public interface IForoosh : ISaleLists<ForooshMojoodiKalaShoabMahaneh_VM>
    {
        /// <summary>
        ///  گزارش فروش و موجودی کالا
        /// </summary>
        /// <param name="TaminKonandehSNs"></param>
        /// <param name="KalaSNs"></param>
        /// <param name="TaminKonandehLoginSN"></param>
        /// <returns></returns>
        List<ForooshMojoodiKala_VM> getForooshMojoodiKala(string TaminKonandehSNs, string KalaSNs, decimal TaminKonandehLoginSN , bool isForExel);
        /// <summary>
        /// گزارش فروش و موجودی کالایی شعب
        /// </summary>
        /// <param name="TaminKonandehSNs"></param>
        /// <param name="VahedeTejariSNs"></param>
        /// <param name="KalaSNs"></param>
        /// <param name="TaminKonandehLoginSN"></param>
        /// <returns></returns>
        List<ForooshMojoodiKalaShoab_VM> getForooshMojoodiKalaShoab(string TaminKonandehSNs, string VahedeTejariSNs, string KalaSNs, decimal TaminKonandehLoginSN , bool isForExcel);
        /// <summary>
        /// گزارش فروش و موجودی دارو با کد ژنریک
        /// </summary>
        /// <param name="TaminKonandehSNs"></param>
        /// <param name="VahedeTejariSNs"></param>
        /// <param name="KalaSNs"></param>
        /// <param name="TypeShobe"></param>
        /// <param name="TypeMojoodi"></param>
        /// <returns></returns>
        List<ForooshMojodi_Codegeneric_Result_VM> GetForooshMojodi_Codegeneric(string TaminKonandehSNs,
            string VahedeTejariSNs, string KalaSNs, int TypeShobe, int TypeMojoodi);
        /// <summary>
        /// گزارش فروش و موجودی کالایی شعب ماهانه
        /// </summary>
        /// <param name="TaminKonandehSNs"></param>
        /// <param name="Sals"></param>
        /// <param name="Mahs"></param>
        /// <param name="VahedeTejariSNs"></param>
        /// <param name="TaminKonandehLoginSN"></param>
        /// <param name="Type"></param>
        /// <returns></returns>
        List<ForooshMojoodiKalaShoabMahaneh_VM> getForooshMojoodiKalaShoabMahanehNew
            (string TaminKonandehSNs, string Sals, string Mahs, string VahedeTejariSNs, decimal? TaminKonandehLoginSN, int? Type);
        /// <summary>
        /// گزارش فروش کالا در شعب با تاریخ پخش
        /// </summary>
        /// <param name="TaminKonandehSNs"></param>
        /// <param name="VahedeTejariSNs"></param>
        /// <param name="KalaSNs"></param>
        /// <param name="Startdate"></param>
        /// <param name="Enddate"></param>
        /// <returns></returns>
        List<ForooshPakhshKala_VM> getForooshPakhshKala(string TaminKonandehSNs, string VahedeTejariSNs, string KalaSNs, string Startdate, string Enddate);
        List<ForooshMojoodi_ForWS_VM> GetForooshMojoodi_ForWS(decimal TaminKonandehSNs, string StartDate, string EndDate);
        /// <summary>
        /// گزارش فروش معادل وب سرویس 
        /// </summary>
        /// <param name="TaminKonandehSNs"></param>
        /// <param name="VahedeTejariSNs"></param>
        /// <param name="AzTarikh"></param>
        /// <param name="TaTarikh"></param>
        /// <returns></returns>
        List<ForooshForTaminKonandeh_WS_VM> GetForooshForTaminKonandeh_WS(string TaminKonandehSNs, string VahedeTejariSNs, string AzTarikh, string TaTarikh , bool withCustomerInfo );
        /// <summary>
        /// گزارش فروش بر اساس درخواست تامین کننده
        /// </summary>
        /// <returns></returns>
        List<TaminkonandehForooshDarkhast_VM> GetForooshByDarkhastTaminkonande();


    }
    public class ForooshService : IForoosh 
    {
        private string sql = string.Empty;
        public List<ForooshMojoodiKala_VM> getForooshMojoodiKala(string TaminKonandehSNs, string KalaSNs, decimal TaminKonandehLoginSN , bool isForExel)
        {
            sql = "wrpSPR_AmalkardeShoabTaminKonandehKhasKala2";
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminKonandeSN = TaminKonandehSNs });
            parameters.AddDynamicParams(new { @KalaSN = KalaSNs });
            parameters.AddDynamicParams(new { @TaminKonandehLoginSN = TaminKonandehLoginSN });
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<ForooshMojoodiKala_VM>(sql: sql,
                        param: parameters, commandType: CommandType.StoredProcedure);
                    if (isForExel)
                    {
                        result = result.Where(s => s.isSumRow == false).ToList();
                    }
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public List<ForooshMojodi_Codegeneric_Result_VM> GetForooshMojodi_Codegeneric(string TaminKonandehSNs
            , string VahedeTejariSNs, string KalaSNs, int TypeShobe, int TypeMojoodi)
        {
            sql = "wrpSPR_ForooshMojodi_Codegeneric";
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminKonandeSN = TaminKonandehSNs });
            parameters.AddDynamicParams(new { @VahedeTejariSN = VahedeTejariSNs });
            parameters.AddDynamicParams(new { @KalaLatinDS = KalaSNs });
            parameters.AddDynamicParams(new { @Type = TypeShobe });
            parameters.AddDynamicParams(new { @ShowType = TypeMojoodi });
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {

                    var result = db.DbConnection.Query<ForooshMojodi_Codegeneric_Result_VM>
                        (sql: sql, param: parameters, commandType: System.Data.CommandType.StoredProcedure)
                        .OrderByDescending(z=>z.TedadeSal)
                        .ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {

                return null;
            }

        }
        public List<ForooshMojoodiKalaShoabMahaneh_VM> getForooshMojoodiKalaShoabMahanehNew(string TaminKonandehSNs, string Sals, string Mahs, string VahedeTejariSNs, decimal? TaminKonandehLoginSN, int? Type)
        {
            this.sql = "GetAmareChardahMahaneh2";
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminKonandeSN = TaminKonandehSNs });
            parameters.AddDynamicParams(new { @Sal = Sals });
            parameters.AddDynamicParams(new { @Mah = Mahs });
            parameters.AddDynamicParams(new { @VahedeTejariSn = VahedeTejariSNs });
            parameters.AddDynamicParams(new { @TaminKonandehLoginSN = TaminKonandehLoginSN });
            parameters.AddDynamicParams(new { @Type = Type });
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<ForooshMojoodiKalaShoabMahaneh_VM>
                        (sql: sql, param: parameters, commandType: CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public List<ForooshMojoodiKalaShoab_VM> getForooshMojoodiKalaShoab(string TaminKonandehSNs, string VahedeTejariSNs, string KalaSNs, decimal TaminKonandehLoginSN ,bool isForExel)
        {
            sql = "wrpSPR_AmalkardeTaminKonandehKhas_NEW2";
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminKonandeSN = TaminKonandehSNs });
            parameters.AddDynamicParams(new { @VahedeTejariSN = VahedeTejariSNs });
            parameters.AddDynamicParams(new { @KalaSN = KalaSNs });
            parameters.AddDynamicParams(new { @TaminKonandehLoginSN = TaminKonandehLoginSN });
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<ForooshMojoodiKalaShoab_VM>
                        (sql: sql, param: parameters, commandType: CommandType.StoredProcedure);
                    if (isForExel)
                    {
                        result = result.Where(d => d.isSumRow == false).ToList();
                    }
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                return null;
            }




        }
        public List<ForooshPakhshKala_VM> getForooshPakhshKala(string TaminKonandehSNs, string VahedeTejariSNs, string KalaSNs, string Startdate, string Enddate)
        {
            this.sql = "SP_ForooshPakhshKala";
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminKonandehSN = TaminKonandehSNs });
            parameters.AddDynamicParams(new { @VahedeTejariSN = VahedeTejariSNs });
            parameters.AddDynamicParams(new { @KalaSN = KalaSNs });
            parameters.AddDynamicParams(new { @StartDate = Startdate });
            parameters.AddDynamicParams(new { @EndDate = Enddate });
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<ForooshPakhshKala_VM>(sql: sql, param: parameters, commandType: CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            
        }

        public List<ForooshMojoodi_ForWS_VM> GetForooshMojoodi_ForWS(decimal TaminKonandehSNs, string StartDate, string EndDate)
        {
            sql = "_rpSpG_GetForooshMojoodi_ForWS";
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminkonandehSn = TaminKonandehSNs });
            parameters.AddDynamicParams(new { @Aztarikh = StartDate});
            parameters.AddDynamicParams(new { @Tatarikh  = EndDate});
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<ForooshMojoodi_ForWS_VM>(sql: sql, param: parameters,
                        commandType: CommandType.StoredProcedure).ToList();

                    result.Select(s => s.IsSumRow = false);
                    result.Add(new ForooshMojoodi_ForWS_VM
                    {
                        RialMojoodi = result.Sum(s=>s.RialMojoodi),
                        ProductID = "جمع" , ProductName = "" , ProviderName = "" 
                        ,RialForooshkhales = result.Sum(s=>s.RialForooshkhales)
                        ,TedadForooshkhales = result.Sum(s=>s.TedadForooshkhales)
                        ,TedadMarjoo = result.Sum(s=>s.TedadMarjoo)
                        , TedadMojoodi = result.Sum(s=>s.TedadMojoodi)
                        ,Tedadprize = result.Sum(s=>s.Tedadprize)
                        ,IsSumRow = true
                    });
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
  
        public List<ForooshForTaminKonandeh_WS_VM> GetForooshForTaminKonandeh_WS(string TaminKonandehSNs, string VahedeTejariSNs, string AzTarikh, string TaTarikh, bool withCustomerInfo)
        {
            sql = "SP_ForooshForTaminKonandeh_WS";
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminKonandehSN = TaminKonandehSNs });
            parameters.AddDynamicParams(new { @VahedeTejariSN  = VahedeTejariSNs});
            parameters.AddDynamicParams(new { @AzTarikh = AzTarikh});
            parameters.AddDynamicParams(new { @TaTarikh = TaTarikh});
            parameters.AddDynamicParams(new { @withoutMoshtariInfo = withCustomerInfo });
            
            try
            {
                using(suppliersDataBase db = new suppliersDataBase())
                {
                  var result =  db.DbConnection.Query<ForooshForTaminKonandeh_WS_VM>(sql: sql, param: parameters,
                        commandType: CommandType.StoredProcedure);
                    return result.OrderByDescending(e=>e.IsSumRow)                        
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ForooshMojoodiKalaShoabMahaneh_VM> listByCalculatedeSum(ref List<ForooshMojoodiKalaShoabMahaneh_VM> list)
        {

            list.Add(new ForooshMojoodiKalaShoabMahaneh_VM
            {
                ForushKhaleseMah = list.Sum(a=>a.ForushKhaleseMah)
                ,ForushKhaleseSal = list.Sum(a => a.ForushKhaleseSal)
                ,ForushNakhaleseMah = list.Sum(a => a.ForushNakhaleseMah)
                ,ForushNakhaleseSal = list.Sum(a => a.ForushNakhaleseSal)
                ,KalaDs = string.Empty
                ,KalaNo = string.Empty
                ,MahDs= string.Empty
                ,Mojudi = list.Sum(a => a.Mojudi)
                ,MojudiRiali = list.Sum(a => a.MojudiRiali)
                ,RialBudget = list.Sum(a => a.RialBudget)
                ,TedadBudget = list.Sum(a => a.TedadBudget)
                ,TedadekhaleseMah = list.Sum(a => a.TedadekhaleseMah)
                ,TedadekhaleseSal = list.Sum(a => a.TedadekhaleseSal)
                ,TedadeNakhaleseMah = list.Sum(a => a.TedadeNakhaleseMah)
                ,TedadeNakhaleseSal = list.Sum(a => a.ForushNakhaleseSal)
                ,VahedeTejariDs = "جمع"
                ,IsSumRow = true
            });
           
            return list;
        }

        public List<TaminkonandehForooshDarkhast_VM> GetForooshByDarkhastTaminkonande()
        {
            sql = "WrpSpr_GetForooshDarkhast";
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<TaminkonandehForooshDarkhast_VM>(sql: sql, 
                          commandType: CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
