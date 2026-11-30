using System.Text.Json;

namespace Ordinario.Boletos;

public class AlmacenJson : IAlmacenEstado
{
    private readonly string _rutaArchivo;

    private readonly JsonSerializerOptions _opciones = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public AlmacenJson(string rutaArchivo)
    {
        _rutaArchivo = rutaArchivo;
    }

    public EstadoSistemaDto Cargar(string perfilEsperado)
    {
        // Si no existe el archivo, empezamos con estado vacío
        if (!File.Exists(_rutaArchivo))
        {
            return new EstadoSistemaDto { Perfil = perfilEsperado };
        }

        EstadoSistemaDto? estado;
        try
        {
            string json = File.ReadAllText(_rutaArchivo);
            estado = JsonSerializer.Deserialize<EstadoSistemaDto>(json, _opciones);
        }
        catch (Exception ex)
        {
            // No tocamos el archivo para conservarlo intacto
            throw new InvalidOperationException("El archivo JSON es inválido o no se pudo leer.", ex);
        }

        if (estado == null)
        {
            throw new InvalidOperationException("El archivo JSON está vacío o es inválido.");
        }

        if (!string.Equals(estado.Perfil, perfilEsperado, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"El archivo pertenece al perfil '{estado.Perfil}', no a '{perfilEsperado}'.");
        }

        estado.Reservas ??= new();

        return estado;
    }

    public void Guardar(EstadoSistemaDto estado)
    {
        string json = JsonSerializer.Serialize(estado, _opciones);
        File.WriteAllText(_rutaArchivo, json);
    }
}
