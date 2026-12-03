namespace Ordinario.Boletos;

public class ReglasConcierto : ReglasVentaBase
{
    private static readonly Dictionary<string, int> LimitesPorZona = new(StringComparer.OrdinalIgnoreCase)
    {
        [Catalogo.General] = 2,
        [Catalogo.Vip] = 1
    };

    public ReglasConcierto() : base(2) { }

    // General permite 2 por compra y VIP permite 1; cualquier otra zona usa LimiteGeneral.
    protected override int ObtenerLimite(Sesion sesion, SolicitudVenta solicitud)
    {
        return LimitesPorZona.TryGetValue(solicitud.Zona.Trim(), out int limite)
            ? limite
            : LimiteGeneral;
    }
}
