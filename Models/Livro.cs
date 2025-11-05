using System.ComponentModel.DataAnnotations;

namespace ControleDeLivro.Models
{

    public class Livro
    {
        [Required]
        [Display(Name = "ID")]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        [Display(Name = "Título")]
        public string Title { get; set; }
        [Required]
        [MaxLength(100)]
        [Display(Name = "Autor")]
        public string Author { get; set; }
        [Required]
        [Range(1000, 2030)]
        [Display(Name = "Ano Publicado")]
        public int PublishedYear { get; set; }
        [Required]
        [Display(Name = "Quantidade")]
        public int Amount { get; set; }

        [Required]
        [Display(Name = "Id da Categoria")]
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
    }
}
