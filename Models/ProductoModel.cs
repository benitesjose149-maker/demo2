using System.ComponentModel.DataAnnotations;

namespace DSWI_cibertec_demo.Models
{
    public class ProductoModel
    {

        public int Id { get; set; }

        [Required(ErrorMessage ="Este campo es obligatorio")] public string Nombre { get; set; }


        [Required(ErrorMessage = "Este campo es obligatorio")] public int Cantidad { get; set; }


        [Required(ErrorMessage = "Este campo es obligatorio")] public decimal Precio { get; set; }

        public bool Estado { get; set; }
    }
}
