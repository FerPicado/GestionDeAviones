using GestionDeAviones.Model;
using System.Net.Http.Json;

namespace GestionDeAviones.UI.Services
{
    public class ServicioDeAvionesApi
    {
        private readonly HttpClient _http;

        public ServicioDeAvionesApi(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Avion>> ObtengaLaLista()
        {
            return await _http.GetFromJsonAsync<List<Avion>>("api/ServicioDeAviones/ObtengaLaLista");
        }


        public async Task<List<Avion>> ObtengaLaListaDeActivos()
        {
            return await _http.GetFromJsonAsync<List<Avion>>("api/ServicioDeAviones/ObtengaLaListaDeActivos");
        }

        public async Task<List<Avion>> ObtengaLaListaDeInActivos()
        {
            return await _http.GetFromJsonAsync<List<Avion>>("api/ServicioDeAviones/ObtengaLaListaDeInActivos");
        }

        public async Task<Avion?> ObtengaElAvion(int id)
        {
            return await _http.GetFromJsonAsync<Avion>($"api/ServicioDeAviones/ObtengaElAvion?id={id}");
        }

        public async Task Agregue(Avion avion)
        {
            await _http.PostAsJsonAsync("api/ServicioDeAviones/Agregue", avion);
        }

        public async Task Edite(Avion avion)
        {
            await _http.PutAsJsonAsync("api/ServicioDeAviones/EditeElAvion", avion);
        }

        public async Task Active(int id)
        {
            await _http.PutAsync($"api/ServicioDeAviones/Active?id={id}", null);
        }

        public async Task DesActive(int id)
        {
            await _http.PutAsync($"api/ServicioDeAviones/DesActive?id={id}", null);
        }
    }
}