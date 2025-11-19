using FarmaciaMia.DTO;
using System.Text.Json;


namespace FarmaciaMia.ApiClient.DeskTop.ApliClients
{
    public class MedicamentoApiClient
    {
        private readonly HttpClient _client;
        private const string BaseUrl = "http://localhost:5000/api/medicamentos";

        public MedicamentoApiClient()
        {
            // Inicialización de HttpClient. En aplicaciones reales, se recomienda
            // usar HttpClientFactory.
            _client = new HttpClient();
        }

        // ----------------------------------------------------------------------
        // C: CREATE (POST)
        // ----------------------------------------------------------------------
        public async Task<(bool Success, string Error)> CrearMedicamento(MedicamentoCreateDTO dto)
        {
            try
            {
                // POST: http://localhost:5000/api/medicamentos
                var response = await _client.PostAsJsonAsync(BaseUrl, dto);

                if (response.IsSuccessStatusCode)
                {
                    // Código 201 Created (o 200 OK si no usaste CreatedAtAction en el Controller)
                    return (true, null);
                }
                else
                {
                    // Leer el error detallado del cuerpo del 400 Bad Request
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return (false, $"Error HTTP {response.StatusCode}. Detalles: {errorContent}");
                }
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Error de conexión con el servidor (API): {ex.Message}");
            }
        }

        // ----------------------------------------------------------------------
        // R: READ (GET) - Listar todos
        // ----------------------------------------------------------------------
        public async Task<(List<MedicamentoDTO> Medicamentos, string Error)> GetMedicamentos()
        {
            try
            {
                // GET: http://localhost:5000/api/medicamentos
                var response = await _client.GetAsync(BaseUrl);

                if (response.IsSuccessStatusCode)
                {
                    // Deserializa el JSON a List<MedicamentoDTO>
                    var medicamentos = await response.Content.ReadFromJsonAsync<List<MedicamentoDTO>>();
                    return (medicamentos, null);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return (null, $"Error al obtener lista (HTTP {response.StatusCode}): {errorContent}");
                }
            }
            catch (HttpRequestException ex)
            {
                return (null, $"Error de conexión con el servidor (API): {ex.Message}");
            }
            catch (JsonException)
            {
                return (null, "Error al procesar los datos recibidos del servidor.");
            }
        }

        // ----------------------------------------------------------------------
        // U: UPDATE (PUT)
        // ----------------------------------------------------------------------
        public async Task<(bool Success, string Error)> ActualizarMedicamento(int id, MedicamentoUpdateDTO dto)
        {
            try
            {
                // PUT: http://localhost:5000/api/medicamentos/{id}
                var response = await _client.PutAsJsonAsync($"{BaseUrl}/{id}", dto);

                if (response.IsSuccessStatusCode)
                {
                    // Código 200 OK
                    return (true, null);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return (false, "El medicamento a actualizar no fue encontrado (404).");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return (false, $"Error al actualizar (HTTP {response.StatusCode}): {errorContent}");
                }
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Error de conexión con el servidor (API): {ex.Message}");
            }
        }

        // ----------------------------------------------------------------------
        // D: DELETE (DELETE)
        // ----------------------------------------------------------------------
        public async Task<(bool Success, string Error)> EliminarMedicamento(int id)
        {
            try
            {
                // DELETE: http://localhost:5000/api/medicamentos/{id}
                var response = await _client.DeleteAsync($"{BaseUrl}/{id}");

                if (response.IsSuccessStatusCode)
                {
                    // Código 204 No Content
                    return (true, null);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return (false, "El medicamento a eliminar no fue encontrado (404).");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return (false, $"Error al eliminar (HTTP {response.StatusCode}): {errorContent}");
                }
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Error de conexión con el servidor (API): {ex.Message}");
            }
        }
    }
}
