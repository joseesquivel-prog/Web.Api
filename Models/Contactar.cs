using System.ComponentModel.DataAnnotations;

namespace Web.Api.Models
{
    public class Contactar
    {
        [Key]
        public int idContactar { get; set; }
        public string nombreCompleto { get; set; }
        public string correo { get; set; }
        public string telefono { get; set; }
        public string descripcion { get; set; }
        public string Estado { get; set; }
    }

    public enum ListaEstado
    {
        [Display(Name = "Pendiente")]
        Pendiente,

        [Display(Name = "En Proceso")]
        EnProceso,

        [Display(Name = "Resuelto")]
        Resuelto,

        [Display(Name = "Cerrado")]
        Cerrado,

        [Display(Name = "Cancelado")]
        Cancelado
    }
}
