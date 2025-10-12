using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Entidades
{
    public class Reserva
    {
        public int IdReserva { get; set; }
        public int IdCliente { get; set; }
        public int IdMesa { get; set; }
        public DateTime FechaReserva { get; set; }     // Fecha de la reserva
        public TimeSpan HoraReserva { get; set; }      // Hora de la reserva
        public int NumeroPersonas { get; set; }
        public string Estado { get; set; }             // Ej: Pendiente, Confirmada, Cancelada

        // Propiedades adicionales para mostrar datos combinados
        public string NombreCliente { get; set; }
        public string NombreMesa { get; set; }

        public Reserva() { }

        public Reserva(int idReserva, int idCliente, int idMesa, DateTime fechaReserva, TimeSpan horaReserva, int numeroPersonas, string estado)
        {
            IdReserva = idReserva;
            IdCliente = idCliente;
            IdMesa = idMesa;
            FechaReserva = fechaReserva;
            HoraReserva = horaReserva;
            NumeroPersonas = numeroPersonas;
            Estado = estado;
        }
    }
}