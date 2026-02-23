using System.ComponentModel.DataAnnotations;

namespace KullaniciKayitProjesi.Models;

public class UptimeViewModel
{
    [Required(ErrorMessage = "Domain/IP alanı zorunludur")]
    public string Domain { get; set; } = string.Empty;

    [Required(ErrorMessage = "İsim alanı zorunludur")]
    public string Isim { get; set; } = string.Empty;
} 