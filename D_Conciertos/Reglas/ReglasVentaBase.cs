namespace Ordinario.Boletos;

public abstract class ReglasVentaBase : IReglasVenta
{
    protected ReglasVentaBase(int limiteGeneral)
    {
        LimiteGeneral = limiteGeneral;
    }

    protected int LimiteGeneral { get; }

    protected abstract int ObtenerLimite(Sesion sesion, SolicitudVenta solicitud);

    public string? Validar(Sesion sesion, SolicitudVenta solicitud)
    {
        if (solicitud.Cantidad <= 0)
            return "Ingrese una cantidad correcta.";

        int limite = ObtenerLimite(sesion, solicitud);
        if (solicitud.Cantidad > limite)
            return $" Solo puedes comprar un maximo de {limite} boletos.";

        return null;
    }
}