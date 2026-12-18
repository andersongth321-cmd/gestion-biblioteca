using System.ComponentModel.DataAnnotations.Schema;

namespace GestionBiblioteca.Models
{
    [Table("LibroAutores")]
    public class LibroAutor
    {
        [Column("libro_id")]
        public int LibroId { get; set; }
        public Libro Libro { get; set; } = null!;

        [Column("autor_id")]
        public int AutorId { get; set; }
        public Autor Autor { get; set; } = null!;

        [Column("orden_autoria")]
        public int OrdenAutoria { get; set; } = 1;
    }
}
