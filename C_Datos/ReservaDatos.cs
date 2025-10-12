using C_Entidades;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Data;

namespace C_Datos
{
    public class ReservaDatos
    {
        public bool CrearReserva(Reserva reserva)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = @"
                    INSERT INTO reservas (id_cliente, id_mesa, fecha_reserva, hora_reserva, numero_personas, estado)
                    VALUES (@id_cliente, @id_mesa, @fecha_reserva, @hora_reserva, @numero_personas, @estado)";

                using (var cmd = new NpgsqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@id_cliente", reserva.IdCliente);
                    cmd.Parameters.AddWithValue("@id_mesa", reserva.IdMesa);
                    cmd.Parameters.AddWithValue("@fecha_reserva", NpgsqlDbType.Date, reserva.FechaReserva.Date);
                    cmd.Parameters.AddWithValue("@hora_reserva", NpgsqlDbType.Time, reserva.HoraReserva);
                    cmd.Parameters.AddWithValue("@numero_personas", reserva.NumeroPersonas);
                    cmd.Parameters.AddWithValue("@estado", reserva.Estado);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Reserva> ObtenerReservas()
        {
            var lista = new List<Reserva>();
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = @"
                    SELECT r.id_reserva, r.id_cliente, r.id_mesa, r.fecha_reserva, r.hora_reserva, 
                           r.numero_personas, r.estado,
                           p.nombre || ' ' || p.apellido AS nombre_cliente,
                           m.nombre AS nombre_mesa
                    FROM reservas r
                    JOIN cliente c ON r.id_cliente = c.id_cliente
                    JOIN personas p ON c.id_persona = p.id_persona
                    JOIN mesa m ON r.id_mesa = m.id_mesa
                    ORDER BY r.fecha_reserva, r.hora_reserva";

                using (var cmd = new NpgsqlCommand(query, conexion))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Reserva
                            {
                                IdReserva = reader.GetInt32(0),
                                IdCliente = reader.GetInt32(1),
                                IdMesa = reader.GetInt32(2),
                                FechaReserva = reader.GetDateTime(3),
                                HoraReserva = reader.GetTimeSpan(4),
                                NumeroPersonas = reader.GetInt32(5),
                                Estado = reader.GetString(6),
                                NombreCliente = reader.GetString(7),
                                NombreMesa = reader.GetString(8)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public bool ActualizarReserva(Reserva reserva)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = @"
                    UPDATE reservas
                    SET id_cliente = @id_cliente,
                        id_mesa = @id_mesa,
                        fecha_reserva = @fecha_reserva,
                        hora_reserva = @hora_reserva,
                        numero_personas = @numero_personas,
                        estado = @estado
                    WHERE id_reserva = @id_reserva";

                using (var cmd = new NpgsqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@id_reserva", reserva.IdReserva);
                    cmd.Parameters.AddWithValue("@id_cliente", reserva.IdCliente);
                    cmd.Parameters.AddWithValue("@id_mesa", reserva.IdMesa);
                    cmd.Parameters.AddWithValue("@fecha_reserva", NpgsqlDbType.Date, reserva.FechaReserva.Date);
                    cmd.Parameters.AddWithValue("@hora_reserva", NpgsqlDbType.Time, reserva.HoraReserva);
                    cmd.Parameters.AddWithValue("@numero_personas", reserva.NumeroPersonas);
                    cmd.Parameters.AddWithValue("@estado", reserva.Estado);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool EliminarReserva(int idReserva)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = "DELETE FROM reservas WHERE id_reserva = @id_reserva";

                using (var cmd = new NpgsqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@id_reserva", idReserva);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}