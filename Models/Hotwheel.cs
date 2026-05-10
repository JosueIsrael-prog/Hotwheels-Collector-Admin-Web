using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotwheelsCollector.Admin.Models
{
    public class Hotwheel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "ID Técnico")]
        [RegularExpression(@"^HW-\d{5}$", ErrorMessage = "El ID Técnico debe seguir el formato HW-XXXXX (ej. HW-12345)")]
        public string IdTecnico { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Display(Name = "Nombre del Modelo")]
        public string NombreModelo { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Serie { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Año de Lanzamiento")]
        public int AnioLanzamiento { get; set; }

        [Display(Name = "¿Es Limitado?")]
        public bool EsLimitado { get; set; }

        // Relación con Categoría
        [Required]
        public int CategoriaId { get; set; }

        [ForeignKey("CategoriaId")]
        public virtual Categoria? Categoria { get; set; }
    }
}
