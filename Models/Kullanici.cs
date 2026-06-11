using System.ComponentModel.DataAnnotations;

namespace FreelanceIsPazaryeri.Models
{
    public class Kullanici
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Sifre { get; set; }

        [Required]
        public string Rol { get; set; } = "Musteri";

        [Display(Name = "Bakiye")]
        public decimal Bakiye { get; set; } = 0;

        public ICollection<Ilan>? Ilanlar { get; set; }
        public ICollection<Siparis>? Siparisler { get; set; }
    }
}
