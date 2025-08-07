using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Bilgi_Envanter1.Models
{
    public class Birim
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Birim Adı boş bırakılamaz")]
        public string BirimAdi { get; set; }

        [Required(ErrorMessage = "Konum seçimi zorunludur")]
        public int KonumID { get; set; }

        [ForeignKey("KonumID")]
        public Konum? Konum { get; set; } // 🛠️ burası önemli
    }

}
