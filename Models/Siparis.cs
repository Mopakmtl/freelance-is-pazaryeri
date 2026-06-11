using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FreelanceIsPazaryeri.Models
{
    public class Siparis
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IlanId { get; set; }

        [ForeignKey("IlanId")]
        public Ilan? Ilan { get; set; }

        [Required]
        public int MusteriId { get; set; }

        [ForeignKey("MusteriId")]
        public Kullanici? Musteri { get; set; }

        [Required]
        [Display(Name = "Sipariş Tarihi")]
        public DateTime SiparisTarihi { get; set; } = DateTime.Now;

        [Required]
        public string Durum { get; set; } = "Beklemede";
    }
}
