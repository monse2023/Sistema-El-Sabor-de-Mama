using C_Entidades;
using C_Datos;
using System;
using System.Collections.Generic;

namespace C_Negocios
{
    public class ClienteNeg
    {
        private ClienteDatos clienteDatos = new ClienteDatos();

        public List<Cliente> ObtenerClientes()
        {
            return clienteDatos.ObtenerClientes();
        }

        public bool AgregarCliente(Cliente cliente)
        {
            if (cliente.Id <= 0)
                throw new ArgumentException("Debe seleccionar una persona válida");

            return clienteDatos.AgregarCliente(cliente);
        }

        public bool ActualizarCliente(Cliente cliente)
        {
            if (cliente.Id <= 0)
                throw new ArgumentException("ID inválido");

            return clienteDatos.ActualizarCliente(cliente);
        }

        public bool EliminarCliente(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            return clienteDatos.EliminarCliente(id);
        }
    }
}
