namespace BibliotecaApp.Models
{
    public class Prestamo
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;
        public int? LibroVirtualId { get; set; }
        public LibroVirtual? LibroVirtual { get; set; }
        public int? LibroFisicoId { get; set; }
        public LibroFisico? LibroFisico { get; set; }
        public DateTime FechaPrestamo { get; set; } = DateTime.Now;
        public DateTime FechaVencimiento { get; set; }
        public bool Devuelto { get; set; } = false;
        public DateTime? FechaDevolucion { get; set; }
        public string TipoLibro { get; set; } = string.Empty; // "virtual" o "fisico"
    }
}