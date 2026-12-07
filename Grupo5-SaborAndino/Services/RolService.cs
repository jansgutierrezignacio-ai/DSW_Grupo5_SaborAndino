using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Services
{
    public class RolService : IRolService
    {
        private readonly HttpClient _httpClient;

        public RolService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Rol>> ObtenerTodosAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<List<Rol>>("api/roles");
            return response ?? new List<Rol>();
        }

        public async Task<Rol?> ObtenerPorIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Rol>($"api/roles/{id}");
        }

        public async Task<bool> CrearAsync(Rol rol)
        {
            var response = await _httpClient.PostAsJsonAsync("api/roles", rol);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ActualizarAsync(int id, Rol rol)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/roles/{id}", rol);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/roles/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}