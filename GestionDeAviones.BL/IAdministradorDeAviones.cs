using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionDeAviones.Model;

namespace GestionDeAviones.BL
{
    public interface IAdministradorDeAviones
    {
        Task<List<Avion>> ObtengaLaListaAsync();
        Task<List<Avion>> ObtengaLaListaDeActivosAsync();
        Task<List<Avion>> ObtengaLaListaDeInActivosAsync();
        Task<Avion?> ObtengaElAvionAsync(int id);
        Task AgregueAsync(Avion avion);
        Task EditeElAvionAsync(Avion avion);
        Task ActiveAsync(int id);
        Task DesActiveAsync(int id);
    }
}
