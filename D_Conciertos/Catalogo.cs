namespace Ordinario.Boletos;

public static class Catalogo
{
    public const string General = "General";
    public const string Vip = "VIP";

    // Orden de registro de los números de cada zona.
    private static readonly int[] OrdenNumeros = { 3, 1, 5, 2, 4, 7, 6 };

    public static List<Sesion> Crear()
    {
        return new List<Sesion>
        {
            new Sesion("CON-01", "Festival Horizonte", "Foro del Parque",
                new DateTime(2027, 1, 15, 17, 0, 0), CrearLugares()),
            new Sesion("CON-02", "Sones de la ciudad", "Foro del Parque",
                new DateTime(2027, 1, 16, 21, 0, 0), CrearLugares())
        };
    }

    // Cada sesión recibe su propio inventario: General (G) y después VIP (V).
    private static List<Lugar> CrearLugares()
    {
        var lugares = new List<Lugar>();
        AgregarZona(lugares, General, "G");
        AgregarZona(lugares, Vip, "V");
        return lugares;
    }

    private static void AgregarZona(List<Lugar> lugares, string zona, string prefijo)
    {
        foreach (int numero in OrdenNumeros)
            lugares.Add(new Lugar($"{prefijo}-{numero:00}", zona, numero));
    }

    public static Sesion? BuscarSesion(IEnumerable<Sesion> sesiones, string? id)
    {
        string buscado = (id ?? "").Trim();
        return sesiones.FirstOrDefault(s => s.Id.Equals(buscado, StringComparison.OrdinalIgnoreCase));
    }

    // Devuelve el nombre canónico de la zona ("general " -> "General") o null.
    public static string? BuscarZona(Sesion sesion, string? zona)
    {
        string buscada = (zona ?? "").Trim();
        return sesion.Lugares
            .Select(l => l.Zona)
            .Distinct()
            .FirstOrDefault(z => z.Equals(buscada, StringComparison.OrdinalIgnoreCase));
    }
}
