using System.Text;

namespace Ordinario.Boletos;

public class ComprobanteConcierto : IFormateadorComprobante
{
    public string Generar(Venta venta)
    {
        var sb = new StringBuilder();
        sb.AppendLine("PASE DE CONCIERTO");
        sb.AppendLine($"Folio: {venta.Folio}");
        sb.AppendLine($"Estado: {venta.Estado}");
        sb.AppendLine($"Cliente: {venta.Cliente}");
        sb.AppendLine($"Concierto: {venta.Sesion.Titulo}");
        sb.AppendLine($"Recinto: {venta.Sesion.Recinto}");
        sb.AppendLine($"Horario: {venta.Sesion.Horario:dd/MM/yyyy HH:mm}");
        sb.AppendLine($"Zona: {venta.Zona}");
        sb.AppendLine($"Accesos a la zona: {venta.Lugares.Count}");
        sb.Append($"Total: ${venta.Total:0.##} MXN");
        return sb.ToString();
    }
}