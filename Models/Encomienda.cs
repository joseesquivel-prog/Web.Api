using System.ComponentModel.DataAnnotations;

namespace Web.Api.Models {
    public class Encomienda : Cotiza
    {
        [Key]
        public int IdEncomienda { get; set; }
        public string NombreCli { get; set; }
        public string ApellidosCli { get; set; }
        public string CorreoCli { get; set; }
        public string NombresDes { get; set; }
        public string ApellidosDes { get; set; }
        public string CorreoDes { get; set; }
        public string Origen { get; set; }
        public string Destino { get; set; }
        public string Estado { get; set; }

        public Encomienda()
        {
            
        }

        public Encomienda(string nombreCli, string apellidosCli, string correoCli,
                              string nombresDes, string apellidosDes, string correoDes,
                              string origen, string destino, decimal ancho, decimal largo,
                              decimal alto, decimal peso, int cantidad)
        {
            NombreCli = nombreCli;
            ApellidosCli = apellidosCli;
            CorreoCli = correoCli;
            NombresDes = nombresDes;
            ApellidosDes = apellidosDes;
            CorreoDes = correoDes;
            Origen = origen;
            Destino = destino;
            Ancho = ancho;
            Largo = largo;
            Alto = alto;
            Peso = peso;
            Cantidad = cantidad;
        }


    }
}

