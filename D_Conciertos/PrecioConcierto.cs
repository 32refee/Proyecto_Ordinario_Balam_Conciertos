namespace Ordinario.Boletos;

public class PrecioConcierto : IEstrategiaPrecio
{
    private const decimal Recargo = 50m;
    private static readonly TimeSpan HoraRecargo = new(20, 0, 0);

    public decimal CalcularTotal(Sesion sesion, SolicitudVenta solicitud, IReadOnlyList<Lugar> lugares)
    {
        decimal tarifa = PrecioBase(solicitud.Zona);
        if (sesion.Horario.TimeOfDay >= HoraRecargo)
            tarifa += Recargo;
        return tarifa * lugares.Count;
    }

    private static decimal PrecioBase(string zona)
    {
        if (zona.Equals(Catalogo.Vip, StringComparison.OrdinalIgnoreCase)) return 400m;
        return 250m;
    }
}