using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin.Security;
using Suppliers.Models;
using System.Web.Security;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using System.Data.Entity;
using Suppliers.Classes;
using Suppliers.Repository.User;
using System.Windows;
using Suppliers.Common;

namespace Suppliers.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        SaleHistoryEntities db = new SaleHistoryEntities();
        SaleHistoryEntities db2 = new SaleHistoryEntities();
        Repository.User.IUser _user;
        Repository.TaminKonandeh.ITaminKonandeh _taminKonandeh;
        public AccountController()
            : this(new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(new ApplicationDbContext())))
        {

        }

        public AccountController(UserManager<ApplicationUser> userManager)
        {
            UserManager = userManager;
        }

        public UserManager<ApplicationUser> UserManager { get; private set; }

        //
        // GET: /Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            _taminKonandeh = new Repository.TaminKonandeh.TaminKonandehService();
            ViewData["msg"] = _taminKonandeh.serverIsUpdate() ? "" : "کاربر گرامی در حال حاضر اطلاعات سامانه در حال بروز رسانی می باشد و اطلاعات فعلی قدیمی می باشد";
            return View();
        }

        //
        // POST: /Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                _user = new UserService();
                var user = _user.Login(model.UserName, model.Password);
                if (user != null)
                    if (user.UserStatus == false)
                        ModelState.AddModelError("", "نام کاربری وارد شده در سامانه غیر فعال می باشد !  در صورت فعال سازی لطفا با واحد پشتیبانی تماس حاصل فرمایید .");
                    else
                    {
                        FormsAuthentication.SetAuthCookie(model.UserName, model.RememberMe);
                        Suppliers.Classes.UserBussiness.FillLogEvents(user.UserName, "Login");
                        var UserIdentity = new ClaimsIdentity();
                        UserIdentity.AddClaim(new Claim("Name", "Admin"));
                        UserIdentity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.UserName));
                        UserIdentity.AddClaim(new Claim(ClaimTypes.Role, "admin"));

                        AuthenticationManager.SignIn(new AuthenticationProperties { IsPersistent = true },
                            UserIdentity);
                        var _cache = HttpContext.Response.Cache;
                        _cache.SetExpires(date: DateTime.Now.AddDays(-1));
                        _cache.SetValidUntilExpires(false);
                        _cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
                        _cache.SetCacheability(HttpCacheability.NoCache);
                        _cache.SetNoStore();

                        return RedirectToLocal("/");



                    }
                else
                {
                    ModelState.AddModelError("", "نام کاربری یا کلمه عبور اشتباه می باشد .");
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // GET: /Account/Register
        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        //
        // POST: /Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser() { UserName = model.UserName };
                var result = await UserManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    AddErrors(result);
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }



        //
        // GET: /Account/ChangePassword
        [AllowAnonymous]
        public ActionResult ChangePassword()
        {
            return View();
        }

        //
        // POST: /Account/ChangePassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(RegisterViewModel model)
        {

            try
            {
                _user = new UserService();

                var item1 = _user.Login(User.Identity.Name, model.OldPassword);
                if (item1 is null)
                {
                    return View(model);
                }

                var loginSN = item1.TaminKonandehLoginSN;
                _user.changePassWord(loginSN, model.Password);
                FormsAuthentication.SignOut();
                return RedirectToAction("Login", "Account");

            }

            catch
            {
                return View(model);
            }


        }


        //
        // POST: /Account/Disassociate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Disassociate(string loginProvider, string providerKey)
        {
            ManageMessageId? message = null;
            IdentityResult result = await UserManager.RemoveLoginAsync(User.Identity.GetUserId(), new UserLoginInfo(loginProvider, providerKey));
            if (result.Succeeded)
            {
                message = ManageMessageId.RemoveLoginSuccess;
            }
            else
            {
                message = ManageMessageId.Error;
            }
            return RedirectToAction("Manage", new { Message = message });

        }

        //
        // GET: /Account/Manage
        public ActionResult Manage(ManageMessageId? message)
        {
            ViewBag.StatusMessage =
                message == ManageMessageId.ChangePasswordSuccess ? "Your password has been changed."
                : message == ManageMessageId.SetPasswordSuccess ? "Your password has been set."
                : message == ManageMessageId.RemoveLoginSuccess ? "The external login was removed."
                : message == ManageMessageId.Error ? "An error has occurred."
                : "";
            ViewBag.HasLocalPassword = HasPassword();
            ViewBag.ReturnUrl = Url.Action("Manage");
            return View();
        }

        //
        // POST: /Account/Manage
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Manage(ManageUserViewModel model)
        {
            bool hasPassword = HasPassword();
            ViewBag.HasLocalPassword = hasPassword;
            ViewBag.ReturnUrl = Url.Action("Manage");
            if (hasPassword)
            {
                if (ModelState.IsValid)
                {
                    IdentityResult result = await UserManager.ChangePasswordAsync(User.Identity.GetUserId(), model.OldPassword, model.NewPassword);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Manage", new { Message = ManageMessageId.ChangePasswordSuccess });
                    }
                    else
                    {
                        AddErrors(result);
                    }
                }
            }
            else
            {
                // User does not have a password so remove any validation errors caused by a missing OldPassword field
                ModelState state = ModelState["OldPassword"];
                if (state != null)
                {
                    state.Errors.Clear();
                }

                if (ModelState.IsValid)
                {
                    IdentityResult result = await UserManager.AddPasswordAsync(User.Identity.GetUserId(), model.NewPassword);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Manage", new { Message = ManageMessageId.SetPasswordSuccess });
                    }
                    else
                    {
                        AddErrors(result);
                    }
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // POST: /Account/ExternalLogin
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ExternalLogin(string provider, string returnUrl)
        {
            // Request a redirect to the external login provider
            return new ChallengeResult(provider, Url.Action("ExternalLoginCallback", "Account", new { ReturnUrl = returnUrl }));
        }

        //
        // GET: /Account/ExternalLoginCallback
        [AllowAnonymous]
        public async Task<ActionResult> ExternalLoginCallback(string returnUrl)
        {
            var loginInfo = await AuthenticationManager.GetExternalLoginInfoAsync();
            if (loginInfo == null)
            {
                return RedirectToAction("Login");
            }

            // Sign in the user with this external login provider if the user already has a login
            var user = await UserManager.FindAsync(loginInfo.Login);
            if (user != null)
            {
                await SignInAsync(user, isPersistent: false);
                return RedirectToLocal(returnUrl);
            }
            else
            {
                // If the user does not have an account, then prompt the user to create an account
                ViewBag.ReturnUrl = returnUrl;
                ViewBag.LoginProvider = loginInfo.Login.LoginProvider;
                return View("ExternalLoginConfirmation", new ExternalLoginConfirmationViewModel { UserName = loginInfo.DefaultUserName });
            }
        }

        //
        // POST: /Account/LinkLogin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LinkLogin(string provider)
        {
            // Request a redirect to the external login provider to link a login for the current user
            return new ChallengeResult(provider, Url.Action("LinkLoginCallback", "Account"), User.Identity.GetUserId());
        }

        //
        // GET: /Account/LinkLoginCallback
        public async Task<ActionResult> LinkLoginCallback()
        {
            var loginInfo = await AuthenticationManager.GetExternalLoginInfoAsync(XsrfKey, User.Identity.GetUserId());
            if (loginInfo == null)
            {
                return RedirectToAction("Manage", new { Message = ManageMessageId.Error });
            }
            var result = await UserManager.AddLoginAsync(User.Identity.GetUserId(), loginInfo.Login);
            if (result.Succeeded)
            {
                return RedirectToAction("Manage");
            }
            return RedirectToAction("Manage", new { Message = ManageMessageId.Error });
        }

        //
        // POST: /Account/ExternalLoginConfirmation
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ExternalLoginConfirmation(ExternalLoginConfirmationViewModel model, string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Manage");
            }

            if (ModelState.IsValid)
            {
                // Get the information about the user from the external login provider
                var info = await AuthenticationManager.GetExternalLoginInfoAsync();
                if (info == null)
                {
                    return View("ExternalLoginFailure");
                }
                var user = new ApplicationUser() { UserName = model.UserName };
                var result = await UserManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    result = await UserManager.AddLoginAsync(user.Id, info.Login);
                    if (result.Succeeded)
                    {
                        await SignInAsync(user, isPersistent: false);
                        return RedirectToLocal(returnUrl);
                    }
                }
                AddErrors(result);
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        //
        // POST: /Account/LogOff
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            var onlineuser = UserBussiness.GetOnlineUser();
            if (onlineuser.UserName != null)
                Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "LogOut");

            FormsAuthentication.SignOut();
            return RedirectToAction("Login", "Account");
        }

        //
        // GET: /Account/ExternalLoginFailure
        [AllowAnonymous]
        public ActionResult ExternalLoginFailure()
        {
            return View();
        }

        [ChildActionOnly]
        public ActionResult RemoveAccountList()
        {
            var linkedAccounts = UserManager.GetLogins(User.Identity.GetUserId());
            ViewBag.ShowRemoveButton = HasPassword() || linkedAccounts.Count > 1;
            return (ActionResult)PartialView("_RemoveAccountPartial", linkedAccounts);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && UserManager != null)
            {
                UserManager.Dispose();
                UserManager = null;
            }
            base.Dispose(disposing);
        }

        #region Helpers
        // Used for XSRF protection when adding external logins
        private const string XsrfKey = "XsrfId";

        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }

        private async Task SignInAsync(ApplicationUser user, bool isPersistent)
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ExternalCookie);
            var identity = await UserManager.CreateIdentityAsync(user, DefaultAuthenticationTypes.ApplicationCookie);
            AuthenticationManager.SignIn(new AuthenticationProperties() { IsPersistent = isPersistent }, identity);
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        private bool HasPassword()
        {
            var user = UserManager.FindById(User.Identity.GetUserId());
            if (user != null)
            {
                return user.PasswordHash != null;
            }
            return false;
        }

        public enum ManageMessageId
        {
            ChangePasswordSuccess,
            SetPasswordSuccess,
            RemoveLoginSuccess,
            Error
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        private class ChallengeResult : HttpUnauthorizedResult
        {
            public ChallengeResult(string provider, string redirectUri) : this(provider, redirectUri, null)
            {
            }

            public ChallengeResult(string provider, string redirectUri, string userId)
            {
                LoginProvider = provider;
                RedirectUri = redirectUri;
                UserId = userId;
            }

            public string LoginProvider { get; set; }
            public string RedirectUri { get; set; }
            public string UserId { get; set; }

            public override void ExecuteResult(ControllerContext context)
            {
                var properties = new AuthenticationProperties() { RedirectUri = RedirectUri };
                if (UserId != null)
                {
                    properties.Dictionary[XsrfKey] = UserId;
                }
                context.HttpContext.GetOwinContext().Authentication.Challenge(properties, LoginProvider);
            }
        }
        #endregion
        [Authorize(Users = "admin")]
        public ActionResult GroupAccess()
        {
            return View();
        }
        [Authorize(Users = "admin")]
        public ActionResult GroupAccess_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(db.TblGroupAccessTaminKonandeh.Select(p => new GroupAccessTaminKonandehViewModel { GroupAccessTaminKonandehSN = p.GroupAccessTaminKonandehSN, GroupAccessTaminKonandehNO = p.GroupAccessTaminKonandehNO, GroupAccessTaminKonandehDS = p.GroupAccessTaminKonandehDS }).ToDataSourceResult(request));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Users = "admin")]
        public ActionResult GroupAccess(decimal GroupAccessTaminKonandehSN, List<string> ReportName)
        {
            var LastReportName = db.TblDetailAccessReport.Where(p => p.GroupAccessTaminKonandehSN == GroupAccessTaminKonandehSN).Select(p => p.ReportName).ToList();
            foreach (var Report in db.TblDetailAccessReport.Select(p => p.ReportName).Distinct())
            {
                if (LastReportName.Any(p => p == Report) && !ReportName.Any(p => p == Report))
                {
                    var item = db2.TblDetailAccessReport.Where(p => p.GroupAccessTaminKonandehSN == GroupAccessTaminKonandehSN && p.ReportName == Report).FirstOrDefault();
                    db2.TblDetailAccessReport.Remove(item);
                    db2.SaveChanges();
                }
                else if (!LastReportName.Any(p => p == Report) && ReportName.Any(p => p == Report))
                {
                    TblDetailAccessReport newitem = new TblDetailAccessReport();
                    newitem.DetailAccessReportSN = db2.TblDetailAccessReport.Max(p => p.DetailAccessReportSN) + 1;
                    newitem.GroupAccessTaminKonandehSN = GroupAccessTaminKonandehSN;
                    newitem.ReportName = Report;
                    db2.TblDetailAccessReport.Add(newitem);
                    db2.SaveChanges();
                }
            }

            return View();
        }

        [Authorize(Users = "admin")]
        public ActionResult GetReportsOfGroup(decimal GroupAccessTaminKonandehSN)
        {

            return View(GroupAccessTaminKonandehSN);
        }


        [AcceptVerbs(HttpVerbs.Post)]
        [Authorize(Users = "admin")]
        public ActionResult GroupAccess_Create([DataSourceRequest] DataSourceRequest request, GroupAccessTaminKonandehViewModel GA)
        {
            if (GA != null && ModelState.IsValid)
            {
                TblGroupAccessTaminKonandeh newitem = new TblGroupAccessTaminKonandeh();
                newitem.GroupAccessTaminKonandehSN = db.TblGroupAccessTaminKonandeh.Max(p => p.GroupAccessTaminKonandehSN) + 1;
                newitem.GroupAccessTaminKonandehNO = newitem.GroupAccessTaminKonandehSN.ToString();
                newitem.GroupAccessTaminKonandehDS = GA.GroupAccessTaminKonandehDS;
                db.TblGroupAccessTaminKonandeh.Add(newitem);
                db.SaveChanges();
            }

            return Json(new[] { GA }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [Authorize(Users = "admin")]
        public ActionResult GroupAccess_Update([DataSourceRequest] DataSourceRequest request, GroupAccessTaminKonandehViewModel GA)
        {
            if (GA != null && ModelState.IsValid)
            {
                var lastitem = db.TblGroupAccessTaminKonandeh.Find(GA.GroupAccessTaminKonandehSN);
                if (lastitem != null)
                {
                    lastitem.GroupAccessTaminKonandehDS = GA.GroupAccessTaminKonandehDS;
                    lastitem.GroupAccessTaminKonandehNO = GA.GroupAccessTaminKonandehNO;
                    db.Entry(lastitem).State = EntityState.Modified;
                    db.SaveChanges();
                }

            }

            return Json(new[] { GA }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [Authorize(Users = "admin")]
        public ActionResult GroupAccess_Destroy([DataSourceRequest] DataSourceRequest request, GroupAccessTaminKonandehViewModel GA)
        {
            if (GA != null)
            {
                var lastitem = db.TblGroupAccessTaminKonandeh.Find(GA.GroupAccessTaminKonandehSN);
                db.TblGroupAccessTaminKonandeh.Remove(lastitem);
                db.SaveChanges();
            }

            return Json(new[] { GA }.ToDataSourceResult(request, ModelState));
        }

        [Authorize(Users = "admin")]
        public ActionResult DetailAccess()
        {
            var onlineuser = UserBussiness.GetOnlineUser();
            var TaminKonandeh = db.GetTaminKonandeh(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN)
                        .Select(c => new GetTaminKonandeh_Result
                        {
                            TaminKonandehSN = c.TaminKonandehSN,
                            TaminKonandehDs = c.TaminKonandehDs
                        })
                        .OrderBy(e => e.TaminKonandehSN).ToList();
            ViewBag.TaminKonandeh = TaminKonandeh;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Users = "admin")]
        public ActionResult DetailAccess(decimal Taminkonandeh, List<decimal> GroupAccessTaminKonandehSN)
        {
            var LastGAT = db.TblDetailAccessTaminKonandeh.Where(p => p.TaminKonandehSN == Taminkonandeh).Select(p => p.GroupAccessTaminKonandehSN).ToList();
            foreach (var GAT in db.TblGroupAccessTaminKonandeh)
            {
                if (LastGAT.Any(p => p == GAT.GroupAccessTaminKonandehSN) && !GroupAccessTaminKonandehSN.Any(p => p == GAT.GroupAccessTaminKonandehSN))
                {
                    var item = db2.TblDetailAccessTaminKonandeh.Where(p => p.TaminKonandehSN == Taminkonandeh && p.GroupAccessTaminKonandehSN == GAT.GroupAccessTaminKonandehSN).FirstOrDefault();
                    db2.TblDetailAccessTaminKonandeh.Remove(item);
                    db2.SaveChanges();
                }
                else if (!LastGAT.Any(p => p == GAT.GroupAccessTaminKonandehSN) && GroupAccessTaminKonandehSN.Any(p => p == GAT.GroupAccessTaminKonandehSN))
                {
                    TblDetailAccessTaminKonandeh newitem = new TblDetailAccessTaminKonandeh();
                    newitem.DetailAccessTaminKonandehSN = db2.TblDetailAccessTaminKonandeh.Max(p => p.DetailAccessTaminKonandehSN) + 1;
                    newitem.GroupAccessTaminKonandehSN = GAT.GroupAccessTaminKonandehSN;
                    newitem.TaminKonandehSN = Taminkonandeh;
                    db2.TblDetailAccessTaminKonandeh.Add(newitem);
                    db2.SaveChanges();
                }
            }
            var onlineuser = UserBussiness.GetOnlineUser();
            var TaminKonandeh = db.GetTaminKonandeh(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN)
                        .Select(c => new GetTaminKonandeh_Result
                        {
                            TaminKonandehSN = c.TaminKonandehSN,
                            TaminKonandehDs = c.TaminKonandehDs
                        })
                        .OrderBy(e => e.TaminKonandehSN).ToList();
            ViewBag.TaminKonandeh = TaminKonandeh;
            return View();
        }

        [Authorize(Users = "admin")]
        public ActionResult GetTaminKonandehAccess(decimal TaminKonandehSN)
        {

            return View(db.Vw_wrpTaminKonandehLogin.Where(p => p.TaminKonandehSN == TaminKonandehSN).FirstOrDefault());
        }

        [Authorize(Users = "admin")]
        public ActionResult DetailAccessReport()
        {
            return View();
        }

        [Authorize(Users = "admin")]
        public ActionResult DetailAccessReport_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(db.TblDetailAccessReport.Select(p => new DetailAccessReportViewModel
            {
                DetailAccessReportSN = p.DetailAccessReportSN,
                GroupAccessTaminKonandehSN = p.GroupAccessTaminKonandehSN,
                ReportName = p.ReportName
            })
                .ToDataSourceResult(request));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [Authorize(Users = "admin")]
        public ActionResult DetailAccessReport_Create([DataSourceRequest] DataSourceRequest request, DetailAccessReportViewModel DAR)
        {
            if (DAR != null && ModelState.IsValid)
            {
                TblDetailAccessReport newitem = new TblDetailAccessReport();
                newitem.DetailAccessReportSN = db.TblDetailAccessReport.Max(p => p.DetailAccessReportSN) + 1;
                newitem.GroupAccessTaminKonandehSN = DAR.GroupAccessTaminKonandehSN;
                newitem.ReportName = DAR.ReportName;
                db.TblDetailAccessReport.Add(newitem);
                db.SaveChanges();
            }

            return Json(new[] { DAR }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [Authorize(Users = "admin")]
        public ActionResult DetailAccessReport_Update([DataSourceRequest] DataSourceRequest request, DetailAccessReportViewModel DAR)
        {
            if (DAR != null && ModelState.IsValid)
            {
                var lastitem = db.TblDetailAccessReport.Find(DAR.DetailAccessReportSN);
                if (lastitem != null)
                {
                    lastitem.GroupAccessTaminKonandehSN = DAR.GroupAccessTaminKonandehSN;
                    lastitem.ReportName = DAR.ReportName;
                    db.Entry(lastitem).State = EntityState.Modified;
                    db.SaveChanges();
                }

            }

            return Json(new[] { DAR }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [Authorize(Users = "admin")]
        public ActionResult DetailAccessReport_Destroy([DataSourceRequest] DataSourceRequest request, DetailAccessReportViewModel DAR)
        {
            if (DAR != null)
            {
                var lastitem = db.TblDetailAccessReport.Find(DAR.DetailAccessReportSN);
                db.TblDetailAccessReport.Remove(lastitem);
                db.SaveChanges();
            }

            return Json(new[] { DAR }.ToDataSourceResult(request, ModelState));
        }


        [Authorize(Users = "admin")]
        public ActionResult SetTaminKonandehLoginUser()
        {

            var TaminKonandeh = db.GetTaminKonandeganWithNoLoginUser().OrderBy(p => p.TaminKonandehSN)
                        .Select(c => new GetTaminKonandeh_Result
                        {
                            TaminKonandehSN = c.TaminKonandehSN,
                            TaminKonandehDs = c.TaminKonandehDs
                        })
                        .OrderBy(e => e.TaminKonandehDs).ToList();
            ViewBag.TaminKonandeh = TaminKonandeh;
            return View();
        }

        [Authorize(Users = "admin")]
        public ActionResult SetTaminKonandehLoginUser_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(db.Vw_wrpTaminKonandehLogin.Select(p => new TaminKonandehLoginViewModel
            {
                TaminKonandehLoginSN = p.TaminKonandehLoginSN,
                TaminKonandehSN = p.TaminKonandehSN,
                TaminKonandehNo = p.TaminKonandehNo,
                TaminKonandehDs = p.TaminKonandehDs,
                UserName = p.UserName,
                Password = p.Password,
                LPasswordTag = p.LPasswordTag,
                FlagAdmin = p.FlagAdmin,
                PasswordEn = p.PasswordEn,
                UserType = p.UserType,
                SpecialUser = p.SpecialUser,
                VahedeTejariSN = p.VahedeTejariSN
            }).ToDataSourceResult(request));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [Authorize(Users = "admin")]


        public ActionResult SetTaminKonandehLoginUser_Create([DataSourceRequest] DataSourceRequest request, Vw_wrpTaminKonandehLogin DAR)
        {
            if (DAR != null && ModelState.IsValid)
            {
                wrpTaminKonandehLogin newitem = new wrpTaminKonandehLogin();
                newitem.TaminKonandehLoginSN = db.Vw_wrpTaminKonandehLogin.Max(p => p.TaminKonandehLoginSN) + 1;
                var lastitem = db.Vw_wrpTaminKonandehLogin.Where(p => p.TaminKonandehSN == DAR.TaminKonandehSN).Select(p => p.TaminKonandehDs).FirstOrDefault();
                if (lastitem != null)
                {
                    string ERR = string.Format("{0} قبلا تعریف شده است", lastitem);
                    ModelState.AddModelError("", ERR);
                }
                else
                {
                    newitem.TaminKonandehSN = DAR.TaminKonandehSN;
                    newitem.UserName = DAR.UserName;
                    newitem.Password = DAR.Password;
                    newitem.FlagAdmin = DAR.FlagAdmin;
                    db.wrpTaminKonandehLogin.Add(newitem);
                    db.SaveChanges();

                }
            }

            return Json(new[] { DAR }.ToDataSourceResult(request, ModelState));

        }

        [AcceptVerbs(HttpVerbs.Post)]
        [Authorize(Users = "admin")]
        public ActionResult SetTaminKonandehLoginUser_Update([DataSourceRequest] DataSourceRequest request, Vw_wrpTaminKonandehLogin DAR)
        {
            if (DAR != null && ModelState.IsValid)
            {
                var lastitem = db.wrpTaminKonandehLogin.Find(DAR.TaminKonandehLoginSN);
                if (lastitem != null)
                {
                    lastitem.TaminKonandehLoginSN = DAR.TaminKonandehLoginSN;
                    lastitem.UserName = DAR.UserName;
                    lastitem.Password = DAR.Password;
                    lastitem.FlagAdmin = DAR.FlagAdmin;
                    db.Entry(lastitem).State = EntityState.Modified;
                    db.SaveChanges();
                }

            }

            return Json(new[] { DAR }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [Authorize(Users = "admin")]
        public ActionResult SetTaminKonandehLoginUser_Destroy([DataSourceRequest] DataSourceRequest request, Vw_wrpTaminKonandehLogin DAR)
        {
            if (DAR != null)
            {
                var lastitem = db.wrpTaminKonandehLogin.Find(DAR.TaminKonandehLoginSN);
                db.wrpTaminKonandehLogin.Remove(lastitem);
                db.SaveChanges();
            }

            return Json(new[] { DAR }.ToDataSourceResult(request, ModelState));
        }

    }
}