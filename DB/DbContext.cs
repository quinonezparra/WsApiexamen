using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WsApiexamen.Entidad;

namespace WsApiexamen.DB
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }
        public DbSet<TblExamen> TblExamen { get; set; }
    }
}
