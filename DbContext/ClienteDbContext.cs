using System;
using ClientesApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClientesApi.Data
{
    public class ClienteDbContext : DbContext
    {
        public ClienteDbContext(DbContextOptions<ClienteDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes => Set<Cliente>();
    }
}
