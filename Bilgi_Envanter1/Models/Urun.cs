using System;
using System.ComponentModel.DataAnnotations;

namespace Bilgi_Envanter1.Models
{
    public class Urun
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Ürün Adı boş bırakılamaz")]
        public string UrunAdi { get; set; }

        [Required(ErrorMessage = "Seri Numarası boş bırakılamaz")]
        public string SeriNo { get; set; }

        public bool CalisiyorMu { get; set; } = true; // Ürün Durumu

        public bool BostaMi { get; set; } = true;

        public int ServiseGidisSayisi { get; set; } = 0;

        public DateTime EklenmeTarihi { get; set; } = DateTime.Now;

        public string EkleyenAdmin { get; set; }
        public string? ArizaSebebi { get; set; }

        public ICollection<Oem> Oemler { get; set; } = [];


        public int AtamaSayisi { get; set; } = 0;

        [Required(ErrorMessage = "Ürün Durumu seçilmelidir")]
        [RegularExpression("Çalışıyor|Serviste|Kullanım Dışı", ErrorMessage = "Geçersiz ürün durumu")]
        public string UrunDurumu
        {
            get => _urunDurumu;
            set
            {
                _urunDurumu = value;
                if (value == "Kullanım Dışı")
                {
                    CalisiyorMu = false;
                }
                else
                {
                    CalisiyorMu = true;
                }
            }
        }

        private string _urunDurumu = "Çalışıyor";
    }
}
