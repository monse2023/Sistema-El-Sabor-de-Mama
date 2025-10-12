using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C_Entidades;

namespace C_Negocios
{
    public class PersonaNeg
    {
        private PersonaDatos personaDatos = new PersonaDatos();

        public List<Persona> ObtenerPersonas()
        {
            return personaDatos.ObtenerPersonas();
        }

        public bool AgregarPersona(Persona persona)
        {
            if (string.IsNullOrWhiteSpace(persona.Nombre) || string.IsNullOrWhiteSpace(persona.Apellido))
                throw new ArgumentException("Nombre y Apellido son obligatorios");

            return personaDatos.AgregarPersona(persona);
        }

        public bool ActualizarPersona(Persona persona)
        {
            if (persona.Id <= 0)
                throw new ArgumentException("ID inválido");

            return personaDatos.ActualizarPersona(persona);
        }

        public bool EliminarPersona(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            return personaDatos.EliminarPersona(id);
        }
    }
}
