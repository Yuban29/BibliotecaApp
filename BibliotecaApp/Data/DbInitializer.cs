using BibliotecaApp.Models;

namespace BibliotecaApp.Data
{
    public static class DbInitializer
    {
        public static void Initialize(BibliotecaContext context)
        {
            // Verificar si ya hay datos
            if (context.Usuarios.Any())
                return;

            // Crear usuarios iniciales
            var usuarios = new Usuario[]
            {
                new Usuario { Username = "admin", Password = "admin123", FullName = "Administrador", Email = "admin@biblioteca.com" },
                new Usuario { Username = "juan", Password = "123456", FullName = "Juan Pérez", Email = "juan@email.com" }
            };
            context.Usuarios.AddRange(usuarios);

            // Crear libros virtuales
            var librosVirtuales = new LibroVirtual[]
            {
                new LibroVirtual { Title = "Cien Años de Soledad", Author = "Gabriel García Márquez", Genre = "Realismo Mágico", Format = "PDF", Available = true },
                new LibroVirtual { Title = "Don Quijote de la Mancha", Author = "Miguel de Cervantes", Genre = "Clásico", Format = "EPUB", Available = true },
                new LibroVirtual { Title = "1984", Author = "George Orwell", Genre = "Distopía", Format = "PDF", Available = false },
                new LibroVirtual { Title = "El Principito", Author = "Antoine de Saint-Exupéry", Genre = "Infantil", Format = "PDF", Available = true },
                new LibroVirtual { Title = "Rayuela", Author = "Julio Cortázar", Genre = "Literatura Latinoamericana", Format = "EPUB", Available = true }
            };
            context.LibrosVirtuales.AddRange(librosVirtuales);

            // Crear libros físicos
            var librosFisicos = new LibroFisico[]
            {
                new LibroFisico { Title = "La Casa de los Espíritus", Author = "Isabel Allende", Genre = "Realismo Mágico", Location = "Estante A-1", ISBN = "978-84-204-8268-8", Available = true },
                new LibroFisico { Title = "Crimen y Castigo", Author = "Fiódor Dostoyevski", Genre = "Clásico Ruso", Location = "Estante B-3", ISBN = "978-84-376-0494-7", Available = false },
                new LibroFisico { Title = "El Amor en los Tiempos del Cólera", Author = "Gabriel García Márquez", Genre = "Romance", Location = "Estante A-2", ISBN = "978-84-376-0495-4", Available = true },
                new LibroFisico { Title = "Fahrenheit 451", Author = "Ray Bradbury", Genre = "Ciencia Ficción", Location = "Estante C-1", ISBN = "978-84-204-8269-5", Available = true },
                new LibroFisico { Title = "El Túnel", Author = "Ernesto Sabato", Genre = "Psicológico", Location = "Estante A-3", ISBN = "978-84-376-0496-1", Available = false }
            };
            context.LibrosFisicos.AddRange(librosFisicos);

            context.SaveChanges();

            // Crear préstamos de ejemplo
            var prestamos = new Prestamo[]
            {
                new Prestamo
                {
                    UsuarioId = 2,
                    LibroVirtualId = 3,
                    TipoLibro = "virtual",
                    FechaPrestamo = DateTime.Now.AddDays(-5),
                    FechaVencimiento = DateTime.Now.AddDays(9),
                    Devuelto = false
                },
                new Prestamo
                {
                    UsuarioId = 2,
                    LibroFisicoId = 2,
                    TipoLibro = "fisico",
                    FechaPrestamo = DateTime.Now.AddDays(-3),
                    FechaVencimiento = DateTime.Now.AddDays(11),
                    Devuelto = false
                }
            };
            context.Prestamos.AddRange(prestamos);
            context.SaveChanges();
        }
    }
}