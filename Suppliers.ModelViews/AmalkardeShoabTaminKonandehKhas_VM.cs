using System;


namespace Suppliers.ModelViews
{
    public class AmalkardeShoabTaminKonandehKhas_VM
    {
        public string VahedeTejariDs { get; set; }
        public decimal Forush { get; set; }
        public decimal TedadeForush { get; set; }
        public int Takhfif { get; set; }
        public decimal Mojudi { get; set; }
        public decimal MojudiRiali { get; set; }
        public decimal MablagheMah { get; set; }
        public decimal TedadeMah { get; set; }
        public Nullable<int> TedadeForushKarton { get; set; }
        public Nullable<int> MojudiKarton { get; set; }
        public Nullable<int> TedadeKartonMah { get; set; }
        public bool IsSumRow { get; set; }
    }
    public class ForooshMojoodiKala_VM
    {
       
        public bool isSumRow { get; set; }
        public string KalaDs { get; set; }
        public string KalaNo { get; set; }
        public decimal Forush { get; set; }
        public decimal TedadeForush { get; set; }
        public int Takhfif { get; set; }
        public decimal Mojudi { get; set; }
        public decimal MojudiRiali { get; set; }
        public decimal MablagheMah { get; set; }
        public decimal TedadeMah { get; set; }
        public decimal TedadKartonForoosh { get; set; }
        public decimal MojudiKarton { get; set; }
        public decimal TedadKartonMah { get; set; }
    }
    public class ForooshMojoodiKalaShoab_VM
    {
        public bool isSumRow { get; set; }
        public string VahedeTejariDs { get; set; }
        public string KalaDs { get; set; }
        public string KalaNo { get; set; }
        public decimal MablagheSal { get; set; }
        public decimal TedadeSal { get; set; }
        public decimal MablagheMah { get; set; }
        public decimal TedadeMah { get; set; }
        public decimal Mojodi { get; set; }
        public decimal MojudiRiali { get; set; }
        public decimal TedadKartonSal { get; set; }
        public decimal TedadKartonMah { get; set; }
        public decimal MojodiKarton { get; set; }
    }
    public partial class ForooshMojoodiKalaShoabMahaneh_VM
    {
        public bool  IsSumRow { get; set; }
        public string VahedeTejariDs { get; set; }
        public string KalaDs { get; set; }
        public string KalaNo { get; set; }
        public Nullable<decimal> ForushNakhaleseSal { get; set; }
        public Nullable<decimal> TedadeNakhaleseSal { get; set; }
        public Nullable<decimal> TedadekhaleseSal { get; set; }
        public Nullable<decimal> ForushKhaleseSal { get; set; }
        public Nullable<decimal> ForushNakhaleseMah { get; set; }
        public Nullable<decimal> TedadeNakhaleseMah { get; set; }
        public Nullable<decimal> TedadekhaleseMah { get; set; }
        public Nullable<decimal> ForushKhaleseMah { get; set; }
        public Nullable<decimal> Mojudi { get; set; }
        public Nullable<decimal> MojudiRiali { get; set; }
        public Nullable<decimal> TedadBudget { get; set; }
        public Nullable<decimal> RialBudget { get; set; }
        public string MahDs { get; set; }
    
    }
    public class Sal_VM
    {
        public int SalCode { get; set; }
        public string SalDs { get; set; }
        public byte[] TimeStamp { get; set; }
    }
    public class Mah_VM
    {
        public int MahCode { get; set; }
        public string MahDs { get; set; }
        public byte[] TimeStamp { get; set; }
    }
    public class NoeAsnaf_VM
    {
        public decimal NoeAsnafSN { get; set; }
        public string NoeAsnafDs { get; set; }
    }
    public class AmalkardeKalayeeMoshtarian_VM
    {
        public long ID { get; set; }
        public bool IsSumRow { get; set; }
        public Nullable<int> Tarikh { get; set; }
        public Nullable<decimal> MoshtariSN { get; set; }
        public string Moshtarino { get; set; }
        public string MoshtariDs { get; set; }
        public string Tel { get; set; }
        public string Address { get; set; }
        public string ShopName { get; set; }
        public string NoeAsnafDs { get; set; }
        public string AsnafDs { get; set; }
        public Nullable<decimal> TaminKonandeSN { get; set; }
        public string Taminkonandeno { get; set; }
        public string TaminkonandeDs { get; set; }
        public string VahedeTejariDs { get; set; }
        public string Kalano { get; set; }
        public string Kalads { get; set; }
        public Nullable<int> GenericCode { get; set; }
        public string KalaLatinDs { get; set; }
        public string NoeMahsoolDs { get; set; }
        public Nullable<decimal> LastTedadAjza { get; set; }
        public string VahedeSanjeshDs { get; set; }
        public Nullable<decimal> ForusheKhales { get; set; }
        public Nullable<decimal> TedadeForusheKhales { get; set; }
        public Nullable<decimal> TedadeForusheKhales_Kilo { get; set; }
        public decimal ForusheNakhales { get; set; }
        public decimal TedadeForusheNakhales { get; set; }
        public decimal Takhfif { get; set; }
        public decimal MarjueieForush { get; set; }
        public decimal TedadeMarjueieForush { get; set; }
        public decimal BargashtiyeTakhfifForush { get; set; }
        public decimal MarjueieToziei { get; set; }
        public decimal TedadeMarjueieToziei { get; set; }
        public decimal BargashtiyeTakhfifToziei { get; set; }
        public decimal MarjueieSlahi { get; set; }
        public decimal TedadeMarjueieSlahi { get; set; }
        public decimal BargashtiyeMarjueieSlahi { get; set; }
        public string Ostan { get; set; }
        public string city { get; set; }
        public string Mantagheh { get; set; }
        public Nullable<decimal> NoeAsnafSN { get; set; }
        public Nullable<int> Sal { get; set; }
        public Nullable<int> Mah { get; set; }
        public Nullable<decimal> VahedeTejariSN { get; set; }
        public string GLN { get; set; }
       
    }
    public class TaghirNerkh_Web_VM
    {
        public double ID { get; set; }
        public Nullable<decimal> TaminVahedeTejariSN { get; set; }
        public string TaminVahedeTejariDs { get; set; }
        public Nullable<decimal> KalaSN { get; set; }
        public string kalano { get; set; }
        public string KalaDs { get; set; }
        public string TarikhNerkhKharid { get; set; }
        public string TarikhNerkhForoosh { get; set; }
        public Nullable<decimal> NerkhKharid { get; set; }
        public Nullable<decimal> NerkhForoosh { get; set; }
        public Nullable<decimal> NerkhMasrafKonandeh { get; set; }
        public string IRC { get; set; }
        public string GTIN { get; set; }
    }
    public class ForooshForTaminKonandeh_WS_VM
    {
        
