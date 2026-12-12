using System.ComponentModel.DataAnnotations;

namespace Suppliers.Models
{
    public class ExternalLoginConfirmationViewModel
    {
        [Required]
        [Display(Name = "User name")]
        public string UserName { get; set; }
    }

    public class ManageUserViewModel
    {
        
        [Required(ErrorMessage = "لطفا {0} راوارد نمائید")]
        [DataType(DataType.Password)]
        [Display(Name = "Current password")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "لطفا {0} راوارد نمائید")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "New password")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm new password")]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage ="لطفا {0} راوارد نمائید")]
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "لطفا {0} راوارد نمائید")]
        [DataType(DataType.Password)]
        [Display(Name = "رمز عبور")]
        public string Password { get; set; }

        [Display(Name = "مرا به خاطر بسپار")]
        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "لطفا {0} راوارد نمائید")]
        [Display(Name = "کد کاربری")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "لطفا {0} راوارد نمائید")]
        [DataType(DataType.Password)]
        [Display(Name = "رمز عبور قبلی")]
        public string OldPassword { get; set; }


        [Required(ErrorMessage = "لطفا {0} راوارد نمائید")]
        [StringLength(100, ErrorMessage = "رمز عبور حداقل باید ۶ کرکتر باشد.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "رمز عبور جدید")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "تایید رمز عبور جدید")]
        [Compare("Password", ErrorMessage = "رمز عبور وارد شده با رمز عبور جدید مطابقت ندارد")]


        public string ConfirmPassword { get; set; }

    }
}
