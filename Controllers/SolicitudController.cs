using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaCreditos.Data;
using PlataformaCreditos.Models;
using PlataformaCreditos.Extensions;
using System.Linq;
using System.Threading.Tasks;

namespace PlataformaCreditos.Controllers
{
    [Authorize]
    public class SolicitudController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SolicitudController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Solicitud/MisSolicitudes
        public async Task<IActionResult> MisSolicitudes(
            EstadoSolicitud? estado = null,
            decimal? montoMin = null,
            decimal? montoMax = null,
            DateTime? fechaInicio = null,
            DateTime? fechaFin = null)
        {
            var userId = User.GetUserId();
            
            // Obtener el cliente asociado al usuario
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.UsuarioId == userId);

            if (cliente == null)
            {
                return NotFound("No se encontró un cliente asociado a este usuario.");
            }

            var solicitudes = _context.SolicitudesCredito
                .Where(s => s.ClienteId == cliente.Id)
                .AsQueryable();

            // Filtros
            if (estado.HasValue)
            {
                solicitudes = solicitudes.Where(s => s.Estado == estado.Value);
            }

            if (montoMin.HasValue)
            {
                solicitudes = solicitudes.Where(s => s.MontoSolicitado >= montoMin.Value);
            }

            if (montoMax.HasValue)
            {
                solicitudes = solicitudes.Where(s => s.MontoSolicitado <= montoMax.Value);
            }

            if (fechaInicio.HasValue)
            {
                solicitudes = solicitudes.Where(s => s.FechaSolicitud >= fechaInicio.Value);
            }

            if (fechaFin.HasValue)
            {
                solicitudes = solicitudes.Where(s => s.FechaSolicitud <= fechaFin.Value);
            }

            // Validar rango de fechas
            if (fechaInicio.HasValue && fechaFin.HasValue && fechaInicio > fechaFin)
            {
                ModelState.AddModelError("", "La fecha de inicio no puede ser mayor a la fecha fin.");
            }

            // Validar monto negativo
            if (montoMin.HasValue && montoMin < 0)
            {
                ModelState.AddModelError("", "El monto mínimo no puede ser negativo.");
            }

            if (montoMax.HasValue && montoMax < 0)
            {
                ModelState.AddModelError("", "El monto máximo no puede ser negativo.");
            }

            var model = new MisSolicitudesViewModel
            {
                Solicitudes = await solicitudes.OrderByDescending(s => s.FechaSolicitud).ToListAsync(),
                Filtros = new FiltrosViewModel
                {
                    Estado = estado,
                    MontoMin = montoMin,
                    MontoMax = montoMax,
                    FechaInicio = fechaInicio,
                    FechaFin = fechaFin
                }
            };

            return View(model);
        }

        // GET: /Solicitud/Detalle/5
        public async Task<IActionResult> Detalle(int id)
        {
            var userId = User.GetUserId();
            
            var solicitud = await _context.SolicitudesCredito
                .Include(s => s.Cliente)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitud == null)
            {
                return NotFound();
            }

            // Verificar que el usuario es el propietario
            if (solicitud.Cliente?.UsuarioId != userId)
            {
                return Forbid();
            }

            // Guardar en sesión la última solicitud visitada
            HttpContext.Session.SetString("UltimaSolicitudId", id.ToString());
            HttpContext.Session.SetString("UltimaSolicitudMonto", solicitud.MontoSolicitado.ToString("N2"));

            return View(solicitud);
        }
    }

    public class MisSolicitudesViewModel
    {
        public List<SolicitudCredito> Solicitudes { get; set; } = new();
        public FiltrosViewModel Filtros { get; set; } = new();
    }

    public class FiltrosViewModel
    {
        public EstadoSolicitud? Estado { get; set; }
        public decimal? MontoMin { get; set; }
        public decimal? MontoMax { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
    }
}