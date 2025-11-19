using AutoMapper;
using FarmaciaMia.DTO;
using FarmaciaMia.Models;
using FarmaciaMia.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaciaMia.Controllers
{
    public class MedicamentoController
    {
        [Authorize(AuthenticationSchemes = "Bearer")]
        [ApiController]
        [Route("api/[controller]")]
        public class MedicamentosController : ControllerBase
        {
            private readonly IService<Medicamento> _medicamentoService;
            private readonly IMapper _mapper;
            private readonly ILogger<MedicamentosController> _logger;

            public MedicamentosController(
                IService<Medicamento> medicamentoService,
                IMapper mapper,
                ILogger<MedicamentosController> logger)
            {
                _medicamentoService = medicamentoService;
                _mapper = mapper;
                _logger = logger;
            }

            // ----------------------------------------------------------------------------------
            // READ: Listar todos
            // ----------------------------------------------------------------------------------
            [Authorize(Roles = "Vendedor,Almacenista,Administrador")]
            [HttpGet]
            [ProducesResponseType(StatusCodes.Status200OK)]
            public async Task<ActionResult<IEnumerable<MedicamentoDTO>>> GetAll()
            {
                _logger.LogInformation("Obteniendo todos los medicamentos");
                var medicamentos = await _medicamentoService.ListarAsync();
                // Mapea la lista de Entidades (Medicamento) a DTOs (MedicamentoDTO) para la respuesta
                return Ok(_mapper.Map<IEnumerable<MedicamentoDTO>>(medicamentos));
            }

            // ----------------------------------------------------------------------------------
            // READ: Obtener por ID
            // ----------------------------------------------------------------------------------
            [Authorize(Roles = "Vendedor,Almacenista,Administrador")]
            [HttpGet("{id:int}")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            public async Task<ActionResult<MedicamentoDTO>> GetById(int id)
            {
                if (id <= 0)
                {
                    _logger.LogWarning("ID de medicamento inválido: {Id}", id);
                    return BadRequest(new { error = "ID de medicamento inválido" });
                }

                _logger.LogInformation("Obteniendo medicamento con ID: {Id}", id);
                var medicamento = await _medicamentoService.ObtenerPorIdAsync(id);

                if (medicamento == null)
                {
                    _logger.LogWarning("Medicamento no encontrado con ID: {Id}", id);
                    return NotFound(new { error = "Medicamento no encontrado" });
                }
                // Mapea la Entidad a DTO para la respuesta
                return Ok(_mapper.Map<MedicamentoDTO>(medicamento));
            }

            // ----------------------------------------------------------------------------------
            // CREATE: Crear un nuevo medicamento
            // ----------------------------------------------------------------------------------
            [Authorize(Roles = "Almacenista,Administrador")]
            [HttpPost]
            [ProducesResponseType(StatusCodes.Status201Created)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            public async Task<ActionResult<MedicamentoDTO>> Create([FromBody] MedicamentoCreateDTO createDto)
            {
                _logger.LogInformation("Creando un nuevo medicamento");

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Modelo inválido al crear medicamento");
                    return BadRequest(ModelState);
                }

                // Mapea el DTO de entrada (sin Id) a la Entidad (Modelo)
                var medicamento = _mapper.Map<Medicamento>(createDto);

                var (ok, error) = await _medicamentoService.CrearAsync(medicamento);

                if (!ok)
                {
                    _logger.LogError("Error al crear medicamento: {Error}", error);
                    return BadRequest(new { error });
                }

                // Mapea la Entidad creada (que ya tiene el Id generado por la BD) a DTO para la respuesta
                var createdMedicamentoDto = _mapper.Map<MedicamentoDTO>(medicamento);
                _logger.LogInformation("Medicamento creado con éxito con ID: {Id}", medicamento.Id_Medicamento);

                return CreatedAtAction(nameof(GetById),
                    new { id = medicamento.Id_Medicamento },
                    createdMedicamentoDto);
            }

            // ----------------------------------------------------------------------------------
            // UPDATE: Actualizar un medicamento
            // ----------------------------------------------------------------------------------
            [Authorize(Roles = "Almacenista,Administrador")]
            [HttpPut("{id:int}")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            public async Task<ActionResult> Update(int id, [FromBody] MedicamentoUpdateDTO updateDto)
            {
                _logger.LogInformation("Actualizando medicamento con ID: {Id}", id);

                if (id != updateDto.IdMedicamento)
                {
                    _logger.LogWarning("ID de medicamento en la URL no coincide con el cuerpo: {Id}", id);
                    return BadRequest(new { error = "ID de medicamento no coincide" });
                }
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingMedicamento = await _medicamentoService.ObtenerPorIdAsync(id);

                if (existingMedicamento == null)
                {
                    _logger.LogWarning("Medicamento no encontrado con ID: {Id}", id);
                    return NotFound(new { error = "Medicamento no encontrado" });
                }

                // Usa AutoMapper para mapear las propiedades del DTO de actualización sobre la entidad existente
                _mapper.Map(updateDto, existingMedicamento);

                var (ok, error) = await _medicamentoService.ActualizarAsync(existingMedicamento);

                if (!ok)
                {
                    _logger.LogError("Error al actualizar medicamento con ID: {Id}, Error: {Error}", id, error);
                    return BadRequest(new { error });
                }

                var medicamentoDto = _mapper.Map<MedicamentoDTO>(existingMedicamento);
                _logger.LogInformation("Medicamento actualizado con éxito con ID: {Id}", id);

                return Ok(new { message = "Medicamento actualizado exitosamente", medicamento = medicamentoDto });
            }

            // ----------------------------------------------------------------------------------
            // DELETE: Eliminar un medicamento
            // ----------------------------------------------------------------------------------
            [Authorize(Roles = "Administrador")]
            [HttpDelete("{id:int}")]
            [ProducesResponseType(StatusCodes.Status204NoContent)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            public async Task<ActionResult> Delete(int id)
            {
                _logger.LogInformation("Eliminando medicamento con ID: {Id}", id);

                if (id <= 0)
                {
                    return BadRequest(new { error = "ID de medicamento inválido" });
                }

                var existingMedicamento = await _medicamentoService.ObtenerPorIdAsync(id);

                if (existingMedicamento == null)
                {
                    return NotFound(new { error = "Medicamento no encontrado" });
                }

                var (ok, error) = await _medicamentoService.EliminarAsync(id);

                if (!ok)
                {
                    _logger.LogError("Error al eliminar medicamento con ID: {Id}, Error: {Error}", id, error);
                    return BadRequest(new { error });
                }

                _logger.LogInformation("Medicamento eliminado con éxito con ID: {Id}", id);
                return NoContent(); // 204 indica éxito sin contenido
            }

        }
    }
}
