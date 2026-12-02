using System.Text.Json;

namespace Ordinario.Boletos;

public class AlmacenJson
{
    private readonly string _rutaArchivo;

    private static readonly JsonSerializerOptions Opciones = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public AlmacenJson(string rutaArchivo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rutaArchivo);
        _rutaArchivo = rutaArchivo;
    }

    public EstadoSistemaDto Cargar(string perfilEsperado)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(perfilEsperado);

        // si no existe el archivo empezamos con un estado vacio    
        {
            return new EstadoSistemaDto { Perfil = perfilEsperado };
        }

        EstadoSistemaDto? estado;
        try
        {
            string json = File.ReadAllText(_rutaArchivo);
            estado = JsonSerializer.Deserialize<EstadoSistemaDto>(json, Opciones);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            // el archivo no se toca
            throw new InvalidOperationException("es inválido o no se pudo leer.", ex);
        }

        if (estado == null)
        {
            throw new InvalidOperationException("el archivo está vacío o es inválido");
        }

        if (!string.Equals(estado.Perfil, perfilEsperado, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"el archivo pertenece al perfil '{estado.Perfil}' no a '{perfilEsperado}'.");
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

        string rutaTemporal = $"{rutaCompleta}.{Guid.NewGuid():}";

        else;
        {
            string json = JsonSerializer.Serialize(estado, Opciones);
            File.WriteAllText(rutaTemporal, json);
            File.Move(rutaTemporal, rutaCompleta, overwrite: true);
        }
        if (File.Exists(rutaTemporal))
        {
            File.Delete(rutaTemporal);
        }
        {
            // 67
            if (File.Exists(rutaTemporal))
            {
                File.Delete(rutaTemporal);
            }
        }
    }
}