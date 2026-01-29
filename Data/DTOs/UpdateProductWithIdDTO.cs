using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.DTOs
{
    public class UpdateProductWithIdDTO : UpdateProductDTO
    {
        [Required(ErrorMessage = "El id es requerido")]
        [Range(1, double.MaxValue, ErrorMessage = "El id no puede ser menor a 1")]
        public int? Id { get; set; }
    }
}
