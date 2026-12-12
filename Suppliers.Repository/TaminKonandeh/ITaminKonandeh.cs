using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Suppliers.ModelViews;
using Dapper;
using Suppliers.Repository.DB;
using System.Threading;

namespace Suppliers.Repository.TaminKonandeh
{
    public interface ITaminKonandeh 
    {
       /// <summary>
       /// دریافت اطلاعات مورد نیاز تامین کنندگان برای ساخت دراپ داون
       /// </summary>
       /// <param name="TaminkonandeSN"></param>
       /// <param name="TaminkonandehLogin"></param>
       /// <returns></returns>
        List<TaminKonandeh_Dropdown_VM> getTaminkonandehForDropdown(decimal?TaminkonandeSN , decimal?TaminkonandehLogin );
        /// <summary>
        /// گزارش فروش و موجودی شعب
        /// </summary>
        /// <param name="TaminKonandehSN"></param>
        /// <param name="VahedeTejariSN"></param>
        /// <param name="TaminKonandehLoginSN"></param>
        /// <returns></returns>
        List<AmalkardeShoabTaminKonandehKhas_VM> getAmalkardeShoabTaminKonandehKhas(string TaminKonandehSN , decimal? VahedeTejariSN , decimal? TaminKonandehLoginSN , bool forExcel);
        /// <summary>
        /// گزارش موجودی معادل وب سرویس
        /// </summary>
        /// <param name="TaminKonandehSNs"></param>
        /// <param name="VahedeTejariSNs"></param>
        /// <param name="Tarikh"></param>
        /// <returns></returns>
        List<MojoodiForTaminKonandeh_WS_VM> getMojoodiForTaminKonandeh_WS(string TaminKonandehSNs, string VahedeTejariSNs, string Tarikh);
        /// <summary>
        /// گزارش تغییر نرخ
        /// </summary>
        /// <param name="TaminKonandehSNs"></param>
        /// <param name="AzTarikh"></param>
        /// <param name="TaTarikh"></param>
        /// <returns></returns>
        List<TaghirNerkh_Web_VM> getTaghirNerkh_Web(string TaminKonandehSNs, string AzTarikh, string TaTarikh);
        /// <summary>
        /// گزارش وضعیت انقضای کالا
        /// </summary>
        /// <returns></returns>
        List<KalaMojoodiEnghezaDate_VM> getKalaMojoodiEnghezaDate(string TaminKonandehSNs, string KalaSNs, string VahedeTejariSNs);
        /// <summary>
        /// گزارش موجودی پارس دارو
        /// </summary>
        /// <returns></returns>
        List<MojoodiParsDaroo_VM> getMojoodiParsDaroo_VM();
        /// <summary>
        /// دریافت اطلاعات مورد نیاز تامین کنندگان داروئی برای ساخت دراپ داون
        /// </summary>
        /// <param name="TaminkonandeSN"></param>
        /// <param name="TaminkonandehLogin"></param>
        /// <returns></returns>
        List<TaminKonandeh_Dropdown_VM> GetTaminKonandeh_Darooe_VM(decimal? TaminkonandeSN, decimal? TaminkonandehLogin);
        bool serverIsUpdate();
        string GetCharts(decimal TaminKonandeSN , decimal TaminKonandeLoginSN);
    }
    public class TaminKonandehService : ITaminKonandeh
    {
        private string sql = "";

