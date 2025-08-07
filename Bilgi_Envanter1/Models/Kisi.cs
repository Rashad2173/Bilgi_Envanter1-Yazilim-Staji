using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Bilgi_Envanter1.Models
{
    public class Kisi
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Ad alanı boş bırakılamaz.")]
        public string Ad { get; set; }

        [Required(ErrorMessage = "Konum alanı boş bırakılamaz.")]
        public int KonumID { get; set; }

        [ForeignKey("KonumID")]
        public Konum? Konum { get; set; }  // ❗️Nullable yap — çünkü formdan gelmeyecek

        [Required(ErrorMessage = "Birim alanı boş bırakılamaz.")]
        public int BirimID { get; set; }

        [ForeignKey("BirimID")]
        public Birim? Birim { get; set; }  // ❗️Nullable yap — çünkü formdan gelmeyecek
        [Required]
        public bool Aktivmi { get; set; } = true; // Varsayılan olarak aktif olsun

    }
}