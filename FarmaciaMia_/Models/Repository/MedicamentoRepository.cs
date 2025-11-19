using FarmaciaMia_.Models.Repository.Interfaces;
using Newtonsoft.Json;
using FarmaciaMia_.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaciaMia_.Models.Repository
{
    // Cambio la implementación de la interfaz para incluir el argumento de tipo requerido
    public class MedicamentoRepository : IMedicamentoRepository<MedicamentoDTO>
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint;

        public MedicamentoRepository(HttpClient httpClient, string endpoint)
        {
            _httpClient = httpClient;
            _endpoint = endpoint;
        }

        public async Task<IEnumerable<MedicamentoDTO>> GetMedicamentosPorCategoriaAsync(int categoriaId)
        {
            // Construye la URL con el parámetro de consulta. 
            // Esto asume que tu API tiene un endpoint como: /api/medicamentos?categoriaId=5
            string url = $"{_endpoint}?categoriaId={categoriaId}";

            try
            {
                // Realiza la solicitud GET asíncrona
                var response = await _httpClient.GetAsync(url);

                // Lanza una excepción si el código de estado HTTP indica error (4xx o 5xx)
                response.EnsureSuccessStatusCode();

                // Lee el contenido de la respuesta como una cadena JSON
                string jsonString = await response.Content.ReadAsStringAsync();

                // Deserializa la cadena JSON a una colección de MedicamentoDTO usando Newtonsoft.Json
                var medicamentos = JsonConvert.DeserializeObject<IEnumerable<MedicamentoDTO>>(jsonString);

                return medicamentos ?? new List<MedicamentoDTO>(); // Devuelve la lista o una lista vacía si la deserialización es null
            }
            catch (HttpRequestException ex)
            {
                // Manejo de errores de red o errores HTTP no exitosos
                // En un proyecto real, deberías loggear este error.
                throw new Exception($"Error al consultar medicamentos por categoría en la API: {ex.Message}");
            }
            catch (JsonSerializationException ex)
            {
                // Manejo de errores de formato JSON
                throw new Exception($"Error de formato al deserializar la respuesta de la API: {ex.Message}");
            }
        }

        // Puedes agregar la implementación de GetAllAsync aquí para completar la interfaz
        public async Task<IEnumerable<MedicamentoDTO>> GetAllAsync()
        {
            // ... Implementación similar a la anterior, pero sin el query parameter
            var response = await _httpClient.GetAsync(_endpoint);
            response.EnsureSuccessStatusCode();
            string jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<IEnumerable<MedicamentoDTO>>(jsonString);
        }
    }
}



