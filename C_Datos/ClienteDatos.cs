using Npgsql;
using System;
using System.Collections.Generic;
using C_Entidades;

namespace C_Datos
{
    public class ClienteDatos
    {
        // ✅ Método para crear un Cliente
        public int CrearCliente(string nombre, string apellido, string correo, string telefono, DateTime fechaRegistro)
        {
            using (var conexion = Conexion.ObtenerConexion())
            using (var transaccion = conexion.BeginTransaction())
            {
                try
                {
                    // Insertar en Personas
                    int idPersona;
                    using (var cmdPersona = new NpgsqlCommand(
                        @"INSERT INTO Personas (nombre, apellido, correo, telefono) 
                          VALUES (@nombre, @apellido, @correo, @telefono) 
                          RETURNING id_persona", conexion, transaccion))
                    {
                        cmdPersona.Parameters.AddWithValue("@nombre", nombre);
                        cmdPersona.Parameters.AddWithValue("@apellido", apellido);
                        cmdPersona.Parameters.AddWithValue("@correo", correo);
                        cmdPersona.Parameters.AddWithValue("@telefono", telefono);

                        idPersona = Convert.ToInt32(cmdPersona.ExecuteScalar());
                    }

                    // Insertar en Cliente
                    int idCliente;
                    using (var cmdCliente = new NpgsqlCommand(
                        @"INSERT INTO Cliente (id_persona, fecha_registro) 
                          VALUES (@id_persona, @fecha_registro) 
                          RETURNING id_cliente", conexion, transaccion))
                    {
                        cmdCliente.Parameters.AddWithValue("@id_persona", idPersona);
                        cmdCliente.Parameters.AddWithValue("@fecha_registro", fechaRegistro);

                        idCliente = Convert.ToInt32(cmdCliente.ExecuteScalar());
                    }

                    transaccion.Commit();
                    return idCliente;
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }

        // ✅ Obtener nombres de clientes
        public List<string> ObtenerNombresClientes()
        {
            var nombresClientes = new List<string>();
            using (var conexion = Conexion.ObtenerConexion())
            using (var cmd = new NpgsqlCommand(
                "SELECT p.nombre, p.apellido FROM Cliente c JOIN Personas p ON c.id_persona = p.id_persona", conexion))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var nombre = reader.GetString(reader.GetOrdinal("nombre"));
                    var apellido = reader.GetString(reader.GetOrdinal("apellido"));
                    nombresClientes.Add(nombre + " " + apellido);
                }
            }
            return nombresClientes;
        }

        // ✅ Obtener IDs de clientes
        public List<int> ObtenerIdsClientes()
        {
            var idsClientes = new List<int>();
            using (var conexion = Conexion.ObtenerConexion())
            using (var cmd = new NpgsqlCommand("SELECT id_cliente FROM Cliente ORDER BY id_cliente", conexion))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    idsClientes.Add(reader.GetInt32(0));
                }
            }
            return idsClientes;
        }

        // ✅ Obtener cliente por ID
        public Cliente? ObtenerClientePorId(int clienteId)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = @"SELECT c.id_cliente, p.nombre, p.apellido, p.telefono, p.correo, c.fecha_registro 
                                 FROM Cliente c 
                                 JOIN Personas p ON c.id_persona = p.id_persona
                                 WHERE c.id_cliente = @id_cliente";

                using (var cmd = new NpgsqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@id_cliente", clienteId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Cliente
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id_cliente")),
                                Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                                Apellido = reader.GetString(reader.GetOrdinal("apellido")),
                                Telefono = reader.GetString(reader.GetOrdinal("telefono")),
                                Correo = reader.GetString(reader.GetOrdinal("correo")),
                                FechaRegistro = reader.GetDateTime(reader.GetOrdinal("fecha_registro"))
                            };
                        }
                    }
                }
            }
            return null;
        }

        // ✅ Obtener todos los clientes
        public List<Cliente> ObtenerClientes()
        {
            var listaClientes = new List<Cliente>();
            using (var conexion = Conexion.ObtenerConexion())
            {
                string query = @"SELECT c.id_cliente, p.nombre, p.apellido, p.telefono, p.correo, c.fecha_registro 
                                 FROM Cliente c 
                                 JOIN Personas p ON c.id_persona = p.id_persona";

                using (var cmd = new NpgsqlCommand(query, conexion))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var cliente = new Cliente
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id_cliente")),
                            Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                            Apellido = reader.GetString(reader.GetOrdinal("apellido")),
                            Telefono = reader.GetString(reader.GetOrdinal("telefono")),
                            Correo = reader.GetString(reader.GetOrdinal("correo")),
                            FechaRegistro = reader.GetDateTime(reader.GetOrdinal("fecha_registro"))
                        };
                        listaClientes.Add(cliente);
                    }
                }
            }
            return listaClientes;
        }

        // 🧨 Eliminar cliente con reservas asociadas
        public bool EliminarCliente(int idCliente)

