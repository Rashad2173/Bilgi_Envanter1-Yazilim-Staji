using System.ComponentModel.DataAnnotations;

namespace Bilgi_Envanter1.Models
{
    public class Admin
    {
        [Key] // Opsiyonel ama iyi bir alışkanlık
        public int ID { get; set; }

        [Required(ErrorMessage = "İsim boş bırakılamaz")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Şifre boş bırakılamaz")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
