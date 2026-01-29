using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.DTOs
{
    public class UpdateProductDTO
    {
        private string _nombre = string.Empty;
        private string _categoria = string.Empty;
        //[Required(ErrorMessage = "El nombre del producto es requerido")]
        [MinLength(1, ErrorMessage = "El nombre del producto no puede estar vacío")]
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value?.Trim() ?? string.Empty;
        }
        //[Required(ErrorMessage = "El precio es requerido")]
        [Range(0, double.MaxValue, ErrorMessage = "El precio no puede ser negativo o sobrepasar el tipo de dato")]
        public decimal Precio { get; set; }
        //[Required(ErrorMessage = "La categoria es requerida")]
        [MinLength(1, ErrorMessage = "La categoria no puede quedar vacia")]
        public string Categoria
        {
            get => _categoria;
            set => _categoria = value?.Trim() ?? string.Empty;
        }
    }
}
