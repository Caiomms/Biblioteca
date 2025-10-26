using Microsoft.AspNetCore.Mvc;
using BibliotecaMvc.Data;
using System.Linq;

namespace BibliotecaMvc.Controllers {
    public class RelatoriosController : Controller {
        private readonly BibliotecaDbContext _context;

        public RelatoriosController(BibliotecaDbContext context) {
            _context = context;
        }

        public IActionResult Index() {
            // Consulta com dados de Autor e Livro (JOIN)
            var consulta1 = _context.Livro
                .Join(
                    _context.Autor,
                    livro => livro.AutorId,
                    autor => autor.AutorId,
                    (livro, autor) => new {
                        Autor = autor.Nome,
                        Nacionalidade = autor.Nacionalidade,
                        Livro = livro.Titulo,
                        Ano = livro.AnoPublicacao
                    }
                )
                .ToList();

            // Consulta com agrupamento (GROUP BY)
            var consulta2 = _context.Livro
                .GroupBy(l => l.Autor.Nome)
                .Select(g => new {
                    Autor = g.Key,
                    QuantidadeLivros = g.Count(),
                    PaginasTotais = g.Sum(l => l.Paginas)
                })
                .ToList();

            // Consulta com filtro principal (WHERE) e filtro do grupo (HAVING)
            var consulta3 = _context.Livro
                .Where(l => l.AnoPublicacao > 2000) // filtro principal (WHERE)
                .GroupBy(l => l.Autor.Nome)
                .Where(g => g.Count() >= 2) // filtro do grupo (HAVING)
                .Select(g => new {
                    Autor = g.Key,
                    QuantidadeLivros = g.Count(),
                    MediaPaginas = g.Average(l => l.Paginas)
                })
                .ToList();

            // Enviando resultados para a View
            ViewBag.Consulta1 = consulta1;
            ViewBag.Consulta2 = consulta2;
            ViewBag.Consulta3 = consulta3;

            return View();
        }
    }
}
