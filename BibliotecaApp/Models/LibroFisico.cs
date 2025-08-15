namespace BibliotecaApp.Models
{
    public class LibroFisico
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public bool Available { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}