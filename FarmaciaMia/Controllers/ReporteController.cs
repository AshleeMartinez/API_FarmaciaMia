using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FarmaciaMia.Services.Interfaces;
using FarmaciaMia.DTO;
using AutoMapper;

namespace FarmaciaMia.Controllers
{
    
        [Route("api/[controller]")]
        [ApiController]
        public class ReportesController : ControllerBase
        {
            private readonly IReporteService _service;
            private readonly ILogger<ReportesController> _logger;
            private readonly IMapper _mapper;

            public ReportesController(IReporteService service, ILogger<ReportesController> logger,
                IMapper mapper)
            {
                _service = service;
                _logger = logger;
                _mapper = mapper;
            }

            [Authorize(Roles = "Vendedor,Administrador")]
            [HttpGet("ClientesJson")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            public async Task<ActionResult<IEnumerable<ReporteClienteDTO>>> ClientesJson(DateTime? fechaInicio = null, DateTime? fechaFin = null)
            {
                _logger.LogInformation("Obteniendo reporte de los clientes");

                var data = await _service.ObtenerReporteClientes(fechaInicio, fechaFin);
                return Ok(_mapper.Map<IEnumerable<ReporteClienteDTO>>(data));
            }
        }
    }

