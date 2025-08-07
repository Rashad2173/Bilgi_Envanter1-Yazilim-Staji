using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bilgi_Envanter1.Models
{
    public class Oem
    {
        [Key] public int ID { get; set; }

        [Required(ErrorMessage = "İsim boş bırakılamaz")]
        public string Isim { get; set; } = null!;

        public string? SeriNo { get; set; }

        /* ---------- opsiyonel ilişki ---------- */
        [ForeignKey(nameof(Urun))]
        public int? UrunID { get; set; }        //  int? → null olabilir
        public Urun? Urun { get; set; }        //  navigation nullable
    }
}