        public decimal UniqueID { get; set; }
        public bool IsSumRow { get; set; }
        public string ProviderName { get; set; }
        public string FactorID { get; set; }
        public string FactorDate { get; set; }
        public decimal Quantity { get; set; }
        public Nullable<decimal> Price { get; set; }
        public string RecordType { get; set; }
        public Nullable<bool> IsPrize { get; set; }
        public string BatchNumber { get; set; }
        public string ExpireDate { get; set; }        
        public string CenterName { get; set; }
        public string CityName { get; set; }
        public string CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustomerTel { get; set; }
        //public string Address { get; set; }
        //public string RegionalMunicipality { get; set; }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        //public string VisitorID { get; set; }
        public string VisitorName { get; set; }
        
    }
    public class KalaMojoodiEnghezaDate_VM
    {
        public int KalaMojoodiEnghezaDateSN { get; set; }
        public Nullable<decimal> VahedeTejariSN { get; set; }
        public string VahedeTejariDs { get; set; }
        public decimal KalaSn { get; set; }
        public string KalaNO { get; set; }
        public string KalaDS { get; set; }
        public Nullable<decimal> KalaPhizikiSN { get; set; }
        public string ShomarehRahgiri { get; set; }
        public string EnghezaDate { get; set; }
        public Nullable<decimal> GorooheKalaSN { get; set; }
        public string GorooheKalaDs { get; set; }
        public Nullable<decimal> NoeMahsoolSN { get; set; }
        public string NoeMahsoolDS { get; set; }
        public Nullable<decimal> TaminKonandehSN { get; set; }
        public string TaminKonandehDS { get; set; }
        public Nullable<decimal> NoeVahedeTejariSN { get; set; }
        public string NoeVahedeTejariDs { get; set; }
        public Nullable<long> RoozTaEngheza { get; set; }
        public Nullable<decimal> Mojoodi { get; set; }
        public string TarikhVaredeh { get; set; }
        public string OCR { get; set; }
        public Nullable<int> TedadAjza { get; set; }
        public Nullable<decimal> NerkhForoosh { get; set; }
        public Nullable<decimal> NerkhKharid { get; set; }
        public Nullable<decimal> MojoodiNerkhForoosh { get; set; }
        public Nullable<decimal> MojoodiNerkhKharid { get; set; }
    }
    public class BeroozRasani_VM
    {
        public Nullable<decimal> ServerKeyID { get; set; }
        public string ServerName { get; set; }
        public Nullable<decimal> DataBaseSN { get; set; }
        public string DataBaseName { get; set; }
        public Nullable<decimal> VahedeTejariSN { get; set; }
        public string VahedeTejariNo { get; set; }
        public string VahedeTejariDs { get; set; }
        public string LastDate { get; set; }
        public string LastTime { get; set; }
        public long ID { get; set; }
        public Nullable<bool> IsShow { get; set; }
    }
}
