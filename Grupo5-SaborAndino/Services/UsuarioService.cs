using System.Net.Http.Json;
using Grupo5_SaborAndino.Models;


namespace Grupo5_SaborAndino.Services
{
    public class UsuarioService
    {
        private readonly HttpClient _httpClient;

        public UsuarioService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Usuario>> ObtenerTodosAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<List<Usuario>>("api/usuarios");
            return response ?? new List<Usuario>();
        }

        public async Task<Usuario?> ObtenerPorIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Usuario>($"api/usuarios/{id}");
        }

        public async Task<bool> CrearAsync(Usuario usuario)
        {
            var response = await _httpClient.PostAsJsonAsync("api/usuarios", usuario);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ActualizarAsync(int id, Usuario usuario)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/usuarios/{id}", usuario);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/usuarios/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<Rol>> ObtenerRolesAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<List<Rol>>("api/roles");
            return response ?? new List<Rol>();
        }
    }
}
