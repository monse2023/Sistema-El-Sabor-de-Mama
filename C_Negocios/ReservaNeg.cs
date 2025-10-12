using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using C_Entidades;
using C_Datos;
using Npgsql;

namespace C_Negocio
{
    public class ReservaNeg
    {
        private readonly ReservaDatos _reservaDatos;

        public ReservaNeg()
        {
            _reservaDatos = new ReservaDatos();
        }

        public bool CrearReserva(Reserva reserva)
        {
            return _reservaDatos.CrearReserva(reserva);
        }

        public List<Reserva> ObtenerReservas()
        {
            return _reservaDatos.ObtenerReservas();
        }

        public bool ActualizarReserva(Reserva reserva)
        {
            return _reservaDatos.ActualizarReserva(reserva);
        }

        public bool EliminarReserva(int idReserva)
        {
            return _reservaDatos.EliminarReserva(idReserva);
        }
    }
}
