using System.ComponentModel.DataAnnotations;

namespace Web.Api.Models
{
    public class Usuario
    {
        [Key]
        public int idUsuario { get; set; }
        public string Nombres { get; set;}
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        public string Contraseña { get; set; }
        public string Rol { get; set; }

        public Usuario() { }

        public Usuario(string correo, string contraseña)
        {
            Correo = correo;
            Contraseña = contraseña;
        }
        

        public Usuario(string nombres, string apellidos,string correo, string contraseña)
        {
            Nombres = nombres;
            Apellidos = apellidos;
            Correo = correo;
            Contraseña = contraseña;
        }


    }
}
