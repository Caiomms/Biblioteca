using System.ComponentModel.DataAnnotations;

namespace BibliotecaMvc.Models {
    public class Livro {
        public int LivroId { get; set; }

        [Required(ErrorMessage = "O título é obrigatório.")]
        public string Titulo { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "O número de páginas deve ser maior que zero.")]
        public int Paginas { get; set; }

        [Range(1, 9999, ErrorMessage = "Ano de publicação inválido.")]
        public int AnoPublicacao { get; set; }

        // Chave estrangeira (relacionamento com Autor)
        [Display(Name = "Autor")]
        public int AutorId { get; set; }

        public Autor? Autor { get; set; }  
    }
}
