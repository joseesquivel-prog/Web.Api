using System.ComponentModel.DataAnnotations;

namespace Web.Api.Models
{
    public class Cotiza:PreciosBase
    {
        [Key]
        public int Id { get; set; }
        public decimal Ancho { get; set; }
        public decimal Largo { get; set; }
        public decimal Alto { get; set; }
        public decimal Peso { get; set; }
        public int Cantidad { get; set; }

        public decimal Volumen()
        {
            return Ancho * Largo * Alto;
        }

        public decimal tarifaPorVolumen()
        {
            decimal volumen = Volumen();
            decimal precioTotal = PrecioBase;
            if (volumen == 0) return 0;
            if (Volumen() > 0)
            {
                if (volumen <= 0.125m)
                {
                    precioTotal += 3;
                }
                else if (volumen > 0.125m && volumen <= 1m)
                {
                    precioTotal += 10;
                }
                else if (volumen > 1 && volumen <= 1.5m)
                {
                    precioTotal += 15;
                }
                else
                {
                    precioTotal += 20;
                }
                return precioTotal;
            }
            return precioTotal;           
        }

        public decimal tarifaPorPeso()
        {
            decimal adicional =0;
            if (Peso == 0) return 0;
            if (Peso > 0) 
            {
                if (Peso <= 20)
                {
                    adicional = 3;
                }
                else if (Peso > 20m && Peso <= 30m)
                {
                    adicional = 5;
                }
                else if ((Peso > 30m) && (Peso <= 40m))
                {
                    adicional = 8;
                }
                else
                {
                    adicional = 13;
                }

                return adicional;
            }
            return adicional;
        }

        public decimal total()
        {
            if (Ancho == 0 || Largo == 0 || Alto == 0 || Peso == 0 || Cantidad == 0)
                return 00.00m;

            return (tarifaPorVolumen()+tarifaPorPeso()) * Cantidad;
        }
    }
}