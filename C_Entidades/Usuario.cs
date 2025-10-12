using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Entidades
{
    public class Usuario : Persona
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Contraseña { get; set; } // Se puede guardar hash
        public string Rol { get; set; }

        public Usuario() { }

        public Usuario(int id, string nombre, string apellido, string telefono, string correo,
                       string nombreUsuario, string contrasena, string rol)
            : base(id, nombre, apellido, telefono, correo)
        {
            NombreUsuario = nombreUsuario;
            Contraseña = contrasena;
            Rol = rol;
        }
    }
}
