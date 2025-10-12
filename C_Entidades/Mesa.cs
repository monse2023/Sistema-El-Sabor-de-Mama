using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Entidades
{
    public class Mesa
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Capacidad { get; set; }
        public bool Disponible { get; set; }

        public Mesa() { }

        public Mesa(int id, string nombre, int capacidad, bool disponible)
        {
            Id = id;
            Nombre = nombre;
            Capacidad = capacidad;
            Disponible = disponible;
        }
    }
}