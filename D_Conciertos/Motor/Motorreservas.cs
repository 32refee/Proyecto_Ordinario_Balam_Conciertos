using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ordinario.Boletos
{
    public class Motor
    {
        private List<Sesion> sesiones {get;}
        private IReglasVenta _reglas {get;}
        private IEstrategiaPrecio _estrategia {get;}
        private IAsignadorLugar _asignador {get;}
        private IFormateadorComprobante _formateador {get;}
        private Dictionary<int, Reserva> reservas {get;}
        private Dictionary<int, Venta> ventas {get;}
        private int _siguienteId {get; set;}
        private int _reloj {get; set;}
        private int _siguienteFolio {get; set;}
        private Dictionary<string, Queue<Reserva>> _colas {get;}

        public Motor(IReglasVenta reglas, IEstrategiaPrecio estrategia, IAsignadorLugar asignador, IFormateadorComprobante formateador, List<Sesion> sesiones)
        {
            this._reglas = reglas;
            this._estrategia = estrategia;
            this._asignador = asignador;
            this._formateador = formateador;
            this.sesiones = new List<Sesion>(sesiones);
            this.reservas = new Dictionary<int, Reserva>();
            this.ventas = new Dictionary<int, Venta>();
            this._siguienteId = 1;
            this._reloj = 0;
            this._siguienteFolio = 1;
            this._colas = new Dictionary<string, Queue<Reserva>>();
        }

        private string Normalizar(string texto)
        {
           return texto.Trim().ToUpperInvariant();
        }

        private bool TextosIguales(string texto, string texto2)
        {
            if (Normalizar(texto) == Normalizar(texto2))
            {
                return true;
            }
            return false;
        }

        private string LlaveCola(string zona, string sesionId)
        {
            string nuevazona = Normalizar(zona);
            string nuevoid = Normalizar(sesionId);

            return $"{nuevazona} | {nuevoid}";
        }


        private Sesion? BuscarSesion(string id)
        {
            foreach (var sesion in sesiones)
            {
                
                if (TextosIguales(sesion.Id, id))
                {
                    return sesion;
                }
            }
            return null;
        
        }

        private Lugar LugaresLibres (Sesion sesion, string zona)
        {
            var lugaresOcupados = new HashSet<String>(StringComparer.OrdinalIgnoreCase);

            
            foreach (var reserva in reservas.Values)
            {
            
                if (TextosIguales(reserva.Solicitud.IdSesion, sesion.Id) && (reserva.Estado == EstadoReserva.Confirmada || reserva.Estado == EstadoReserva.Pendiente))
                {
                    foreach ( var lugar in reserva.Lugares)
                    {
                        lugaresOcupados.Add(lugar.Codigo);
                    }                
                }
            }

            var lugaresLibres = new List<Lugar>();

            foreach (var lugar in sesion.Lugares)
            {
            

                if (TextosIguales(lugar.Zona, zona) && !lugaresOcupados.Contains(lugar.Codigo))
                {
                    lugaresLibres.Add(lugar);
                }
            }

            return lugaresLibres;
        }

    

    }



}
