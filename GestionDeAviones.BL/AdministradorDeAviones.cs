using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionDeAviones.DA;
using GestionDeAviones.Model;

namespace GestionDeAviones.BL
{
    public class AdministradorDeAviones : IAdministradorDeAviones
    {
        private readonly IAvionRepository _repository;

        public AdministradorDeAviones(IAvionRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Avion>> ObtengaLaListaAsync()
        {
            return await _repository.ObtengaLaListaAsync();
        }

        public async Task<List<Avion>> ObtengaLaListaDeActivosAsync()
        {
            return await _repository.ObtengaLaListaDeActivosAsync();
        }

        public async Task<List<Avion>> ObtengaLaListaDeInActivosAsync()
        {
            return await _repository.ObtengaLaListaDeInActivosAsync();
        }

        public async Task<Avion?> ObtengaElAvionAsync(int id)
        {
            return await _repository.ObtengaElAvionAsync(id);
        }

        public async Task AgregueAsync(Avion avion)
        {
            await _repository.AgregueAsync(avion);
        }

        public async Task EditeElAvionAsync(Avion avion)
        {
            await _repository.EditeElAvionAsync(avion);
        }

        public async Task ActiveAsync(int id)
        {
            await _repository.ActiveAsync(id);
        }

        public async Task DesActiveAsync(int id)
        {
            await _repository.DesActiveAsync(id);
        }
    }
}
