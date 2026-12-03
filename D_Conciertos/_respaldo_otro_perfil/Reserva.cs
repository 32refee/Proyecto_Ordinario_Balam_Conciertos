using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ordinario.Boletos
{
    public class Reserva
    {
        // creacion de variables

        public int Id {get;}
        public SolicitudVenta Solicitud {get;}

        public EstadoReserva Estado {get; private set;}
        public IReadOnlyList<Lugar> Lugares {get; private set;} // ocupa ser lista de solo lectura, para que nadie la modifique desde fuera
        public decimal Importe {get; private set;}
        public int? VencimientoMinuto {get; private set;}
        public Venta? venta {get; private set;}
        public int? Folio => venta?.Folio;

        public Reserva(int id, SolicitudVenta solicitud)
        {
            Id = id;
            Solicitud = solicitud;
            Estado = EstadoReserva.EnEspera;
            Lugares = new List<Lugar>();
            Importe = 0;
            VencimientoMinuto = null;
            venta = null;
        }

        public void Apartar(IReadOnlyList<Lugar> lugares, decimal importe, int vencimiento)
        {
            if (Estado != EstadoReserva.EnEspera)
            {
                throw new InvalidOperationException("La reserva no se encuentra en espera");
            }
            Estado = EstadoReserva.Pendiente;
            this.Lugares = lugares.ToList(); // copia, para que nadie la modifique
            // tolist es un metodo de extension que convierte cualquier coleccion en una lista
            this.Importe = importe;
            this.VencimientoMinuto = vencimiento;
        }

        // se cambia el estado de la reserva a confirmada y se asigna la venta correspondiente
        public void Confirmar(Venta venta)
        {
            if (Estado != EstadoReserva.Pendiente)
            {
                throw new InvalidOperationException("La reserva no se encuentra pendiente");
            }
            Estado = EstadoReserva.Confirmada;
            this.venta = venta;
        }

        // se cambia el estado de la reserva a cancelada
        public void Cancelar()
        {
            if (Estado == EstadoReserva.Cancelada || Estado == EstadoReserva.Vencida)
            {
                throw new InvalidOperationException("La reserva ya está cancelada o vencida");
            }
            Estado = EstadoReserva.Cancelada;
            this.venta?.Cancelar();
        }


        // se cambia el estado de la reserva a vencida
        public void Vencer()
        {
            if (Estado != EstadoReserva.Pendiente)
            {
                throw new InvalidOperationException("La reserva no se encuentra pendiente");
            }
            Estado = EstadoReserva.Vencida;
        }
    }
}