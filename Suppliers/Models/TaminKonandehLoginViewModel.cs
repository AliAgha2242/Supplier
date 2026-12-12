using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Suppliers.Models
{
    public class TaminKonandehLoginViewModel
    {
      public decimal  TaminKonandehLoginSN { get; set; }
        public decimal TaminKonandehSN { get; set; }
        public string TaminKonandehNo { get; set; }
        public string TaminKonandehDs { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool LPasswordTag { get; set; }
        public Nullable< bool>  FlagAdmin { get; set; }
        public byte[] PasswordEn { get; set; }
        public byte? UserType { get; set; }
        public bool? SpecialUser { get; set; }
        public decimal? VahedeTejariSN { get; set; }






    }
}