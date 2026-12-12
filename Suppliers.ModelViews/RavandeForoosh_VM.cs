using Suppliers.Common;
using System;
namespace Suppliers.ModelViews
{
    public class RavandeForoosh_VM
    {
        public long ID { get; set; }
        public bool IsSum { get; set; }
        public string SodoorDate { get; set; } = string.Empty;
        public string DateBySlash => SodoorDate.AddSlashToDateString();
        public string TaminKonandeDS { get; set; }
        public Nullable<decimal> VahedeTejariSN { get; set; }
        public string VahedeTejariDs { get; set; }
        public Nullable<decimal> KalaSN { get; set; }
        public string KalaNo { get; set; }
        public string KalaDs { get; set; }
        public Nullable<long> ForushKhaleseRuz { get; set; }
        public Nullable<double> TedadeKhaleseRuz { get; set; }
        public Nullable<double> MojudiEmrooz { get; set; }
        public Nullable<double> ForoshVazni { get; set; }
        public Nullable<double> MojodiVazni { get; set; }
        public Nullable<decimal> MeghdareVaredeh { get; set; }
        public Nullable<decimal> Meghdaresadereh { get; set; }
        public Nullable<decimal> MojoodiRooz { get; set; }
        public Nullable<decimal> TaminKonandeSN { get; set; }
        public Nullable<double> MojudiEmrooz_Shoab { get; set; }
        public Nullable<double> MojudiEmrooz_Kol { get; set; }
        public Nullable<double> MojodiVazni_Kol { get; set; }
        public Nullable<double> MojodiVazni_Shoab { get; set; }
        public Nullable<double> KartoneKhaleseRuz { get; set; }
        public Nullable<double> MojudiEmroozKarton { get; set; }
        public Nullable<double> MojudiEmrooz_KolKarton { get; set; }
        /// <summary>
        ///مقادیر مربوط به جوایز فاکتور 
        /// </summary>
        public Nullable<decimal> TedadJayezeFactor { get; set; }
        public Nullable<long> RialJayezefactor { get; set; }
        public Nullable<decimal> KartonJayezefactor { get; set; }
        /// <summary>
        /// مقادیر مربوط به حواله نمونه فاکتور
        /// </summary>
        public Nullable<long> RialHavalehNemmoneh { get; set; }
        public Nullable<decimal> TedadHavalehNemmoneh { get; set; }
        public Nullable<decimal> KartonHavalehNemmoneh { get; set; }

        public Nullable<long> MojoodiRooz_Kol { get; set; }
        public Nullable<decimal> MojoodiRoozKarton_Kol { get; set; }
        public Nullable<long> MojoodiRoozRial_Kol { get; set; }
    }
    public  class MojoodiParsDaroo_VM
    {
        public decimal KalaSN { get; set; }
        public Nullable<decimal> TaminKonandehSn { get; set; }
        public string kalano { get; set; }
        public string KalaDs { get; set; }
        public string KalaLatinDs { get; set; }
        public string MahiatKalaDS { get; set; }
        public string VahedeSanjeshDs { get; set; }
        public Nullable<decimal> Mojoodi { get; set; }
        public string TimeMojoodi { get; set; }
    }
    public  class TaminKonandehLogin_VM
    {
        public decimal TaminKonandehLoginSN { get; set; }
        public decimal TaminKonandehSN { get; set; }
        public string TaminKonandehDs { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool LPasswordTag { get; set; }
        public Nullable<bool> FlagAdmin { get; set; }
        public string TaminKonandehNo { get; set; }
        public byte[] PasswordEn { get; set; }
        public Nullable<byte> UserType { get; set; }
        public Nullable<decimal> VahedeTejariSN { get; set; }
        public Nullable<bool> SpecialUser { get; set; }
    }
    public class LoginRewsult_VM
    {
        public string UserName { get; set; }
        public string TaminKonandehDs { get; set; }
        public decimal TaminKonandehSN { get; set; }
        public decimal TaminKonandehLoginSN { get; set; }
        public bool IsAdmin { get; set; }
        public bool UserStatus { get; set; }
        public string Password { get; set; }
    }
    public class chart
    {
        public decimal Forush { get; set; }
        public string VahedeTejariDs { get; set; }
        public decimal MojudiRiali { get; set; }
    }

}
