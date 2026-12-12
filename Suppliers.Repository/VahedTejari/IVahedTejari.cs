using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Suppliers.ModelViews;
using Dapper;
using Suppliers.Repository.DB;
namespace Suppliers.Repository.VahedTejari
{
    public interface IVahedTejari
    {
        /// <summary>
        /// دریافت اطلاعات مورد نیاز شعب قاسم برای ساخت دراپ داون
        /// </summary>
        /// <returns></returns>
        List<VahedTejari_Dropdown_VM> getVahedTejariGhasemforDropDown();
        List<Mah_VM> getMah();
        List<Sal_VM> getSal();
        List<NoeAsnaf_VM> getNoeAsnaf();
        /// <summary>
        /// گزارش عملکرد کالایی مشتریان  شعب ماهانه  
        /// </summary>
        /// <param name="TaminKonandehSNs"></param>
        /// <param name="VahedeTejariSNs"></param>
        /// <param name="Sals"></param>
        /// <param name="Mahs"></param>
        /// <param name="NoeAsnafSNs"></param>
        /// <returns></returns>
        List<AmalkardeKalayeeMoshtarian_VM> GetAmalkardeKalayeeMoshtarianMahaneh(string TaminKonandehSNs, string VahedeTejariSNs, string Sals, string Mahs, string NoeAsnafSNs , string KalaNOs);
        /// <summary>
        /// گزارش زمان به روز رسانی
        /// </summary>
        /// <returns></returns>
        List<BeroozRasani_VM> getBeroozRasani();
    }
    public class VahedTejariServices : IVahedTejari
    {
        private string sql = "";

        public List<AmalkardeKalayeeMoshtarian_VM> GetAmalkardeKalayeeMoshtarianMahaneh(string TaminKonandehSNs, string VahedeTejariSNs, string Sals, string Mahs, string NoeAsnafSNs ,string KalaNOs)
        {
            sql = "GetAmalkardeKalaeeyMoshtariyan_New";
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminKonandeSN  = TaminKonandehSNs});
            parameters.AddDynamicParams(new { @Sal  = Sals});
            parameters.AddDynamicParams(new { @Mah = Mahs});
            parameters.AddDynamicParams(new { @NoeAsnafSN  = NoeAsnafSNs});
            parameters.AddDynamicParams(new { @vahedeTejari  = VahedeTejariSNs});
            parameters.AddDynamicParams(new { @KalaNO = KalaNOs });
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<AmalkardeKalayeeMoshtarian_VM>
                        (sql: sql, param: parameters, commandType: System.Data.CommandType.StoredProcedure , commandTimeout:500);
                    return result.OrderByDescending(s=>s.ForusheKhales).OrderBy(a=>a.Tarikh).ToList();
                }
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public List<BeroozRasani_VM> getBeroozRasani()
        {
            sql = "SELECT *  from Vw_TimeRecord Order By CAST( REPLACE( LastDate , '/' , '' ) AS int) DESC , CAST(REPLACE(lastTime , ':' , '') AS INT) Desc";
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<BeroozRasani_VM>(sql);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<Mah_VM> getMah()
        {
            this.sql = "select * from rpMah";
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<Mah_VM>(sql);
                    return result.ToList();
                }
            }
            catch
            {
                return null;
            }
            
        }

        public List<NoeAsnaf_VM> getNoeAsnaf()
        {
            sql = "select * from Vw_wrpNoeAsnaf Order By NoeAsnafSN ";
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<NoeAsnaf_VM>(sql).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {
                return new List<NoeAsnaf_VM>() { new NoeAsnaf_VM { NoeAsnafDs = "", NoeAsnafSN = -1 } };
            }
            
        }

        public List<Sal_VM> getSal()
        {
            this.sql = "select * from rpSal";
            try
            {
                using (suppliersDataBase  db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<Sal_VM>(sql);
                    return result.ToList();
                }
            }
            catch
            {
                return null;
            }
            
        }

        public List<VahedTejari_Dropdown_VM> getVahedTejariGhasemforDropDown()
        {
            string sql = "SELECT VahedeTejariSN , REPLACE( VahedeTejariDs , 'ي' , N'ی') VahedeTejariDs FROM Vw_wrpShoabeGhasem";
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<VahedTejari_Dropdown_VM>(sql: sql);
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
