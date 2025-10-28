using System.ComponentModel.DataAnnotations;

namespace BibliotecaMvc.Models {
    public class Autor {
        public int AutorId { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A nacionalidade é obrigatória.")]
        [StringLength(50)]
        public string Nacionalidade { get; set; } = string.Empty;

        // Relacionamento: um autor pode ter vários livros
        public ICollection<Livro> Livros { get; set; } = new List<Livro>();
    }
}
