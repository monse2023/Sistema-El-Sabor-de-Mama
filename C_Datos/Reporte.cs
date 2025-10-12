using Npgsql;
using System;
using System.Data;

namespace C_Datos
{
    public class Reportes
    {
        public static DataTable ObtenerReporteReservasRestaurante(DateTime desde, DateTime hasta)
        {
            DataTable dt = new DataTable();

            using (var con = new NpgsqlConnection(Conexion.cadenaConexion))
            {
                con.Open();

                string consulta = @"
                    SELECT 
                        pc.nombre || ' ' || pc.apellido AS cliente,
                        m.numero AS mesa,
                        r.fecha_reserva,
                        r.hora_reserva,
                        r.estado,
                        r.num_personas
                    FROM public.reserva r
                    JOIN public.cliente c ON c.id_cliente = r.id_cliente
                    JOIN public.personas pc ON pc.id_persona = c.id_persona
                    JOIN public.mesa m ON m.id_mesa = r.id_mesa
                    WHERE r.fecha_reserva BETWEEN @desde AND @hasta
                    ORDER BY r.fecha_reserva, r.hora_reserva;";

                using (var cmd = new NpgsqlCommand(consulta, con))
                {
                    cmd.Parameters.AddWithValue("@desde", desde);
                    cmd.Parameters.AddWithValue("@hasta", hasta);

                    using (var da = new NpgsqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }
    }
}

