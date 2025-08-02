using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using WebApiEmpleados.Data;
using WebApiEmpleados.Models;

namespace WebApiEmpleados.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly EmpleadoData _empleadoData;

        public EmpleadoController(EmpleadoData empleadoData) 
        {
            _empleadoData = empleadoData;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Empleado(int id)
        {
            Empleado empleado =  await _empleadoData.ObtenerEmpleado(id);
            return StatusCode(StatusCodes.Status200OK, empleado);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] Empleado empleado)
        {
            bool resp = await _empleadoData.CrearEmpleado(empleado);
            return StatusCode(StatusCodes.Status200OK, new { isSuccess =resp});
        }

        [HttpPut]
        public async Task<IActionResult> Actualizar([FromBody] Empleado empleado)
        {
            bool resp = await _empleadoData.ActualizarEmpleado(empleado);
            return StatusCode(StatusCodes.Status200OK, new { isSuccess = resp });
        }

        [HttpGet("{EmpId}/{PuestoId}")]
        public async Task<IActionResult> EmpleadoSueldo(int EmpId, int PuestoId)
        {
            Salario salario = await _empleadoData.ObtenerSueldoEmpleado(EmpId, PuestoId);
            return StatusCode(StatusCodes.Status200OK, salario);
        }
    }
}
