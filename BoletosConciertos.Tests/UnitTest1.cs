using Ordinario.Boletos;

namespace BoletosConciertos.Tests;

public class MotorVentasTests
{
    private static MotorVentas CrearMotor() => new(
        Catalogo.Crear(),
        new ReglasConcierto(),
        new PrecioConcierto(),
        new AsignadorOrdenRegistro(),
        new ComprobanteConcierto());

    [Fact]
    public void EjemplosDeReferenciaPdf_DebenCoincidirExactamente()
    {
        var motor = CrearMotor();

        var v1 = motor.Vender("CON-01", "Ana", "General", 2);
        Assert.Equal(1, v1.Folio);
        Assert.Equal(new[] { "G-03", "G-01" }, v1.Lugares.Select(l => l.Codigo));
        Assert.Equal(500m, v1.Total);

        var v2 = motor.Vender(new SolicitudVenta("CON-02", "Sol", "General", 2));
        Assert.Equal(2, v2.Folio);
        Assert.Equal(new[] { "G-03", "G-01" }, v2.Lugares.Select(l => l.Codigo));
        Assert.Equal(600m, v2.Total);
    }

    [Fact]
    public void VentaRechazada_ConservaInventarioYFolioSiguiente()
    {
        var motor = CrearMotor();

        // VIP máximo 1 por compra
        Assert.Throws<InvalidOperationException>(() => motor.Vender("CON-01", "Luis", "VIP", 2));

        Assert.Equal(7, motor.ObtenerDisponibles("CON-01", "VIP").Count);

        var v1 = motor.Vender(" con-01 ", "Luis", " vip ", 1);
        Assert.Equal(1, v1.Folio);
        Assert.Equal("V-03", v1.Lugares[0].Codigo);
        Assert.Equal(400m, v1.Total);
    }

    [Fact]
    public void CancelarVenta_LiberaLugaresYRechazaRepetidas()
    {
        var motor = CrearMotor();

        var v1 = motor.Vender("CON-01", "Ana", "General", 2); // G-03, G-01
        motor.Cancelar(v1.Folio);

        Assert.Equal(EstadoVenta.Cancelada, motor.Historial()[0].Estado);
        var disponibles = motor.ObtenerDisponibles("CON-01", "General");
        Assert.Equal(7, disponibles.Count);
        Assert.Equal("G-03", disponibles[0].Codigo);

        Assert.Throws<InvalidOperationException>(() => motor.Cancelar(v1.Folio));
        Assert.Throws<InvalidOperationException>(() => motor.Cancelar(999));
    }

    [Fact]
    public void Comprobante_IncluyeCamposRequeridos()
    {
        var motor = CrearMotor();
        var venta = motor.Vender("CON-02", "Sol", "General", 2);

        string comprobante = motor.ObtenerComprobante(venta.Folio);

        Assert.Contains("PASE DE CONCIERTO", comprobante);
        Assert.Contains("Concierto: Sones de la ciudad", comprobante);
        Assert.Contains("Accesos a la zona: 2", comprobante);
        Assert.Contains("$600 MXN", comprobante);
    }
}
