using Microsoft.AspNetCore.Mvc;
using TechCodePOS.Data;
using TechCodePOS.Models;
using Microsoft.EntityFrameworkCore;

namespace TechCodePOS.Controllers
{
     public class ProductosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public ProductosController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

       
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Producto producto, IFormFile? foto)
        {
            if (ModelState.IsValid)
            {
               
                if (foto != null)
                {
                    string folder = "images/productos/";
                    string fileName = Guid.NewGuid().ToString() + "_" + foto.FileName;
                    string serverFolder = Path.Combine(_hostEnvironment.WebRootPath, folder);

                    if (!Directory.Exists(serverFolder)) Directory.CreateDirectory(serverFolder);

                    string filePath = Path.Combine(serverFolder, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await foto.CopyToAsync(fileStream);
                    }
                    producto.Imagen = "/" + folder + fileName;
                }

                
                _context.Add(producto);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "Home"); 
            }
            return View(producto);
        }
    }
}