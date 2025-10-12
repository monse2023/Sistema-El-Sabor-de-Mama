using C_Entidades;
using iTextSharp.text;
using Npgsql;
using System;
using System.Collections.Generic;

namespace C_Datos
{
    public class MesaDatos
    {
        private string connectionString = "Host=localhost;Username=postgres;Password=1234;Database=tuDB";

        public List<Mesa> ObtenerMesas()
        {
            List<Mesa> lista = new List<Mesa>();
            using (var conexion = new NpgsqlConnection(connectionString))
            {
                conexion.Open();
                var cmd = new NpgsqlCommand("SELECT id, nombre, capacidad, disponible FROM mesas", conexion);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Mesa(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetInt32(2),
                        reader.GetBoolean(3)
                    ));
                }
            }
            return lista;
        }

        public bool AgregarMesa(Mesa mesa)
        {
            using (var conexion = new NpgsqlConnection(connectionString))
            {
                conexion.Open();
                var cmd = new NpgsqlCommand("INSERT INTO mesas(nombre, capacidad, disponible) VALUES(@n, @c, @d)", conexion);
                cmd.Parameters.AddWithValue("n", mesa.Nombre);
                cmd.Parameters.AddWithValue("c", mesa.Capacidad);
                cmd.Parameters.AddWithValue("d", mesa.Disponible);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarMesa(Mesa mesa)
        {
            using (var conexion = new NpgsqlConnection(connectionString))
            {
                conexion.Open();
                var cmd = new NpgsqlCommand("UPDATE mesas SET nombre=@n, capacidad=@c, disponible=@d WHERE id=@id", conexion);
                cmd.Parameters.AddWithValue("n", mesa.Nombre);
                cmd.Parameters.AddWithValue("c", mesa.Capacidad);
                cmd.Parameters.AddWithValue("d", mesa.Disponible);
                cmd.Parameters.AddWithValue("id", mesa.Id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarMesa(int id)
        {
            using (var conexion = new NpgsqlConnection(connectionString))
            {
                conexion.Open();
                var cmd = new NpgsqlCommand("DELETE FROM mesas WHERE id=@id", conexion);
                cmd.Parameters.AddWithValue("id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
