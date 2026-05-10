using System.ComponentModel.DataAnnotations;

namespace HotwheelsCollector.Admin.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        // Propiedad de navegación
        public virtual ICollection<Hotwheel> Hotwheels { get; set; } = new List<Hotwheel>();
    }
}
