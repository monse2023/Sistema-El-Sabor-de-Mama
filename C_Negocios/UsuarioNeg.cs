using C_Entidades;
using C_Datos;
using System;
using System.Collections.Generic;

namespace C_Negocios
{
    public class UsuarioNeg
    {
        private UsuarioDatos usuarioDatos = new UsuarioDatos();

        public List<Usuario> ObtenerUsuarios()
        {
            return usuarioDatos.ObtenerUsuarios();
        }

        public bool AgregarUsuario(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario) || string.IsNullOrWhiteSpace(usuario.Contraseña))
                throw new ArgumentException("Usuario y contraseña son obligatorios");

            return usuarioDatos.AgregarUsuario(usuario);
        }

        public bool ActualizarUsuario(Usuario usuario)
        {
            if (usuario.Id <= 0)
                throw new ArgumentException("ID inválido");

            return usuarioDatos.ActualizarUsuario(usuario);
        }

        public bool EliminarUsuario(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            return usuarioDatos.EliminarUsuario(id);
        }
    }
}
