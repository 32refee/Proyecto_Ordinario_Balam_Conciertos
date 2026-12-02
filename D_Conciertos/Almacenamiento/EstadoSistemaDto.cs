namespace Ordinario.Boletos;

public class EstadoSistemaDto
{
    public string Perfil { get; set; } = "";
    public int MinutoActual { get; set; } = 0;
    public int SiguienteIdReserva { get; set; } = 1;
    public int SiguienteFolio { get; set; } = 1;
    public List<ReservaDto> Reservas { get; set; } = new();
    public Dictionary<string, List<int>> ColasEspera { get; set; } = new();
}

public class ReservaDto
{
    public int Id { get; set; }
    public string IdSesion { get; set; } = "";
    public string Cliente { get; set; } = "";
    public string Zona { get; set; } = "";
    public int Cantidad { get; set; }
    public string Estado { get; set; } = "EnEspera";
    public List<string> CodigosLugares { get; set; } = new();
    public decimal Importe { get; set; }
    public int? MinutoVencimiento { get; set; }
    public int? Folio { get; set; }
}
