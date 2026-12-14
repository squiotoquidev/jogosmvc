using System.ComponentModel.DataAnnotations;

namespace JogosMVC.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "O e-mail é obrigatório")]
        [EmailAddress(ErrorMessage = "Informe e-mail válido")]
        [StringLength(150)]
        public string Email { get; set; }

        [Display(Name = "Senha")]
        [Required(ErrorMessage = "A senha é obrigatória.")]
        [StringLength(100)]
        public string Senha { get; set; }
    }
}
