using Microsoft.AspNetCore.Mvc;
using SGTHApi.Modelos;

namespace SGTHApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private static List<Paciente> pacientes = new List<Paciente>();

        private static List<string> medicosValidos = new List<string>()
        {
            "MED-1010",
            "MED-2020",
            "MED-3030"
        };

        [HttpGet]
        public IActionResult Get()
        {
            var ordenados = pacientes
                .OrderByDescending(p => p.NivelGravedad)
                .ToList();

            return Ok(ordenados);
        }

        [HttpPost]
        public IActionResult Post(Paciente paciente)
        {
            if (!medicosValidos.Contains(paciente.CarnetMedico))
            {
                return Unauthorized(new
                {
                    mensaje = "Acceso Denegado"
                });
            }

            paciente.IdPaciente = $"PAC-2026-{pacientes.Count + 1:D3}";

            pacientes.Add(paciente);

            return Ok(new
            {
                mensaje = "Paciente registrado",
                datos = paciente
            });
        }
    }
}
