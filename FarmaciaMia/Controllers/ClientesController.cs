using AutoMapper;
using FarmaciaMia.Services.Interfaces;
using FarmaciaMia.DTO;
using FarmaciaMia.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmaciaMia.Controllers
{
    
        [Authorize(AuthenticationSchemes = "Bearer")]
        [ApiController]
        [Route("api/[controller]")]

        public class ClientesController : ControllerBase
        {
            private readonly IService<Cliente> _clienteService;
            private readonly IMapper _mapper;
            private readonly ILogger<ClientesController> _logger;

            public ClientesController(IService<Cliente> clienteService, IMapper mapper, ILogger<ClientesController> logger)
            {
                _clienteService = clienteService;
                _mapper = mapper;
                _logger = logger;
            }

            [Authorize(Roles = "Vendedor,Administrador")]
            [HttpGet]
            [ProducesResponseType(StatusCodes.Status200OK)]

            public async Task<ActionResult<IEnumerable<ClienteDTO>>> GetAll()
            {
                _logger.LogInformation("Obteniendo todos los clientes");
                var clientes = await _clienteService.ListarAsync();
                return Ok(_mapper.Map<IEnumerable<ClienteDTO>>(clientes));
            }

            [Authorize(Roles = "Vendedor,Administrador")]
            [HttpGet("{id}")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status403Forbidden)]

            public async Task<ActionResult<ClienteDTO>> GetById(int id)
            {
                if (id <= 0)
                {
                    _logger.LogWarning("ID de cliente inválido: {Id}", id);
                    return BadRequest(new { error = "ID de cliente inválido" });
                }
                _logger.LogInformation("Obteniendo cliente con ID: {Id}", id);
                var cliente = await _clienteService.ObtenerPorIdAsync(id);
                if (cliente == null)
                {
                    _logger.LogWarning("Cliente no encontrado con ID: {Id}", id);
                    return NotFound(new { error = "Cliente no encontrado" });
                }
                return Ok(_mapper.Map<ClienteDTO>(cliente));
            }

            [Authorize(Roles = "Administrador")]
            [HttpPost]
            [ProducesResponseType(StatusCodes.Status201Created)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status403Forbidden)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]

            public async Task<ActionResult<ClienteDTO>> Create([FromBody] ClienteDTO clienteDto)
            {
                _logger.LogInformation("Creando un nuevo cliente");

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Modelo inválido al crear cliente");
                    return BadRequest(ModelState);
                }

                var cliente = _mapper.Map<Cliente>(clienteDto);
                var (ok, error) = await _clienteService.CrearAsync(cliente);
                if (!ok)
                {
                    _logger.LogError("Error al crear cliente: {Error}", error);
                    return BadRequest(new { error });
                }

                var createdClienteDto = _mapper.Map<ClienteDTO>(cliente); // Renamed variable to avoid CS0136
                _logger.LogInformation("Cliente creado con éxito con ID: {Id}", cliente.Id_Cliente);

                return CreatedAtAction(nameof(GetById), new { id = cliente.Id_Cliente }, new { message = "Cliente creado exitosamente con ID: {Id}", cliente = createdClienteDto });


            }
            [Authorize(Roles = "Administrador")]
            [HttpPut("{id}")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            [ProducesResponseType(StatusCodes.Status403Forbidden)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]

            public async Task<ActionResult> Update(int id, [FromBody] ClienteUpdateDTO updateDto)
            {
                _logger.LogInformation("Actualizando cliente con ID: {Id}", id);

                if (id != updateDto.IdCliente)
                {
                    _logger.LogWarning("ID de cliente en la URL no coincide con el cuerpo: {Id}", id);
                    return BadRequest(new { error = "ID de cliente no coincide" });
                }
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Modelo inválido al actualizar cliente con ID: {Id}", id);
                    return BadRequest(ModelState);
                }
                var existingCliente = await _clienteService.ObtenerPorIdAsync(id);

                if (existingCliente == null)
                {
                    _logger.LogWarning("Cliente no encontrado con ID: {Id}", id);
                    return NotFound(new { error = "Cliente no encontrado" });
                }
                _mapper.Map(updateDto, existingCliente);

                var (ok, error) = await _clienteService.ActualizarAsync(existingCliente);
                if (!ok)
                {
                    _logger.LogError("Error al actualizar cliente con ID: {Id}, Error: {Error}", id, error);
                    return BadRequest(new { error });
                }

                var clienteDto = _mapper.Map<ClienteDTO>(existingCliente);
                _logger.LogInformation("Cliente actualizado con éxito con ID: {Id}", id);
                return Ok(new { message = "Cliente actualizado exitosamente", cliente = clienteDto });

            }

            [Authorize(Roles = "Administrador")]
            [HttpDelete("{id:int}")]
            [ProducesResponseType(StatusCodes.Status204NoContent)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            [ProducesResponseType(StatusCodes.Status403Forbidden)]

            public async Task<ActionResult> Delete(int id)
            {
                _logger.LogInformation("Eliminando cliente con ID: {Id}", id);
                if (id <= 0)
                {
                    _logger.LogWarning("ID de cliente inválido: {Id}", id);
                    return BadRequest(new { error = "ID de cliente inválido" });
                }
                var existingCliente = await _clienteService.ObtenerPorIdAsync(id);
                if (existingCliente == null)
                {
                    _logger.LogWarning("Cliente no encontrado con ID: {Id}", id);
                    return NotFound(new { error = "Cliente no encontrado" });
                }
                var (ok, error) = await _clienteService.EliminarAsync(id);
                if (!ok)
                {
                    _logger.LogError("Error al eliminar cliente con ID: {Id}, Error: {Error}", id, error);
                    return BadRequest(new { error });
                }
                _logger.LogInformation("Cliente eliminado con éxito con ID: {Id}", id);
                return NoContent();
            }
        }
}
