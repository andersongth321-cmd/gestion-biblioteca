using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionBiblioteca.Models
{
    [Table("Libros")]
    public class Libro
    {
        [Key]
        [Column("libro_id")]
        public int LibroId { get; set; }

        [Required, StringLength(200)]
        [Column("titulo")]
        public string Titulo { get; set; } = string.Empty;

        [Required, StringLength(80)]
        [Column("genero")]
        public string Genero { get; set; } = string.Empty;

        [Column("fecha_publicacion")]
        public DateOnly? FechaPublicacion { get; set; }

        [Required, StringLength(20)]
        [Column("isbn")]
        public string Isbn { get; set; } = string.Empty;

        public ICollection<LibroAutor> LibroAutores { get; set; } = new List<LibroAutor>();
    }
}