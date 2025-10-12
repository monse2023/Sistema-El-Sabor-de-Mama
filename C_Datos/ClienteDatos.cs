using Npgsql;
using System;
using System.Collections.Generic;
using C_Entidades;

namespace C_Datos
{
    public class ClienteDatos
    {
        private string connectionString = "Host=localhost;Username=postgres;Password=1234;Database=tuDB";

        public List<Cliente> ObtenerClientes()
        {
            List<Cliente> lista = new List<Cliente>();
            using (var conexion = new NpgsqlConnection(connectionString))
            {
                conexion.Open();
                var cmd = new NpgsqlCommand("SELECT c.id, p.nombre, p.apellido, p.telefono, p.correo, c.fecha_registro FROM clientes c INNER JOIN personas p ON c.persona_id = p.id", conexion);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Cliente(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetString(3),
                        reader.GetString(4)
                    )
                    { FechaRegistro = reader.GetDateTime(5) });
                }
            }
            return lista;
        }

        public bool AgregarCliente(Cliente cliente)
        {
            using (var conexion = new NpgsqlConnection(connectionString))
            {
                conexion.Open();
                var cmd = new NpgsqlCommand("INSERT INTO clientes(persona_id, fecha_registro) VALUES(@id, @fecha)", conexion);
                cmd.Parameters.AddWithValue("id", cliente.Id);
                cmd.Parameters.AddWithValue("fecha", cliente.FechaRegistro);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarCliente(Cliente cliente)
        {
            using (var conexion = new NpgsqlConnection(connectionString))
            {
                conexion.Open();
                var cmd = new NpgsqlCommand("UPDATE clientes SET fecha_registro=@fecha WHERE id=@id", conexion);
                cmd.Parameters.AddWithValue("fecha", cliente.FechaRegistro);
                cmd.Parameters.AddWithValue("id", cliente.Id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarCliente(int id)
        {
            using (var conexion = new NpgsqlConnection(connectionString))
            {
                conexion.Open();
                var cmd = new NpgsqlCommand("DELETE FROM clientes WHERE id=@id", conexion);
                cmd.Parameters.AddWithValue("id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
