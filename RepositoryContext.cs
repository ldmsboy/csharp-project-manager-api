using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestor_de_Proyectos.Entities.BancoEntities;
using Gestor_de_Proyectos.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Gestor_de_Proyectos.Entities
{
    public class RepositoryContext: DbContext
    {
        public RepositoryContext(DbContextOptions options)
            : base(options)
        {
        }

        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<Zona> Zonas { get; set; }
        public DbSet<Documento> Documentos { get; set; }
        public DbSet<TipoDocumento> TipoDocumentos { get; set; }
        

        public DbSet<User> Users { get; set; }
        public DbSet<Client> Clientes { get; set; }
        public DbSet<Tipocuenta> Tipocuentas { get; set; }
        public DbSet<Account> Accounts { get; set; }
        
        public DbSet<Transaction> Transactions { get; set; }



    }
}
