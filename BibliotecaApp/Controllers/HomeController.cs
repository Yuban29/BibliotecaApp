using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaApp.Data;
using BibliotecaApp.Models;

namespace BibliotecaApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly BibliotecaContext _context;

        public HomeController(BibliotecaContext context)
        {
            _context = context;
        }

        // GET: /
        public IActionResult Index()
        {
            return View();
        }

        // GET: /Home/Menu
        public IActionResult Menu()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        // GET: /Home/BibliotecaVirtual
        public IActionResult BibliotecaVirtual()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        // GET: /Home/BibliotecaFisica
        public IActionResult BibliotecaFisica()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        // GET: /Home/Prestamos
        public IActionResult Prestamos()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        // POST: Login
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

            if (usuario != null)
            {
                HttpContext.Session.SetString("UserId", usuario.Id.ToString());
                HttpContext.Session.SetString("UserName", usuario.FullName);
                return Json(new { success = true, user = usuario });
            }

            return Json(new { success = false, message = "Usuario o contraseña incorrectos" });
        }

        // POST: Register
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] Usuario usuario)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Username == usuario.Username))
            {
                return Json(new { success = false, message = "El usuario ya existe" });
            }

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Usuario registrado exitosamente" });
        }

        // GET: Libros Virtuales
        public async Task<IActionResult> LibrosVirtuales(string search = "")
        {
            var libros = await _context.LibrosVirtuales
                .Where(l => string.IsNullOrEmpty(search) ||
                           l.Title.Contains(search) ||
                           l.Author.Contains(search) ||
                           l.Genre.Contains(search))
                .ToListAsync();

            return Json(libros);
        }

        // GET: Libros Físicos
        public async Task<IActionResult> LibrosFisicos(string search = "")
        {
            var libros = await _context.LibrosFisicos
                .Where(l => string.IsNullOrEmpty(search) ||
                           l.Title.Contains(search) ||
                           l.Author.Contains(search) ||
                           l.Genre.Contains(search))
                .ToListAsync();

            return Json(libros);
        }

        // POST: Prestar Libro
        [HttpPost]
        public async Task<IActionResult> PrestarLibro([FromBody] PrestarLibroRequest request)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return Json(new { success = false, message = "Debe iniciar sesión" });
            }

            var prestamo = new Prestamo
            {
                UsuarioId = userId,
                FechaPrestamo = DateTime.Now,
                FechaVencimiento = DateTime.Now.AddDays(14),
                TipoLibro = request.Tipo,
                Devuelto = false
            };

            if (request.Tipo == "virtual")
            {
                var libro = await _context.LibrosVirtuales.FindAsync(request.BookId);
                if (libro == null || !libro.Available)
                    return Json(new { success = false, message = "Libro no disponible" });

                libro.Available = false;
                prestamo.LibroVirtualId = request.BookId;
            }
            else
            {
                var libro = await _context.LibrosFisicos.FindAsync(request.BookId);
                if (libro == null || !libro.Available)
                    return Json(new { success = false, message = "Libro no disponible" });

                libro.Available = false;
                prestamo.LibroFisicoId = request.BookId;
            }

            _context.Prestamos.Add(prestamo);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Libro prestado exitosamente" });
        }

        // GET: Mis Préstamos
        public async Task<IActionResult> MisPrestamos()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return Json(new { success = false, message = "Debe iniciar sesión" });
            }

            var prestamos = await _context.Prestamos
                .Include(p => p.LibroVirtual)
                .Include(p => p.LibroFisico)
                .Where(p => p.UsuarioId == userId && !p.Devuelto)
                .Select(p => new {
                    p.Id,
                    BookTitle = p.LibroVirtual != null ? p.LibroVirtual.Title : p.LibroFisico!.Title,
                    BookAuthor = p.LibroVirtual != null ? p.LibroVirtual.Author : p.LibroFisico!.Author,
                    p.FechaPrestamo,
                    p.FechaVencimiento,
                    p.TipoLibro
                })
                .ToListAsync();

            return Json(prestamos);
        }

        // POST: Devolver Libro
        [HttpPost]
        public async Task<IActionResult> DevolverLibro(int id)
        {
            var prestamo = await _context.Prestamos
                .Include(p => p.LibroVirtual)
                .Include(p => p.LibroFisico)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prestamo == null)
                return Json(new { success = false, message = "Préstamo no encontrado" });

            prestamo.Devuelto = true;
            prestamo.FechaDevolucion = DateTime.Now;

            if (prestamo.LibroVirtual != null)
                prestamo.LibroVirtual.Available = true;
            else if (prestamo.LibroFisico != null)
                prestamo.LibroFisico.Available = true;

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Libro devuelto exitosamente" });
        }

        // GET: Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }

    // DTO para las requests
    public class PrestarLibroRequest
    {
        public int BookId { get; set; }
        public string Tipo { get; set; } = string.Empty;
    }
}
