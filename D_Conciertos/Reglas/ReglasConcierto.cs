namespace Ordinario.Boletos;

public class ReglasConcierto : ReglasVentaBase
{
    public ReglasConcierto() : base(2) { }

    // General permite 2 por compra y VIP permite 1.
    protected override int ObtenerLimite(Sesion sesion, SolicitudVenta solicitud)
    {
        if (solicitud.Zona.Equals(Catalogo.General, StringComparison.OrdinalIgnoreCase)) return 2;
        if (solicitud.Zona.Equals(Catalogo.Vip, StringComparison.OrdinalIgnoreCase)) return 1;
        return LimiteGeneral;
    }
}
