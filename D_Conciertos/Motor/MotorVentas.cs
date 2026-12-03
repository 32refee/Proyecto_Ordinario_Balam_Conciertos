namespace Ordinario.Boletos;

public class MotorVentas
{
    private readonly List<Sesion> _catalogo;
    private readonly IReglasVenta _reglas;
    private readonly IEstrategiaPrecio _precio;
    private readonly IAsignadorLugar _asignador;
    private readonly IFormateadorComprobante _formateador;
    private readonly Dictionary<int, Venta> _historial = new();
    private int _siguienteFolio = 1;

    public MotorVentas(
        List<Sesion> catalogo,
        IReglasVenta reglas,
        IEstrategiaPrecio precio,
        IAsignadorLugar asignador,
        IFormateadorComprobante formateador)
    {
        ArgumentNullException.ThrowIfNull(catalogo);
        ArgumentNullException.ThrowIfNull(reglas);
        ArgumentNullException.ThrowIfNull(precio);
        ArgumentNullException.ThrowIfNull(asignador);
        ArgumentNullException.ThrowIfNull(formateador);

        _catalogo = new List<Sesion>(catalogo);
        _reglas = reglas;
        _precio = precio;
        _asignador = asignador;
        _formateador = formateador;
    }

    public IReadOnlyList<Sesion> Catalogo => _catalogo;

    public IReadOnlyList<Lugar> ObtenerDisponibles(string idSesion, string zona)
    {
        Sesion sesion = ObtenerSesion(idSesion);
        string zonaCanonica = ObtenerZonaCanonica(sesion, zona);

        var ocupados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (Venta venta in _historial.Values)
        {
            if (venta.Estado == EstadoVenta.Confirmada &&
                venta.Sesion.Id.Equals(sesion.Id, StringComparison.OrdinalIgnoreCase))
            {
                foreach (Lugar lugar in venta.Lugares)
                {
                    ocupados.Add(lugar.Codigo);
                }
            }
        }

        // Conserva el orden de registro de sesion.Lugares.
        return sesion.Lugares
            .Where(l => l.Zona.Equals(zonaCanonica, StringComparison.OrdinalIgnoreCase) && !ocupados.Contains(l.Codigo))
            .ToList();
    }

    public Venta Vender(SolicitudVenta solicitud)
    {
        ArgumentNullException.ThrowIfNull(solicitud);

        if (string.IsNullOrWhiteSpace(solicitud.Cliente))
        {
            throw new InvalidOperationException("El nombre del cliente es obligatorio.");
        }

        Sesion sesion = ObtenerSesion(solicitud.IdSesion);
        string zonaCanonica = ObtenerZonaCanonica(sesion, solicitud.Zona);
        var solicitudNormalizada = new SolicitudVenta(sesion.Id, solicitud.Cliente, zonaCanonica, solicitud.Cantidad);

        string? motivoRechazo = _reglas.Validar(sesion, solicitudNormalizada);
        if (motivoRechazo != null)
        {
            throw new InvalidOperationException(motivoRechazo.Trim());
        }

        IReadOnlyList<Lugar> disponibles = ObtenerDisponibles(sesion.Id, zonaCanonica);
        if (solicitudNormalizada.Cantidad > disponibles.Count)
        {
            throw new InvalidOperationException(
                $"No hay suficientes lugares en {zonaCanonica}. Disponibles: {disponibles.Count}.");
        }

        IReadOnlyList<Lugar> asignados = _asignador.Asignar(disponibles, solicitudNormalizada.Cantidad);
        if (asignados.Count != solicitudNormalizada.Cantidad)
        {
            throw new InvalidOperationException("El asignador no entregó la cantidad de lugares solicitada.");
        }

        decimal total = _precio.CalcularTotal(sesion, solicitudNormalizada, asignados);
        var venta = new Venta(_siguienteFolio, sesion, solicitudNormalizada, asignados, total);

        _historial.Add(venta.Folio, venta);
        _siguienteFolio++;
        return venta;
    }

    public Venta Vender(string idSesion, string cliente, string zona, int cantidad)
    {
        return Vender(new SolicitudVenta(idSesion, cliente, zona, cantidad));
    }

    public void Cancelar(int folio)
    {
        Venta venta = ObtenerVenta(folio);
        venta.Cancelar();
    }

    public IReadOnlyList<Venta> Historial()
    {
        return _historial.Values.OrderBy(v => v.Folio).ToList();
    }

    public string ObtenerComprobante(int folio)
    {
        Venta venta = ObtenerVenta(folio);
        return _formateador.Generar(venta);
    }

    private Sesion ObtenerSesion(string idSesion)
    {
        Sesion? sesion = global::Ordinario.Boletos.Catalogo.BuscarSesion(_catalogo, idSesion);
        if (sesion == null)
        {
            throw new InvalidOperationException($"No existe la sesión '{idSesion}'.");
        }
        return sesion;
    }

    private static string ObtenerZonaCanonica(Sesion sesion, string zona)
    {
        string? zonaCanonica = global::Ordinario.Boletos.Catalogo.BuscarZona(sesion, zona);
        if (zonaCanonica == null)
        {
            throw new InvalidOperationException($"La zona '{zona}' no existe en la sesión {sesion.Id}.");
        }
        return zonaCanonica;
    }

    private Venta ObtenerVenta(int folio)
    {
        if (!_historial.TryGetValue(folio, out Venta? venta))
        {
            throw new InvalidOperationException($"No existe el folio {folio}.");
        }
        return venta;
    }
}
