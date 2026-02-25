using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GestionDeAviones.Model;

namespace GestionDeAviones.DA
{
    public class DBContexto : DbContext
    {
        public DBContexto(DbContextOptions<DBContexto> options)
            : base(options)
        {
        }

        public DbSet<Avion> Aviones { get; set; }
    }
}