using System;
using Suppliers.Common;
namespace Suppliers.ModelViews
{
    public class ForooshMojodi_Codegeneric_Result_VM
    {
        public string TaminKonandeDS { get; set; }
        public bool IsSumRow { get; set; }
        public string VahedeTejariDs { get; set; }
        public Nullable<int> GenericCode { get; set; }
        public string KalaLatinDs { get; set; }
        public string KalaDs { get; set; }
        public string KalaNo { get; set; }
        public decimal TedadeSal { get; set; }
        public decimal Mojodi { get; set; }
    }
    public class ForooshPakhshKala_VM
    {
        public long ID { get; set; }
        public decimal VahedetejariSN { get; set; }
        public string VahedetejariDs { get; set; }
        public string factorDate { get; set; }
        public string PakhshDate { get; set; }
        public decimal KalaSN { get; set; }
        public string KalaDs { get; set; }
        public string KalaNo { get; set; }
        public string TaminKonandeDS { get; set; }
        public Nullable<decimal> TaminKonandeSN { get; set; }
        public decimal TedadForoosh { get; set; }
        public decimal kartonForoosh { get; set; }
        public decimal RialForoosh { get; set; }
        public string UpDateTime { get; set; }
    }
    public class MojoodiForTaminKonandeh_WS_VM
    {
        public long ID { get; set; }
        public bool IsSumRow { get; set; }
        public string Tarikh { get; set; }
        public string DateWithSlash => Tarikh.AddSlashToDateString();
        public Nullable<decimal> VahedetejariSN { get; set; }
        public string VahedetejariDS { get; set; }
        public string TaminKonandehDS { get; set; }
        public Nullable<decimal> TaminKonandehSN { get; set; }
        public string KalaNO { get; set; }
        public string KalaDS { get; set; }
        public string ShomarehRahgiri { get; set; }
        public string EnghezaDate { get; set; }
        public decimal KalaSN { get; set; }
        public decimal Mojoodi { get; set; }
        public decimal MojoodiZayeat { get; set; }
        public decimal MojoodiDarRah { get; set; }
        public int MojoodiLock { get; set; }
        public Nullable<decimal> MojoodiRiali { get; set; }
        public string UpdateTime { get; set; }
        public Nullable<long> UniqueID { get; set; }
        public byte[] TimeStamp { get; set; }
    }
    public class ForooshMojoodi_ForWS_VM
    {
        public string ProviderName { get; set; }
        public string ProductID { get; set; }
        public bool IsSumRow { get; set; }
        public string ProductName { get; set; }
        public Nullable<decimal> TedadForooshkhales { get; set; }
        public Nullable<long> RialForooshkhales { get; set; }
        public decimal TedadMojoodi { get; set; }
        public Nullable<long> RialMojoodi { get; set; }
        public Nullable<decimal> Tedadprize { get; set; }
        public decimal TedadMarjoo { get; set; }
    }
}
