namespace Ordinario.Boletos;

// Devuelve null si se permite la compra o un mensaje si debe rechazarse.
public interface IReglasVenta
{
    string? Validar(Sesion sesion, SolicitudVenta solicitud);
}

public interface IEstrategiaPrecio
{
    decimal CalcularTotal(Sesion sesion, SolicitudVenta solicitud, IReadOnlyList<Lugar> lugares);
}

public interface IAsignadorLugar
{
    // El motor entrega solo lugares libres de la zona solicitada.
    IReadOnlyList<Lugar> Asignar(IReadOnlyList<Lugar> disponibles, int cantidad);
}

public interface IFormateadorComprobante
{
    string Generar(Venta venta);
}
