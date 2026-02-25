using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionDeAviones.Model;
using Microsoft.EntityFrameworkCore;

namespace GestionDeAviones.DA
{
    public class AvionRepository : IAvionRepository
    {
        private readonly DBContexto _context;

        public AvionRepository(DBContexto context)
        {
            _context = context;
        }

        public async Task<List<Avion>> ObtengaLaListaAsync()
        {
            return await _context.Aviones.ToListAsync();
        }

        public async Task<List<Avion>> ObtengaLaListaDeActivosAsync()
        {
            return await _context.Aviones
                .Where(a => a.Estado == 1)
                .ToListAsync();
        }

        public async Task<List<Avion>> ObtengaLaListaDeInActivosAsync()
        {
            return await _context.Aviones
                .Where(a => a.Estado == 2)
                .ToListAsync();
        }

        public async Task<Avion?> ObtengaElAvionAsync(int id)
        {
            return await _context.Aviones.FindAsync(id);
        }

        public async Task AgregueAsync(Avion avion)
        {
            _context.Aviones.Add(avion);
            await _context.SaveChangesAsync();
        }

        public async Task EditeElAvionAsync(Avion avion)
        {
            _context.Aviones.Update(avion);
            await _context.SaveChangesAsync();
        }

        public async Task ActiveAsync(int id)
        {
            var avion = await _context.Aviones.FindAsync(id);
            if (avion != null)
            {
                avion.Estado = 1;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DesActiveAsync(int id)
        {
            var avion = await _context.Aviones.FindAsync(id);
            if (avion != null)
            {
                avion.Estado = 2;
                await _context.SaveChangesAsync();
            }
        }
    }
}

