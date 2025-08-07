using Bilgi_Envanter1.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Bilgi_Envanter1.Models { 
public class Depo
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int AdminID { get; set; }

        [ForeignKey("AdminID")]
        public Admin Admin { get; set; }
        [Required]
        public int UrunID { get; set; }

        [ForeignKey("UrunID")]
        public Urun Urun { get; set; }

        public int? KisiID { get; set; }

        [ForeignKey(nameof(KisiID))]
        public Kisi? Kisi { get; set; }

        [Required(ErrorMessage = "Adet boş bırakılamaz")]
        public int Adet { get; set; }

        [Required(ErrorMessage = "Seri Numarası boş bırakılamaz")]
        public string SeriNo { get; set; }

        public DateTime? Tarih { get; set; } = DateTime.Now;

        public bool Aktivmi { get; set; }

        public int? OncekiKisiID { get; set; }

        [ForeignKey("OncekiKisiID")]
        public Kisi? OncekiKisi { get; set; }


        // (Alternatif olarak) ürün depodan çıktıysa
        public bool DepodanMi { get; set; } = false;
    }
}

