using System.Text.Json;

namespace Ordinario.Boletos;

public class AlmacenJson
{
    private readonly string _rutaArchivo;

    private static readonly JsonSerializerOptions Opciones = new()
    {
        WriteIndented = true,// espacios vacios
        PropertyNameCaseInsensitive = true
    };

    public AlmacenJson(string rutaArchivo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rutaArchivo);// Validar que la ruta no sea nula o vacía
        _rutaArchivo = rutaArchivo;
    }

    public EstadoSistemaDto Cargar(string perfilEsperado)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(perfilEsperado);

        // Si no existe el archivo, empezamos con un estado vacío
        if (!File.Exists(_rutaArchivo))
        {
            return new EstadoSistemaDto { Perfil = perfilEsperado };
        }

        EstadoSistemaDto? estado;// alamcenar
        try
        {
            string json = File.ReadAllText(_rutaArchivo);
            estado = JsonSerializer.Deserialize<EstadoSistemaDto>(json, Opciones);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            // El archivo no se toca si está corrupto o no se puede leer
            throw new InvalidOperationException("El archivo JSON es inválido o no se pudo leer.", ex);
        }

        if (estado == null)
        {
            throw new InvalidOperationException("El archivo está vacío o es inválido.");
        }

        if (!string.Equals(estado.Perfil, perfilEsperado, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"El archivo pertenece al perfil '{estado.Perfil}', no a '{perfilEsperado}'.");
        }

        estado.Reservas ??= new();
        estado.ColasEspera ??= new();

        return estado;
    }

    public void Guardar(EstadoSistemaDto estado)
    {
        ArgumentNullException.ThrowIfNull(estado);

        string rutaCompleta = Path.GetFullPath(_rutaArchivo);
        string? directorio = Path.GetDirectoryName(rutaCompleta);
        if (!string.IsNullOrEmpty(directorio))
        {
            Directory.CreateDirectory(directorio);
        }

        string rutaTemporal = $"{rutaCompleta}.{Guid.NewGuid():N}.tmp";

        try
        {
            string json = JsonSerializer.Serialize(estado, Opciones);
            File.WriteAllText(rutaTemporal, json);
            File.Move(rutaTemporal, rutaCompleta, overwrite: true);
        }
        finally
        {
            // Si File.Move falló antes de mover el temporal, se limpia aquí
            if (File.Exists(rutaTemporal))
            {
                File.Delete(rutaTemporal);
            }
        }
    }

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
}
