using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BibliotecaMvc.Models;

namespace BibliotecaMvc.Data { 
    public class BibliotecaDbContext : DbContext
    {
        public BibliotecaDbContext (DbContextOptions<BibliotecaDbContext> options)
            : base(options)
        {
        }

        public DbSet<BibliotecaMvc.Models.Autor> Autor { get; set; } = default!;
        public DbSet<BibliotecaMvc.Models.Livro> Livro { get; set; } = default!;

    }

}
