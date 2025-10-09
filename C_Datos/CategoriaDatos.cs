using C_Entidades;
using iTextSharp.text;
using Npgsql;
using System;
using System.Collections.Generic;

namespace C_Datos
{
    public class MesaDatos
    {
        public List<Mesa> ObtenerTodasLasMesas()
        {
            var mesas = new List<Mesa>();
            using (var conexion = Conexion.ObtenerConexion())
            {
                using (var cmd = new NpgsqlCommand(
                    "SELECT id_mesa, numero_mesa, capacidad, estado FROM Mesas ORDER BY numero_mesa", conexion))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        mesas.Add(new Mesa
                        {
                            Id_Mesa = reader.GetInt32(0),
                            Numero = reader.GetInt32(1),
                            Capacidad = reader.GetInt32(2),
                            Estado = reader.GetString(3)
                        });
                    }
                }
            }
            return mesas;
        }

        public Mesa? ObtenerMesaPorId(int idMesa)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                using (var cmd = new NpgsqlCommand(
                    "SELECT id_mesa, numero_mesa, capacidad, estado FROM Mesas WHERE id_mesa = @id", conexion))
                {
                    cmd.Parameters.AddWithValue("@id", idMesa);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Mesa
                            {
                                Id_Mesa = reader.GetInt32(0),
                                Numero = reader.GetInt32(1),
                                Capacidad = reader.GetInt32(2),
                                Estado = reader.GetString(3)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public void CambiarEstadoMesa(int idMesa, string nuevoEstado)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                using (var cmd = new NpgsqlCommand(
                    "UPDATE Mesas SET estado = @estado WHERE id_mesa = @id", conexion))
                {
                    cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                    cmd.Parameters.AddWithValue("@id", idMesa);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void AgregarMesa(Mesa mesa)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                using (var cmd = new NpgsqlCommand(
                    "INSERT INTO Mesas (numero_mesa, capacidad, estado) VALUES (@numero, @capacidad, @estado)", conexion))
                {
                    cmd.Parameters.AddWithValue("@numero", mesa.Numero);
                    cmd.Parameters.AddWithValue("@capacidad", mesa.Capacidad);
                    cmd.Parameters.AddWithValue("@estado", mesa.Estado);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
