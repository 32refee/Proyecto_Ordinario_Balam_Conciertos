namespace Ordinario.Boletos;

public class PrecioConcierto : IEstrategiaPrecio
{
    private const decimal Recargo = 50m;
    private static readonly TimeSpan HoraRecargo = new(20, 0, 0);
    private static readonly Dictionary<string, decimal> TarifasBase = new(StringComparer.OrdinalIgnoreCase)
    {
        [Catalogo.General] = 250m,
        [Catalogo.Vip] = 400m
    };

    public decimal CalcularTotal(Sesion sesion, SolicitudVenta solicitud, IReadOnlyList<Lugar> lugares)
    {
        decimal tarifa = PrecioBase(solicitud.Zona);
        if (sesion.Horario.TimeOfDay >= HoraRecargo)
            tarifa += Recargo;
        return tarifa * lugares.Count;
    }

    private static decimal PrecioBase(string zona)
    {
        if (TarifasBase.TryGetValue(zona.Trim(), out decimal tarifa))
            return tarifa;

        throw new InvalidOperationException($"No hay tarifa configurada para la zona '{zona}'.");
    }
}