using System.ComponentModel.DataAnnotations;

namespace Servis360.Web.ViewModels;

public sealed class CustomerForm
{
    [Display(Name = "Ad"), Required(ErrorMessage = "Ad zorunludur."), StringLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
    public string FirstName { get; set; } = "";

    [Display(Name = "Soyad"), Required(ErrorMessage = "Soyad zorunludur."), StringLength(100, ErrorMessage = "Soyad en fazla 100 karakter olabilir.")]
    public string LastName { get; set; } = "";

    [Display(Name = "E-posta"), EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin."), StringLength(254, ErrorMessage = "E-posta en fazla 254 karakter olabilir.")]
    public string? Email { get; set; }

    [Display(Name = "Telefon"), StringLength(30, ErrorMessage = "Telefon en fazla 30 karakter olabilir.")]
    public string? Phone { get; set; }
}

public sealed class VehicleForm
{
    [Display(Name = "Araç sahibi"), Required(ErrorMessage = "Bir müşteri seçin.")]
    public long? CustomerId { get; set; }

    [Display(Name = "Plaka"), Required(ErrorMessage = "Plaka zorunludur."),
        RegularExpression("[A-Za-z0-9]{1,15}", ErrorMessage = "Plakayı boşluksuz, en fazla 15 Latin harfi ve rakamla girin.")]
    public string LicensePlate { get; set; } = "";

    [Display(Name = "Marka"), Required(ErrorMessage = "Marka zorunludur."), StringLength(100, ErrorMessage = "Marka en fazla 100 karakter olabilir.")]
    public string Make { get; set; } = "";

    [Display(Name = "Model"), Required(ErrorMessage = "Model zorunludur."), StringLength(100, ErrorMessage = "Model en fazla 100 karakter olabilir.")]
    public string Model { get; set; } = "";

    [Display(Name = "Model yılı"), Required(ErrorMessage = "Model yılı zorunludur."),
        Range(1886, 9999, ErrorMessage = "Model yılı 1886 ile 9999 arasında olmalıdır.")]
    public short? ModelYear { get; set; }
}
