using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechCodePOS.Data;
using TechCodePOS.Models;

namespace TechCodePOS.Controllers
{
    public class VentasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VentasController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> NuevaVenta(string categoria)
        {
            ViewBag.Categoria = categoria;
            var productos = await _context.Productos
                .Where( p => string.IsNullOrEmpty(categoria) || p.Categoria.ToLower() == categoria.ToLower())
                .ToListAsync();
            return View(productos);
        }

       
        public async Task<IActionResult> Pago(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return RedirectToAction("NuevaVenta");

            decimal subtotal = producto.Precio;
            decimal itbis = Math.Round(subtotal * 0.18m, 2);
            decimal total = subtotal + itbis;

            ViewBag.Subtotal = subtotal;
            ViewBag.ITBIS = itbis;
            ViewBag.Total = total;

            return View(producto);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcesarPago(
            int ProductoId,
            string MetodoPago,
            string NumeroTarjeta = null,
            string TitularTarjeta = null,
            string VencimientoTarjeta = null,
            string NumeroReferencia = null)
        {
            var producto = await _context.Productos.FindAsync(ProductoId);
            if (producto == null) return RedirectToAction("NuevaVenta");

            decimal subtotal = producto.Precio;
            decimal itbis = Math.Round(subtotal * 0.18m, 2);
            decimal total = subtotal + itbis;

            
            var factura = new Factura
            {
                Fecha = DateTime.Now,
                Total = total,
                Detalles = new List<DetalleFactura>
                {
                    new DetalleFactura
                    {
                        ProductoId = producto.Id,
                        Cantidad   = 1,
                        Precio     = producto.Precio
                    }
                }
            };

            _context.Facturas.Add(factura);
            await _context.SaveChangesAsync();

            
            producto.Stock = Math.Max(0, producto.Stock - 1);
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();

            
            ViewBag.NumeroFactura = factura.Id;
            ViewBag.MetodoPago = MetodoPago;
            ViewBag.NumeroTarjeta = NumeroTarjeta;
            ViewBag.TitularTarjeta = TitularTarjeta;
            ViewBag.NumeroReferencia = NumeroReferencia;
            ViewBag.Subtotal = subtotal;
            ViewBag.ITBIS = itbis;
            ViewBag.Total = total;
            ViewBag.AutoPrint = true;

            ViewBag.NombreEmpresa = "TechCode POS";
            ViewBag.RNCEmpresa = "RNC: 1-31-12345-6";
            ViewBag.DireccionEmpresa = "Santo Domingo, RD";
            ViewBag.TelefonoEmpresa = "809-000-0000";

            ViewBag.Items = new List<dynamic>
            {
                new { Nombre = producto.Nombre, Cantidad = 1, PrecioUnitario = producto.Precio }
            };

            return View("Factura", producto);
        }

        public IActionResult NuevoProducto()
        {
            return View(new Producto());
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NuevoProducto(Producto producto)
        {
            if (ModelState.IsValid)
            {
                _context.Productos.Add(producto);
                await _context.SaveChangesAsync();
                return RedirectToAction("NuevaVenta");
            }
            return View(producto);
        }
 
 
public async Task<IActionResult> AgregarInventario()
        {
            var productos = await _context.Productos.ToListAsync();
            return View(productos);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgregarInventario(int ProductoId, int Cantidad)
        {
            var producto = await _context.Productos.FindAsync(ProductoId);
            if (producto != null)
            {
                producto.Stock += Cantidad;
                _context.Productos.Update(producto);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = $"Stock actualizado. {producto.Nombre} ahora tiene {producto.Stock} unidades.";
            }
            return RedirectToAction("AgregarInventario");
        }

        
        public async Task<IActionResult> Historial()
        {
            var facturas = await _context.Facturas
                .Include(f => f.Detalles)
                    .ThenInclude(d => d.Producto)
                .OrderByDescending(f => f.Fecha)
                .ToListAsync();
            return View(facturas);
        }
    }
}