using System.Text;
using Newtonsoft.Json;
using GestionDeAviones.Model;

namespace GestionDeAviones.UI
{
    public class ServicioApi
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ServicioApi(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<Avion>> ObtenerAvionesAsync()
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var response = await client.GetAsync("api/ServicioDeAviones/ObtengaLaLista");
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Avion>>(result) ?? [];
        }

        public async Task<List<Avion>> ObtenerAvionesActivosAsync()
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var response = await client.GetAsync("api/ServicioDeAviones/ObtengaLaListaDeActivos");
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Avion>>(result) ?? [];
        }

        public async Task<List<Avion>> ObtenerAvionesInActivosAsync()
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var response = await client.GetAsync("api/ServicioDeAviones/ObtengaLaListaDeInActivos");
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Avion>>(result) ?? [];
        }

        public async Task<Avion?> ObtenerAvionPorIdAsync(int id)
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var response = await client.GetAsync($"api/ServicioDeAviones/ObtengaElAvion?id={id}");
            if (!response.IsSuccessStatusCode) return null;

            var result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Avion>(result);
        }

        public async Task AgregarAvionAsync(Avion avion)
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var json = JsonConvert.SerializeObject(avion);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("api/ServicioDeAviones/Agregue", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task EditarAvionAsync(Avion avion)
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var json = JsonConvert.SerializeObject(avion);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PutAsync("api/ServicioDeAviones/EditeElAvion", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task ActiveAsync(int id)
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var response = await client.PutAsync($"api/ServicioDeAviones/Active?id={id}", null);
            response.EnsureSuccessStatusCode();
        }

        public async Task DesActiveAsync(int id)
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var response = await client.PutAsync($"api/ServicioDeAviones/DesActive?id={id}", null);
            response.EnsureSuccessStatusCode();
        }
    }
}
