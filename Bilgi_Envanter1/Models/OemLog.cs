    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace Bilgi_Envanter1.Models
    {
        public class OemLog
        {
            [Key]
            public int ID { get; set; }

            public int OemID { get; set; }
            public Oem Oem { get; set; }

            public int? UrunID { get; set; } // ✅ Nullable yapıldı
            public Urun? Urun { get; set; }

            public string YapilanIslem { get; set; } // "Eklendi", "Çıkarıldı" gibi

            public string Admin { get; set; }

            public DateTime Tarih { get; set; } = DateTime.Now;
        }
    }
