using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C_Entidades;
using C_Datos;

namespace C_Datos
{
    public class UsuarioDatos
    {
        // Verificar login
        public Usuario VerificarLogin(string username, string password)
        {
            using (var conexion = Conexion.ObtenerConexion())
            {
                using (var cmd = new NpgsqlCommand(
                    @"SELECT u.id_usuario, p.nombre, p.apellido, u.rol
                      FROM Usuarios u
                      INNER JOIN Personas p ON u.id_persona = p.id_persona
                      WHERE u.username = @username AND u.password = @password",
                    conexion))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Usuario
                            {
                                IdUsuario = reader.GetInt32(reader.GetOrdinal("id_usuario")),
                                Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                                Apellido = reader.GetString(reader.GetOrdinal("apellido")),
                                Rol = reader.GetString(reader.GetOrdinal("rol"))
                            };
                        }
                    }
                }
            }
            return null;
        }

        // Crear Usuario (con Persona incluida)
        public int CrearUsuario(Usuario usuario)
        {
            using (var conexion = Conexion.ObtenerConexion())
            using (var transaccion = conexion.BeginTransaction())
            {
                try
                {
                    int idPersona;

                    // Insertar persona
                    using (var cmdPersona = new NpgsqlCommand(
                        @"INSERT INTO Personas (nombre, apellido, correo, telefono)
                          VALUES (@nombre, @apellido, @correo, @telefono)
                          RETURNING id_persona", conexion, transaccion))
                    {
                        cmdPersona.Parameters.AddWithValue("@nombre", usuario.Nombre);
                        cmdPersona.Parameters.AddWithValue("@apellido", usuario.Apellido);
                        cmdPersona.Parameters.AddWithValue("@correo", usuario.Correo);
                        cmdPersona.Parameters.AddWithValue("@telefono", usuario.Telefono);
                        idPersona = Convert.ToInt32(cmdPersona.ExecuteScalar());
                    }

                    // Insertar usuario
                    int idUsuario;
                    using (var cmdUsuario = new NpgsqlCommand(
                        @"INSERT INTO Usuarios (id_persona, username, password, rol)
                          VALUES (@id_persona, @username, @password, @rol)
                          RETURNING id_usuario", conexion, transaccion))
                    {
                        cmdUsuario.Parameters.AddWithValue("@id_persona", idPersona);
                        cmdUsuario.Parameters.AddWithValue("@username", usuario.NombreUsuario);
                        cmdUsuario.Parameters.AddWithValue("@password", usuario.Contraseña);
                        cmdUsuario.Parameters.AddWithValue("@rol", usuario.Rol);

                        idUsuario = Convert.ToInt32(cmdUsuario.ExecuteScalar());
                    }

                    transaccion.Commit();
                    return idUsuario;
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }

        // Obtener todos los usuarios
        public List<Usuario> ObtenerUsuarios()
        {
            var usuarios = new List<Usuario>();
            using (var conexion = Conexion.ObtenerConexion())
            using (var cmd = new NpgsqlCommand(
                @"SELECT u.id_usuario, p.nombre, p.apellido, p.correo, p.telefono, u.rol
                  FROM Usuarios u
                  INNER JOIN Personas p ON u.id_persona = p.id_persona", conexion))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        usuarios.Add(new Usuario
                        {
                            IdUsuario = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Apellido = reader.GetString(2),
                            Correo = reader.GetString(3),
                            Telefono = reader.GetString(4),
                            Rol = reader.GetString(5)
                        });
                    }
                }
            }
            return usuarios;
        }

        // ✅ Eliminar usuario y persona asociada
        public bool EliminarUsuario(int idUsuario)
        {
            using (var conexion = Conexion.ObtenerConexion())
            using (var transaccion = conexion.BeginTransaction())
            {
                try
                {
                    int idPersona;
                    using (var cmdPersona = new NpgsqlCommand(
                        "SELECT id_persona FROM Usuarios WHERE id_usuario = @idUsuario", conexion, transaccion))
                    {
                        cmdPersona.Parameters.AddWithValue("@idUsuario", idUsuario);
                        idPersona = Convert.ToInt32(cmdPersona.ExecuteScalar());
                    }

                    using (var cmdEliminarUsuario = new NpgsqlCommand(
                        "DELETE FROM Usuarios WHERE id_usuario = @idUsuario", conexion, transaccion))
                    {
                        cmdEliminarUsuario.Parameters.AddWithValue("@idUsuario", idUsuario);
                        cmdEliminarUsuario.ExecuteNonQuery();
                    }

                    using (var cmdEliminarPersona = new NpgsqlCommand(
                        "DELETE FROM Personas WHERE id_persona = @idPersona", conexion, transaccion))
                    {
                        cmdEliminarPersona.Parameters.AddWithValue("@idPersona", idPersona);
                        cmdEliminarPersona.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    return true;
                }
                catch
                {
                    transaccion.Rollback();
                    return false;
                }
            }
        }

        //  Actualizar datos del usuario
        public bool ActualizarUsuario(Usuario usuario)
        {
            using (var conexion = Conexion.ObtenerConexion())
            using (var transaccion = conexion.BeginTransaction())
            {
                try
                {
                    int idPersona;
                    using (var cmdGetPersona = new NpgsqlCommand(
                        "SELECT id_persona FROM Usuarios WHERE id_usuario = @idUsuario", conexion, transaccion))
                    {
                        cmdGetPersona.Parameters.AddWithValue("@idUsuario", usuario.IdUsuario);
                        idPersona = Convert.ToInt32(cmdGetPersona.ExecuteScalar());
                    }

                    using (var cmdPersona = new NpgsqlCommand(
                        @"UPDATE Personas
                          SET nombre = @nombre, apellido = @apellido, correo = @correo, telefono = @telefono
                          WHERE id_persona = @idPersona", conexion, transaccion))
                    {
                        cmdPersona.Parameters.AddWithValue("@idPersona", idPersona);
                        cmdPersona.Parameters.AddWithValue("@nombre", usuario.Nombre);
                        cmdPersona.Parameters.AddWithValue("@apellido", usuario.Apellido);
                        cmdPersona.Parameters.AddWithValue("@correo", usuario.Correo);
                        cmdPersona.Parameters.AddWithValue("@telefono", usuario.Telefono);
                        cmdPersona.ExecuteNonQuery();
                    }

                    using (var cmdUsuario = new NpgsqlCommand(
                        "UPDATE Usuarios SET rol = @rol WHERE id_usuario = @idUsuario", conexion, transaccion))
                    {
                        cmdUsuario.Parameters.AddWithValue("@idUsuario", usuario.IdUsuario);
                        cmdUsuario.Parameters.AddWithValue("@rol", usuario.Rol);
                        cmdUsuario.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    return true;
                }
                catch
                {
                    transaccion.Rollback();
                    return false;
                }
            }
        }

        //  Buscar usuarios
        public List<Usuario> BuscarUsuarios(string filtro)
        {
            var lista = new List<Usuario>();
            using (var conexion = Conexion.ObtenerConexion())
            using (var cmd = new NpgsqlCommand(
                @"SELECT u.id_usuario, p.nombre, p.apellido, p.correo, p.telefono, u.rol
                  FROM Usuarios u
                  INNER JOIN Personas p ON p.id_persona = u.id_persona
                  WHERE CAST(u.id_usuario AS TEXT) ILIKE @filtro
                     OR p.nombre ILIKE @filtro
                     OR p.apellido ILIKE @filtro
                     OR p.correo ILIKE @filtro
                     OR p.telefono ILIKE @filtro
                     OR u.rol ILIKE @filtro", conexion))
            {
                cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Usuario
                        {
                            IdUsuario = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Apellido = reader.GetString(2),
                            Correo = reader.GetString(3),
                            Telefono = reader.GetString(4),
                            Rol = reader.GetString(5)
                        });
                    }
                }
            }
            return lista;
        }
    }
}
