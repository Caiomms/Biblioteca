using System.ComponentModel.DataAnnotations;

namespace BibliotecaMvc.Models {
    public class Autor {
        public int AutorId { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A nacionalidade é obrigatória.")]
        [StringLength(50, ErrorMessage = "A nacionalidade deve ter no máximo 50 caracteres.")]
        public string Nacionalidade { get; set; } = string.Empty;

        // Relacionamento: um autor pode ter vários livros
        public ICollection<Livro> Livros { get; set; } = new List<Livro>();
    }
}
