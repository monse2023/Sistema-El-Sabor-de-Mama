using C_Entidades;
using C_Datos;
using System;
using System.Collections.Generic;

namespace C_Negocios
{
    public class MesaNeg
    {
        private MesaDatos mesaDatos = new MesaDatos();

        public List<Mesa> ObtenerMesas()
        {
            return mesaDatos.ObtenerMesas();
        }

        public bool AgregarMesa(Mesa mesa)
        {
            if (string.IsNullOrWhiteSpace(mesa.Nombre))
                throw new ArgumentException("El nombre de la mesa es obligatorio");

            if (mesa.Capacidad <= 0)
                throw new ArgumentException("La capacidad debe ser mayor a 0");

            return mesaDatos.AgregarMesa(mesa);
        }

        public bool ActualizarMesa(Mesa mesa)
        {
            if (mesa.Id <= 0)
                throw new ArgumentException("ID inválido");

            return mesaDatos.ActualizarMesa(mesa);
        }

        public bool EliminarMesa(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            return mesaDatos.EliminarMesa(id);
        }
    }
}
