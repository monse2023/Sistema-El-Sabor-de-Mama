using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace C_Entidades
{
    public class Cliente : Persona
    {
        public DateTime FechaRegistro { get; set; }
        public string NombreCompleto => $"{Nombre} {Apellido}";

        public Cliente() { }

        public Cliente(int id, string nombre, string apellido, string telefono, string correo)
            : base(id, nombre, apellido, telefono, correo)
        {
            FechaRegistro = DateTime.Now;
        }
    }
}