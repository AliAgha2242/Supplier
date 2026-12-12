using Dapper;
using Suppliers.ModelViews;
using Suppliers.Repository.DB;
using System;
using System.Linq;
namespace Suppliers.Repository.User
{
    public interface IUser
    {
        TaminKonandehLogin_VM getUserByUserName(string userName);
        string IsUserInRole(int UserRoleID, string UserName);
        bool ISAccessToReport(string UserName, string ReportName);
        void FillLogEvents(string userName, string EventDescription);
        LoginRewsult_VM Login(string userName, string passWord);
        bool changePassWord(decimal loginSN , string newPassWord);
    }
    public class UserService : IUser
    {
        string query = "";

        public bool changePassWord(decimal loginSN, string newPassWord)
        {
            query = @"Update wrpTaminKonandehLogin
                        Set Password = @password 
                        Where TaminKonandehLoginSN = @loginSN ;
                        Select @@ROWCOUNT";
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                   var result = db.DbConnection.Query<int>(sql: query, param: new { @password = newPassWord,
                        @loginSN = loginSN}).SingleOrDefault();
                    return result > 0 ;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            throw new NotImplementedException();
        }

        public void FillLogEvents(string userName, string EventDescription)
        {
            query = "FillLogEvents";
            try
            {
                using(suppliersDataBase db = new suppliersDataBase())
                {
                    db.DbConnection.Execute(sql: query
                        , new { @UserName = userName , @EventDescription = EventDescription }
                        , commandType: System.Data.CommandType.StoredProcedure);
                }
            }
            catch
            {

            }
            
        }

        public TaminKonandehLogin_VM getUserByUserName(string userName)
        {
            query = "SELECT * FROM [dbo].[Vw_wrpTaminKonandehLogin] Where UserName = @userName";
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    return db.DbConnection.Query<TaminKonandehLogin_VM>
                        (query, new { @userName = userName }).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            
        }

        public bool ISAccessToReport(string UserName, string ReportName)
        { 
            var taminKonandehSN = this.getUserByUserName(UserName).TaminKonandehSN;
            query = @"Select Distinct R.ReportName From TblDetailAccessReport R
                        Join TblDetailAccessTaminKonandeh f  ON R.GroupAccessTaminKonandehSN = f.GroupAccessTaminKonandehSN
                        where TaminKonandehSN = @TaminKonandehSN";
           
            try
            {
                using(suppliersDataBase db = new suppliersDataBase())
                {
                    var cnt = db.DbConnection.Query<string>(query, new { @TaminKonandehSN  = taminKonandehSN}).ToList().Count;
                    return cnt > 0;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            
        }

        public string IsUserInRole(int UserRoleID, string UserName)
        {
            query = "UserISInRole";
            string result = string.Empty;
            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(new { @RoleId  = UserRoleID});
            parameters.AddDynamicParams(new { @Username = UserName });
            parameters.Add(name: "InRoleUserName", value:result, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);
            
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    db.DbConnection.Execute(sql: query, param: parameters, commandType: System.Data.CommandType.StoredProcedure);
                    result = parameters.Get<string>("InRoleUserName");
                    return result;
                   
                }
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        public LoginRewsult_VM Login(string userName, string passWord)
        {
            query = @"select  TaminKonandehLoginSN  , TaminKonandehDs , TaminKonandehSN , UserName , FlagAdmin IsAdmin , UserStatus From Vw_wrpTaminKonandehLogin Where UserName = @UserName And Password = @PassWord";
            try
            {
                using (suppliersDataBase db = new suppliersDataBase())
                {
                    var result = new LoginRewsult_VM();
                     result =   db.DbConnection.Query<LoginRewsult_VM>(query, new { @UserName = userName, @PassWord = passWord }).FirstOrDefault();
                    return result;
                }
            }
            catch
            {
                return null;
            }
        }
    }
}
