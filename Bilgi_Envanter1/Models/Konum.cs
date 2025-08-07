using System.ComponentModel.DataAnnotations;

namespace Bilgi_Envanter1.Models
{
    public class Konum
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Konum adı gereklidir.")]
        public string KonumAdi { get; set; }
    }
}
