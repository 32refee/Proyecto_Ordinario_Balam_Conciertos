using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace Ordinario.Boletos
{
    public class Reserva
    {
        public int Id {get;}
        public SolicitudVenta Solicitud {get;}

        public EstadoReserva Estado {get; private set;}
        public IReadOnlyList<Lugar> Lugares {get; private set;}
        public decimal Importe {get; private set;}
        public int? VencimientoMinuto {get; private set;}
        public Venta? venta {get; private set;}
        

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
        
        
        
        
        public void Apartar( IReadOnlyList<Lugar> Lugares, decimal Importe, int Vencimiento)
        {
            if (Estado != EstadoReserva.EnEspera)
            {
                throw new InvalidOperationException("La reserva no se encuentra en espera");
            }
            Estado = EstadoReserva.Pendiente;
            this.Lugares = Lugares;
            this.Importe = Importe;
            this.VencimientoMinuto = Vencimiento;
        }

        public void Confirmar(Venta venta)

        {
            if (Estado != EstadoReserva.Pendiente)
            {
                throw new InvalidOperationException("La reserva no se encuentra pendiente");
            }
            Estado = EstadoReserva.Confirmado;
            this.venta = venta;
        }     

        public void Cancelar()
        {
            if (Estado == EstadoReserva.Cancelada || Estado == EstadoReserva.Vencida)
            {
                throw new InvalidOperationException("La reserva ya se efectuo o fue cancelada");
            }
            Estado = EstadoReserva.Cancelada;
            this.venta?.Cancelar();
        }   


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