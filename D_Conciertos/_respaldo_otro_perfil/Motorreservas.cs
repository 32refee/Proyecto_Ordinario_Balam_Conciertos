using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ordinario.Boletos
{
    public class Motor
    {
        // Duración del apartado en minutos simulados. Si piden otro plazo, se cambia solo aquí.
        private const int MinutosApartado = 10;


        // variables del motor
        private List<Sesion> sesiones {get;}
        private IReglasVenta _reglas {get;}
        private IEstrategiaPrecio _estrategia {get;}
        private IAsignadorLugar _asignador {get;}
        private IFormateadorComprobante _formateador {get;}
        private Dictionary<int, Reserva> reservas {get;}
        // usamoa diccionarios en esta para poder juntar las reservas y ventas con sus ids
        private Dictionary<int, Venta> ventas {get;}
        private int _siguienteId {get; set;}
        private int _reloj {get; set;}
        private int _siguienteFolio {get; set;}
        private Dictionary<string, Queue<Reserva>> _colas {get;}
        // se usan diccionarios para poder tener colas de espera por zona y sesion
        // asis epueden separar por general, vip etc


        // constructor del motor, se le pasan las reglas y las estrategias, tambien las sesiones a manejar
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

        // ---------- Lectura para el menú ----------

        public int Reloj => _reloj;
        public IReadOnlyList<Sesion> Sesiones => sesiones;

        // en estas dos se usa el => para que Reloj apunte a la variable privada _reloj 
        // y se pueda modificar solo internamente

        // ---------- Ayudantes de texto ----------

        // este metodo haceel texto en mayusculas y el trim le quita los espacios, asi es solo texto
        private string Normalizar(string texto)
        {
           return texto.Trim().ToUpperInvariant();
        }


        // compara dos textos normalizados, devuelve true si son iguales
        private bool TextosIguales(string texto, string texto2)
        {
            return Normalizar(texto) == Normalizar(texto2);
        }

        // esto toma la zona y la sesion y devuelve una llave unica para esa combinacion
        // ejemplo: "VIP | CON-01" 
        private string LlaveCola(string zona, string sesionId)
        {
            string nuevazona = Normalizar(zona);
            string nuevoid = Normalizar(sesionId);

            return $"{nuevazona} | {nuevoid}";
        }

        // ---------- Ayudantes de búsqueda ----------

        // busca la sesion por id con el metodo TextosIguales, devuelve null si no la encuentra, no tiene mensaje porque no siempre debe existir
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

        // lo mismo que el anterior pero para reservas
        // este si lanza error si no la encuentra, porque se supone que ya existe
        private Reserva BuscarReserva(int id)
        {
            if (!reservas.TryGetValue(id, out Reserva? reserva))
            {
                throw new InvalidOperationException($"No existe la reserva con id {id}.");
            }
            return reserva;
        }

        private IReadOnlyList<Lugar> LugaresLibres (Sesion sesion, string zona)
        {
            var lugaresOcupados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            // crea un hashset (ocupamos los indices para que la busqueda sea casi instantanea) de los lugares ocupados

            foreach (var reserva in reservas.Values)
            {
                if (TextosIguales(reserva.Solicitud.IdSesion, sesion.Id) && (reserva.Estado == EstadoReserva.Confirmada || reserva.Estado == EstadoReserva.Pendiente))
                // aqui, si la reserva es de la sesion que estamos buscando y esta confirmada o pendiente, se agregan los lugares ocupados a la lista
                {
                    foreach ( var lugar in reserva.Lugares)
                    {
                        lugaresOcupados.Add(lugar.Codigo);
                        // se agrega el lugar si esta ocupado
                    }
                }
            }

            var lugaresLibres = new List<Lugar>();
            // hacemos una lista de lugares libres
            // no ocupamos hash porque ocupamos registrarlo en el orden que se registraron en la sesion, para que no se colisionen

            foreach (var lugar in sesion.Lugares)
            {
                if (TextosIguales(lugar.Zona, zona) && !lugaresOcupados.Contains(lugar.Codigo))
                {
                    lugaresLibres.Add(lugar);
                    // lo agregamos si es de la zona que estamos buscando y no esta ocupado
                }
            }

            return lugaresLibres;
        }

        //=================================================================================================================================================

        // ---------- Colas de espera ----------

        // Devuelve la cola de esa sesión y zona; la crea si todavía no existe.
        private Queue<Reserva> ObtenerCola(string zona, string sesionId)
        {
            string llave = LlaveCola(zona, sesionId);
            if (!_colas.TryGetValue(llave, out Queue<Reserva>? cola))
            {
                cola = new Queue<Reserva>();
                _colas.Add(llave, cola);
            }
            return cola;
        }

        // Una Queue no deja sacar a alguien de en medio: se reconstruye sin esa reserva.
        private void QuitarDeCola(Reserva reserva)
        {
            Queue<Reserva> cola = ObtenerCola(reserva.Solicitud.Zona, reserva.Solicitud.IdSesion);
            List<Reserva> restantes = cola.Where(r => r.Id != reserva.Id).ToList();
            cola.Clear();
            foreach (Reserva r in restantes)
            {
                cola.Enqueue(r);
            }
        }

        // Promueve en orden a quienes quepan. Si la primera no cabe, se detiene:
        // las demás esperan aunque pidan menos.
        private void PromoverCola(Sesion sesion, string zona)
        {
            Queue<Reserva> cola = ObtenerCola(zona, sesion.Id);
            while (cola.Count > 0)
            {
                Reserva primera = cola.Peek();
                IReadOnlyList<Lugar> libres = LugaresLibres(sesion, zona);
                int cantidad = primera.Solicitud.Cantidad;

                if (cantidad > libres.Count)
                {
                    break;
                }

                IReadOnlyList<Lugar> asignados = _asignador.Asignar(libres, cantidad);
                decimal importe = _estrategia.CalcularTotal(sesion, primera.Solicitud, asignados);

                cola.Dequeue();
                primera.Apartar(asignados, importe, _reloj + MinutosApartado);
            }
        }

        // ---------- Operaciones ----------

        public Reserva Solicitar(SolicitudVenta solicitud)
        {
            Sesion? sesion = BuscarSesion(solicitud.IdSesion);
            if (sesion == null)
            {
                throw new InvalidOperationException($"No existe la sesión '{solicitud.IdSesion}'.");
            }
            if (solicitud.Cantidad <= 0)
            {
                throw new InvalidOperationException("La cantidad debe ser un entero positivo.");
            }

            int cupoZona = sesion.Lugares.Count(l => TextosIguales(l.Zona, solicitud.Zona));
            if (cupoZona == 0)
            {
                throw new InvalidOperationException($"La zona '{solicitud.Zona}' no existe en la sesión {sesion.Id}.");
            }
            if (solicitud.Cantidad > cupoZona)
            {
                throw new InvalidOperationException($"La zona solo tiene {cupoZona} lugares en total.");
            }

            string? motivo = _reglas.Validar(sesion, solicitud);
            if (motivo != null)
            {
                throw new InvalidOperationException(motivo);
            }

            // Ya todo está validado: recién ahora se gasta un id.
            Reserva reserva = new Reserva(_siguienteId, solicitud);
            _siguienteId++;
            reservas.Add(reserva.Id, reserva);

            ObtenerCola(solicitud.Zona, sesion.Id).Enqueue(reserva);
            PromoverCola(sesion, solicitud.Zona);
            return reserva;
        }

        public Reserva Solicitar(string idSesion, string cliente, string zona, int cantidad)
        {
            return Solicitar(new SolicitudVenta(idSesion, cliente, zona, cantidad));
        }

        public Venta Confirmar(int idReserva)
        {
            Reserva reserva = BuscarReserva(idReserva);

            if (reserva.Estado != EstadoReserva.Pendiente)
            {
                throw new InvalidOperationException("Solo se pueden confirmar reservas pendientes.");
            }
            if (reserva.VencimientoMinuto <= _reloj)
            {
                throw new InvalidOperationException("La reserva ya venció.");
            }

            Sesion? sesion = BuscarSesion(reserva.Solicitud.IdSesion);
            if (sesion == null)
            {
                throw new InvalidOperationException("La sesión de la reserva ya no existe en el catálogo.");
            }

            Venta venta = new Venta(_siguienteFolio, sesion, reserva.Solicitud, reserva.Lugares, reserva.Importe);
            reserva.Confirmar(venta);
            ventas.Add(venta.Folio, venta);
            _siguienteFolio++;
            return venta;
        }

        public void Cancelar(int idReserva)
        {
            Reserva reserva = BuscarReserva(idReserva);
            bool estabaEnEspera = reserva.Estado == EstadoReserva.EnEspera;

            reserva.Cancelar(); // lanza error si ya estaba cancelada o vencida

            if (estabaEnEspera)
            {
                QuitarDeCola(reserva);
            }

            Sesion? sesion = BuscarSesion(reserva.Solicitud.IdSesion);
            if (sesion != null)
            {
                PromoverCola(sesion, reserva.Solicitud.Zona);
            }
        }

        public void AvanzarReloj(int minutos)
        {
            if (minutos <= 0)
            {
                throw new InvalidOperationException("Los minutos deben ser un entero positivo.");
            }

            _reloj += minutos;

            List<Reserva> vencidas = reservas.Values
                .Where(r => r.Estado == EstadoReserva.Pendiente && r.VencimientoMinuto <= _reloj)
                .OrderBy(r => r.Id)
                .ToList();

            // Primero vencen todas
            foreach (Reserva r in vencidas)
            {
                r.Vencer();
            }

            // y después se atienden las colas afectadas.
            foreach (Reserva r in vencidas)
            {
                Sesion? sesion = BuscarSesion(r.Solicitud.IdSesion);
                if (sesion != null)
                {
                    PromoverCola(sesion, r.Solicitud.Zona);
                }
            }
        }

        // ---------- Consultas ----------

        public IReadOnlyList<Lugar> ConsultarDisponibles(string idSesion, string zona)
        {
            Sesion? sesion = BuscarSesion(idSesion);
            if (sesion == null)
            {
                throw new InvalidOperationException($"No existe la sesión '{idSesion}'.");
            }
            return LugaresLibres(sesion, zona);
        }

        public IReadOnlyList<Reserva> Historial()
        {
            return reservas.Values.OrderBy(r => r.Id).ToList();
        }

        public string ObtenerComprobante(int folio)
        {
            if (!ventas.TryGetValue(folio, out Venta? venta))
            {
                throw new InvalidOperationException($"No existe el folio {folio}.");
            }
            return _formateador.Generar(venta);
        }
    }
}
