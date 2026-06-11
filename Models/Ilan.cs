using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FreelanceIsPazaryeri.Models
{
    public class Ilan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int KullaniciId { get; set; }

        [ForeignKey("KullaniciId")]
        public Kullanici? Kullanici { get; set; }

        [Required]
        [Display(Name = "Başlık")]
        public string Baslik { get; set; }

        [Required]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; }

        [Required]
        [Display(Name = "Fiyat")]
        [Range(0, double.MaxValue)]
        public decimal Fiyat { get; set; }

        [Display(Name = "Teslim Süresi")]
        public string TeslimSuresi { get; set; }

        [Required]
        public string Kategori { get; set; }

        [Display(Name = "Yayında mı?")]
        public bool YayindaMi { get; set; } = true;
    }
}
