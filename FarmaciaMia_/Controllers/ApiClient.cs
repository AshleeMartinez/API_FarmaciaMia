
using System.Configuration;
using FarmaciaMia_.Models.DTO;
using FarmaciaMia_.Models.Repository;
using FarmaciaMia_.Models.Repository.Interfaces;

using System.Net.Http.Headers;

namespace FarmaciaMia_.Controllers
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;

  
        public IRepository<ClienteDTO> Clientes { get; }
        public IUserRepository LoginUsers { get; }
        public IReporteRepository Reportes { get; }

        public ApiClient()
        {
            string apiBaseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"]!;
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(apiBaseUrl)
            };
            Clientes = new Repository<ClienteDTO>(_httpClient, "Clientes");
            LoginUsers = new UserRepository(_httpClient, "Auth/login");
            Reportes = new ReporteRepository(_httpClient, "Reportes/ClientesJson");
        }

        internal void SetAuthToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
