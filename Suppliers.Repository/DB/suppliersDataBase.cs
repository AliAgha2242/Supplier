using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Suppliers.Repository.DB
{


    
    public class suppliersDataBase : IDisposable
    {
        private static string PassWord = "dtsofmrs";
        private static string UserId = "mrs_dts";
        private static string DB = "SaleHistory";
        public IDbConnection DbConnection;
        private  readonly string CONNECTIONSTRING = 
            $"data source=tamin;initial catalog={DB};user id={UserId};password={PassWord};MultipleActiveResultSets=True;Connect Timeout = 3000";
        public suppliersDataBase()
        {
            this.DbConnection = new SqlConnection(CONNECTIONSTRING);
        }
        
        public void Dispose()
        {
            this.DbConnection.Dispose();
        }
        
    }
}
