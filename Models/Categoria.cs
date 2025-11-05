using System.ComponentModel.DataAnnotations;

namespace ControleDeLivro.Models
{
    public class Categoria
    {
        [Required]
        [Display(Name = "ID")]
        public int Id { get; set; }
        [MaxLength(100)]
        [Display(Name = "Nome da Categoria")]
        public string Name { get; set; }
    }
}
