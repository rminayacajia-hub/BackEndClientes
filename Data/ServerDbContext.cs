using BackEndClientes.Model;
using Microsoft.EntityFrameworkCore;

namespace BackEndClientes.Data
{
    public class ServerDbContext: DbContext
    {
        public ServerDbContext(DbContextOptions db):base(db)
        {
            
        }
        public DbSet<ClientesModel> Clientes { get; set; }
        public DbSet<UsuariosModel> Usuarios { get; set; }

    }
}
