using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FarmaCerca.Data;
using FarmaCerca.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace FarmaCerca.Controllers
{
    [ApiController]
    [Route("api")]
    public class FarmaciaController : ControllerBase
    {
        private readonly FarmaCercaContext _context;
        private readonly string _uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "recetas");

        public FarmaciaController(FarmaCercaContext context)
        {
            _context = context;
            if (!Directory.Exists(_uploadFolder)) Directory.CreateDirectory(_uploadFolder);
        }

        [HttpGet("medicamentos")]
        public async Task<IActionResult> BuscarMedicamentos([FromQuery] string? buscar)
        {
            // Si viene vacío o nulo, devolvemos la lista completa simulada
            if (string.IsNullOrEmpty(buscar)) return Ok(await _context.Medicamentos.ToListAsync());

            // Pasamos el texto buscado a minúsculas una sola vez
            var textoBusqueda = buscar.ToLower();

            var resultado = await _context.Medicamentos
                .Where(m => m.Nombre.ToLower().Contains(textoBusqueda)) // <-- Ambos a ToLower() rompe la distinción de mayúsculas
                .ToListAsync();

            return Ok(resultado);
        }

        // 2. Creación de Reserva con subida de foto usando DTO (Paciente)
        [HttpPost("reservas")]
        public async Task<IActionResult> CrearReserva([FromForm] RequestReservaDto request)
        {
            if (request.Receta == null || request.Receta.Length == 0)
                return BadRequest("La foto de la receta es obligatoria.");

            // Buscar o crear paciente mapeando los datos desde el objeto DTO
            var paciente = await _context.Pacientes.FirstOrDefaultAsync(p => p.Email == request.Email)
                           ?? new Paciente { NombreCompleto = request.Nombre, Email = request.Email, Telefono = request.Telefono };

            if (paciente.Id == 0) _context.Pacientes.Add(paciente);

            // Guardar imagen localmente utilizando el flujo seguro
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(request.Receta.FileName);
            var filePath = Path.Combine(_uploadFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.Receta.CopyToAsync(stream);
            }

            var reserva = new Reserva
            {
                MedicamentoId = request.MedicamentoId,
                Paciente = paciente,
                RutaRecetaImagen = "/recetas/" + fileName,
                FechaSolicitud = DateTime.UtcNow,
                Estado = ReservaEstado.Pendiente
            };

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Reserva solicitada con éxito", reservaId = reserva.Id });
        }

        // 3. Listado de reservas para el Farmacéutico
        [HttpGet("farmacia/reservas")]
        public async Task<IActionResult> ObtenerReservas()
        {
            var reservas = await _context.Reservas
                .Include(r => r.Medicamento)
                .Include(r => r.Paciente)
                .OrderByDescending(r => r.FechaSolicitud)
                .ToListAsync();
            return Ok(reservas);
        }

        // 4. Cambio de estado de la reserva (Farmacéutico)
        [HttpPut("farmacia/reservas/{id}/estado")]
        public async Task<IActionResult> CambiarEstado(int id, [FromBody] int nuevoEstado)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null) return NotFound();

            reserva.Estado = (ReservaEstado)nuevoEstado;
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Estado actualizado" });
        }
        // 5. Agregar un nuevo medicamento al catálogo (Farmacéutico)
        [HttpPost("farmacia/medicamentos")]
        public async Task<IActionResult> AgregarMedicamento([FromBody] Medicamento nuevoMedicamento)
        {
            if (string.IsNullOrEmpty(nuevoMedicamento.Nombre) || string.IsNullOrEmpty(nuevoMedicamento.Laboratorio))
            {
                return BadRequest("El nombre y el laboratorio son campos obligatorios.");
            }

            // Como usamos EF Core, el ID se autoincrementa solo
            _context.Medicamentos.Add(nuevoMedicamento);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Medicamento agregado con éxito", id = nuevoMedicamento.Id });
        }
    }

    // --- OBJETO DTO PARA ENCAPSULAR EL FORMULARIO MULTIPART (Corrige el error de Swagger) ---
    public class RequestReservaDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public int MedicamentoId { get; set; }
        public IFormFile Receta { get; set; } = default!;
    }


}