using System.ComponentModel.DataAnnotations.Schema;

namespace Web.Api.Models
{
    [NotMapped]
    public class PreciosBase
    {
        public decimal PrecioBase { get; set; } = 10.00m;
        public decimal PrecioPasaje { get; set; } = 20m;
    }
}
