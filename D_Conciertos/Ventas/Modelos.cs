namespace Ordinario.Boletos;

public sealed record Lugar(string Codigo, string Zona, int Numero);

public sealed class Sesion
{
    public string Id { get; }
    public string Titulo { get; }
    public string Recinto { get; }
    public DateTime Horario { get; }
    public IReadOnlyList<Lugar> Lugares { get; }

    public Sesion(string id, string titulo, string recinto, DateTime horario, IEnumerable<Lugar> lugares)
    {
        Id = id;
        Titulo = titulo;
        Recinto = recinto;
        Horario = horario;
        Lugar[] inventario = lugares.ToArray();
        if (inventario.Select(lugar => lugar.Codigo).Distinct(StringComparer.OrdinalIgnoreCase).Count()
            != inventario.Length)
        {
            throw new ArgumentException("Los códigos deben ser únicos dentro de una sesión.", nameof(lugares));
        }

        Lugares = Array.AsReadOnly(inventario);
    }
}

public sealed class SolicitudVenta
{
    public string IdSesion { get; }
    public string Cliente { get; }
    public string Zona { get; }
    public int Cantidad { get; }

    public SolicitudVenta(string idSesion, string cliente, string zona, int cantidad)
    {
        IdSesion = idSesion.Trim();
        Cliente = cliente.Trim();
        Zona = zona.Trim();
        Cantidad = cantidad;
    }
}

public enum EstadoVenta
{
    Confirmada,
    Cancelada
}

public sealed class Venta
{
    public int Folio { get; }
    public Sesion Sesion { get; }
    public string Cliente { get; }
    public string Zona { get; }
    public IReadOnlyList<Lugar> Lugares { get; }
    public decimal Total { get; }
    public EstadoVenta Estado { get; private set; } = EstadoVenta.Confirmada;

    internal Venta(int folio, Sesion sesion, SolicitudVenta solicitud, IEnumerable<Lugar> lugares, decimal total)
    {
        Folio = folio;
        Sesion = sesion;
        Cliente = solicitud.Cliente;
        Zona = solicitud.Zona;
        Lugares = Array.AsReadOnly(lugares.ToArray());
        Total = total;
    }

    internal void Cancelar()
    {
        if (Estado == EstadoVenta.Cancelada)
        {
            throw new InvalidOperationException("La venta ya está cancelada.");
        }

        Estado = EstadoVenta.Cancelada;
    }
}
