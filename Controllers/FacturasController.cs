using Microsoft.AspNetCore.Mvc;
using RegistroFacturas_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace RegistroFacturas_MVC.Controllers
{
    public class FacturasController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<FacturasController> _logger;

        // Constructor - inyecta el contexto de base de datos
        public FacturasController(ApplicationDbContext db, ILogger<FacturasController> logger)
        {
            _db = db;
            _logger = logger;
        }

        // GET: /Facturas/Crear
        [HttpGet]
        public IActionResult Crear()
        {
            var model = new Factura
            {
                Items = new List<FacturaItem> { new FacturaItem() }
            };

            return View(model);
        }

        // POST: /Facturas/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Factura factura)
        {
            System.Diagnostics.Debug.WriteLine("🟡 Entró al método POST Crear()");

            try
            {
                if (factura.Items == null || factura.Items.Count == 0)
                {
                    ModelState.AddModelError("", "Debe agregar al menos un artículo.");
                }

                if (!ModelState.IsValid)
                {
                    System.Diagnostics.Debug.WriteLine("🔴 ModelState inválido");
                    foreach (var error in ModelState)
                    {
                        foreach (var subError in error.Value.Errors)
                        {
                            System.Diagnostics.Debug.WriteLine($"⚠️ Error en '{error.Key}': {subError.ErrorMessage}");
                        }
                    }

                    return View(factura);
                }

                // Cálculos
                factura.ValorBruto = factura.Items.Sum(i => i.Cantidad * i.PrecioUnitario);
                factura.Descuento = factura.ValorBruto >= 500000 ? factura.ValorBruto * 0.05m : 0m;
                factura.IVA = (factura.ValorBruto - factura.Descuento) * 0.19m;
                factura.ValorTotal = factura.ValorBruto - factura.Descuento + factura.IVA;

                // Asignar subtotales y relación
                foreach (var item in factura.Items)
                {
                    item.Subtotal = item.Cantidad * item.PrecioUnitario;
                    item.Factura = factura; 
                }

                _db.Facturas.Add(factura);
                await _db.SaveChangesAsync();

                TempData["MensajeExito"] = $"Factura #{factura.FacturaId} registrada correctamente.";
                return RedirectToAction(nameof(Crear));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al guardar la factura: " + ex.Message);
                return View(factura);
            }
        }


        // GET: /Facturas/Index
        public async Task<IActionResult> Index()
        {
            var facturas = await _db.Facturas
                .Include(f => f.Items)
                .OrderByDescending(f => f.Fecha)
                .ToListAsync();

            return View(facturas);
        }
    }
}