        public List<AmalkardeShoabTaminKonandehKhas_VM> getAmalkardeShoabTaminKonandehKhas(string TaminKonandehSN, decimal? VahedeTejariSN, decimal? TaminKonandehLoginSN, bool forExcel)
        {
            this.sql = "wrpSPR_AmalkardeShoabTaminKonandehKhas_NEW2";
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminKonandeSN = TaminKonandehSN });
            parameters.AddDynamicParams(new { @VahedeTejariSN = VahedeTejariSN});
            parameters.AddDynamicParams(new { @TaminKonandehLoginSN  = TaminKonandehLoginSN});
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<AmalkardeShoabTaminKonandehKhas_VM>(
                        sql: sql, param: parameters, commandType: CommandType.StoredProcedure).ToList();
                    if (forExcel)
                    {
                        result = result.Where(s => s.IsSumRow== false).ToList();
                    }
                    return result.OrderByDescending(d=>d.IsSumRow).ToList();
                }
            }
            catch(Exception ex)
            {
                return null;
            }
            
        }

        public string GetCharts(decimal TaminKonandeSN , decimal TaminKonandeLoginSN)
        {
            this.sql = @"select TOP 100 PERCENT     
                         AmareChardah.VahedeTejariDs,    
                         isnull(sum(ForushkhaleseSal),0) as Forush,    
                         isnull(sum(MojudiRiyaliNerkheForoosh),0) as MojudiRiali 
                         from AmareChardah
                        Inner join paVahedeTejari on AmareChardah.TaminKonandeSN =paVahedeTejari.VahedeTejariSN 
                        left Join paVw_VahedeSanjesh On paVw_VahedeSanjesh.KalaSN=AmareChardah.KalaSN
                        Where 
                        (TaminKonandeSN = @TaminKonandeSN) And 
                        ((Select COUNT(*) from tblloginnoeTaminKonandeh Where TaminKonandehLoginSN=@TaminKonandehLoginSN)=0 OR(NoeVahedeTejariSN In (Select NoeVahedeTejariSN  from tblloginnoeTaminKonandeh Where TaminKonandehLoginSN=@TaminKonandehLoginSN))) And
                        ((Select Count(*)  from tblLoginShoab Where TaminKonandehLoginSN =@TaminKonandehLoginSN)=0 OR(AmareChardah.VahedeTejariSN In (Select VahedeTejariSN  from tblLoginShoab Where TaminKonandehLoginSN =@TaminKonandehLoginSN)))
                        group by AmareChardah.VahedeTejariDs    
                        
                        having 
                        ( isnull(sum(ForushkhaleseSal),0)<>0 OR 
                        isnull(sum(TedadekhaleseSal),0)<>0 OR 
                        isnull(sum(Mojudi),0)<>0 OR 
                        isnull(sum(MojudiRiyaliNerkheForoosh),0)<>0 OR 
                        isnull(sum(ForushkhaleseMah),0)<>0 OR 
                        isnull(sum(TedadekhaleseMah),0)<>0 )";
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminKonandeSN = TaminKonandeSN });
            parameters.AddDynamicParams(new { @TaminKonandehLoginSN = TaminKonandeLoginSN });
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    string color = "";
                    var sb = new StringBuilder();
                    sb.Append("[");
                    var result = db.DbConnection.Query<chart>(
                        sql: sql, param: parameters, commandType: CommandType.Text).ToList();
                    foreach(var item in result)
                    {
                        sb.Append("{");
                        color = String.Format("#{0:X6}", new Random().Next(0x1000000));
                        sb.Append($"text:'{item.VahedeTejariDs}' , value:{item.Forush} , color:'{color}'");
                        sb.Append("},");
                        Thread.Sleep(50);
                    }
                    sb = sb.Remove(sb.Length - 1, 1);
                    sb.Append("]");
                    var res = sb.ToString();
                    return res;
                }
            }
            
            catch (Exception ex)
            {
                return null;
            }

            //throw new NotImplementedException();
        }

        public List<KalaMojoodiEnghezaDate_VM> getKalaMojoodiEnghezaDate(string TaminKonandehSNs, string KalaSNs, string VahedeTejariSNs)
        {
            sql = "SPG_VazyateEnghezayeKala";
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminKonandehSNs = TaminKonandehSNs });
            parameters.AddDynamicParams(new { @KalaSNs = KalaSNs });
            parameters.AddDynamicParams(new { @VahedeTejariSNs = VahedeTejariSNs });
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<KalaMojoodiEnghezaDate_VM>(sql: sql, param: parameters
                        , commandType: CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                return null;
            }

            
        }

        public List<MojoodiForTaminKonandeh_WS_VM> getMojoodiForTaminKonandeh_WS(string TaminKonandehSNs, string VahedeTejariSNs, string Tarikh)
        {
            this.sql = "SP_TaminMojoodiWebService";
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminKonandehSN  = TaminKonandehSNs});
            parameters.AddDynamicParams(new { @VahedeTejariSN = VahedeTejariSNs });
            parameters.AddDynamicParams(new { @Tarikh  = Tarikh});
            try
            {
                using(suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<MojoodiForTaminKonandeh_WS_VM>
                        (sql: sql, param: parameters, commandType: CommandType.StoredProcedure);
                    return result.OrderBy(p=>p.ID).ToList();
                }
            }
            catch(Exception ex)
            {
                return null;
            }
            
        }

        public List<MojoodiParsDaroo_VM> getMojoodiParsDaroo_VM()
        {
            sql = "SELECT * From tblMojoodiParsDaroo";
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<MojoodiParsDaroo_VM>(sql);
                    return result.ToList();
                }
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public List<TaghirNerkh_Web_VM> getTaghirNerkh_Web(string TaminKonandehSNs, string AzTarikh, string TaTarikh)
        {
            sql = "SP_TaghirNerkhWebService";
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminKonandehSN = TaminKonandehSNs });
            parameters.AddDynamicParams(new { @AzTarikh  = AzTarikh});
            parameters.AddDynamicParams(new { @TaTarikh  = TaTarikh});
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<TaghirNerkh_Web_VM>(sql: sql, param: parameters
                        , commandType: CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex) 
            {
                return null;
            }

        }

        public List<TaminKonandeh_Dropdown_VM> getTaminkonandehForDropdown(decimal? TaminkonandeSN, decimal? TaminkonandehLogin)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminKonandehSN = TaminkonandeSN }); 
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                   
                   var result = db.DbConnection.Query<TaminKonandeh_Dropdown_VM>(sql: "GetTaminKonandeh"
                        , param: parameters
                        , commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch(Exception ex)
            {
                return null;
            }
                
        }

        public List<TaminKonandeh_Dropdown_VM> GetTaminKonandeh_Darooe_VM(decimal? TaminkonandeSN, decimal? TaminkonandehLogin)
        {
            DynamicParameters parameters = new DynamicParameters();
            sql = "GetTaminKonandeh_Daroo";
            parameters.AddDynamicParams(new { @TaminKonandehSN = TaminkonandeSN });
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<TaminKonandeh_Dropdown_VM>(sql: sql
                         , param: parameters
                         , commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public bool serverIsUpdate()
        {
            sql = "Select COUNT(*) From wrpKalaTaminKonandehForoosh";
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<int>(sql: sql).FirstOrDefault();
                    return result > 0;
                }
            }
            catch
            {
                return false;
            }
            
            
        }
    }
}
