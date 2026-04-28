using System;
using System.ComponentModel.DataAnnotations;

namespace Lab4_JosefhArguello.Models
{
    public class Producto
    {
        public int Id { get; set; } // PK

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(1, 9999999, ErrorMessage = "El precio debe estar entre 1 y 9999999")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria")]
        public string Categoria { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaIngreso { get; set; } = DateTime.Now;
    }
}
