using Api._2.Common.Models.Security;
using Microsoft.EntityFrameworkCore;

namespace Almacen._4.DataBase
{
    public class DataBaseContext : DbContext
    {
        public DataBaseContext()
        {
        }
        public DataBaseContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Login> Login { get; set; }

    }
}
