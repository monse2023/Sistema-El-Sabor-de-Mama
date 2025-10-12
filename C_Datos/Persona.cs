using C_Entidades;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Datos
{
    public class PersonaDatos
    {
        private string connectionString = "Host=localhost;Username=postgres;Password=1234;Database=tuDB";

        public List<Persona> ObtenerPersonas()
        {
            List<Persona> lista = new List<Persona>();
            using (var conexion = new NpgsqlConnection(connectionString))
            {
                conexion.Open();
                var cmd = new NpgsqlCommand("SELECT * FROM personas", conexion);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Persona(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetString(3),
                        reader.GetString(4)
                    ));
                }
            }
            return lista;
        }

        public bool AgregarPersona(Persona persona)
        {
            using (var conexion = new NpgsqlConnection(connectionString))
            {
                conexion.Open();
                var cmd = new NpgsqlCommand("INSERT INTO personas(nombre, apellido, telefono, correo) VALUES(@n, @a, @t, @c)", conexion);
                cmd.Parameters.AddWithValue("n", persona.Nombre);
                cmd.Parameters.AddWithValue("a", persona.Apellido);
                cmd.Parameters.AddWithValue("t", persona.Telefono);
                cmd.Parameters.AddWithValue("c", persona.Correo);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarPersona(Persona persona)
        {
            using (var conexion = new NpgsqlConnection(connectionString))
            {
                conexion.Open();
                var cmd = new NpgsqlCommand(
                    "UPDATE personas SET nombre=@n, apellido=@a, telefono=@t, correo=@c WHERE id=@id", conexion);
                cmd.Parameters.AddWithValue("n", persona.Nombre);
                cmd.Parameters.AddWithValue("a", persona.Apellido);
                cmd.Parameters.AddWithValue("t", persona.Telefono);
                cmd.Parameters.AddWithValue("c", persona.Correo);
                cmd.Parameters.AddWithValue("id", persona.Id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarPersona(int id)
        {
            using (var conexion = new NpgsqlConnection(connectionString))
            {
                conexion.Open();
                var cmd = new NpgsqlCommand("DELETE FROM personas WHERE id=@id", conexion);
                cmd.Parameters.AddWithValue("id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}