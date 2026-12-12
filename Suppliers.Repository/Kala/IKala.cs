using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Suppliers.Repository.DB;
using Dapper;
using Suppliers.ModelViews;
namespace Suppliers.Repository.Kala
{
    public interface IKala
    {
        /// <summary>
        /// تهیه لیست کالاهای تامین کننده برای ایجاد دراپ داون
        /// </summary>
        /// <param name="TaminKonandeSNs"></param>
        /// <returns></returns>
        List<KalaTaminkonandehDropDown_VM> getKalaTaminkonandehDropDown(string TaminKonandeSNs , bool ValueIsKalaNO);
    }
    public class KalaService : IKala
    {
        string query = "";
        public List<KalaTaminkonandehDropDown_VM> getKalaTaminkonandehDropDown(string TaminKonandeSNs, bool ValueIsKalaNO)
        {
            
            this.query = @"select " + (ValueIsKalaNO ? "KalaNO" : "KalaSN") + " AS KalaSN" +
             @" ,  REPLACE(KalaDs,'ي',N'ی')  +'---'+ KalaNO AS  KalaDs  From wrpKalaTaminKonandehForoosh Where 
             ISNULL( @TaminKonandeSNs , '' ) = ''  Or TaminKonandeSN IN (Select col1 From  StrToTable(@TaminKonandeSNs))";



            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @TaminKonandeSNs = TaminKonandeSNs });
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = db.DbConnection.Query<KalaTaminkonandehDropDown_VM>
                        (query, parameters);
                    return result.ToList();
                }
            }
            catch(Exception ex)
            {
                return new List<KalaTaminkonandehDropDown_VM> { new KalaTaminkonandehDropDown_VM
                {
                    KalaDS = "..." , KalaSN = "0"
                }
                };
            }
            
            
            
        }
    }
}
