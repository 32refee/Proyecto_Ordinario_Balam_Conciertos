namespace Ordinario.Boletos;

public class Menu
{
    private readonly MotorVentas _motor;

    public Menu(MotorVentas motor)
    {
        _motor = motor;
    }

    public void Ejecutar()
    {
        bool salir = false;
        while (!salir)
        {
            Console.WriteLine();
            Console.WriteLine("=== BOLETOS DE CONCIERTOS ===");
            Console.WriteLine("1. Ver sesiones");
            Console.WriteLine("2. Consultar disponibilidad");
            Console.WriteLine("3. Vender boletos");
            Console.WriteLine("4. Cancelar venta");
            Console.WriteLine("5. Historial");
            Console.WriteLine("6. Comprobante por folio");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");

            switch ((Console.ReadLine() ?? "").Trim())
            {
                case "1": MostrarSesiones(); break;
                case "2": ConsultarDisponibilidad(); break;
                case "3": Vender(); break;
                case "4": Cancelar(); break;
                case "5": MostrarHistorial(); break;
                case "6": MostrarComprobante(); break;
                case "0": salir = true; Console.WriteLine("Hasta luego."); break;
                default: Console.WriteLine("Entrada inválida. Elige una opción del menú."); break;
            }
        }
    }

    private void MostrarSesiones()
    {
        foreach (var s in _motor.Catalogo)
        {
            var zonas = s.Lugares.Select(l => l.Zona).Distinct();
            Console.WriteLine($"{s.Id} | {s.Titulo} | {s.Recinto} | {s.Horario:dd/MM/yyyy HH:mm} | Zonas: {string.Join(", ", zonas)}");
        }
    }

    private void ConsultarDisponibilidad()
    {
        var sesion = PedirSesion();
        if (sesion == null) return;
        string? zona = PedirZona(sesion);
        if (zona == null) return;

        var libres = _motor.ObtenerDisponibles(sesion.Id, zona);
        string codigos = libres.Count > 0 ? string.Join(", ", libres.Select(l => l.Codigo)) : "ninguno";
        Console.WriteLine($"Quedan {libres.Count} lugares en {zona}: {codigos}");
    }

    private void Vender()
    {
        var sesion = PedirSesion();
        if (sesion == null) return;

        string cliente = Pedir("Nombre del cliente: ");
        if (cliente.Length == 0)
        {
            Console.WriteLine("El nombre del cliente es obligatorio.");
            return;
        }

        string? zona = PedirZona(sesion);
        if (zona == null) return;

        if (!int.TryParse(Pedir("Cantidad: "), out int cantidad) || cantidad <= 0)
        {
            Console.WriteLine("La cantidad debe ser un entero positivo.");
            return;
        }

        try
        {
            var venta = _motor.Vender(sesion.Id, cliente, zona, cantidad);
            Console.WriteLine("Venta confirmada.");
            Console.WriteLine(_motor.ObtenerComprobante(venta.Folio));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Venta rechazada: {ex.Message}");
        }
    }

    private void Cancelar()
    {
        if (!int.TryParse(Pedir("Folio a cancelar: "), out int folio))
        {
            Console.WriteLine("Folio inválido.");
            return;
        }

        try
        {
            _motor.Cancelar(folio);
            Console.WriteLine($"Venta {folio} cancelada y lugares liberados.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"No se pudo cancelar: {ex.Message}");
        }
    }

    private void MostrarHistorial()
    {
        var historial = _motor.Historial().OrderBy(v => v.Folio).ToList();
        if (historial.Count == 0)
        {
            Console.WriteLine("Sin ventas registradas.");
            return;
        }

        foreach (var v in historial)
        {
            string codigos = string.Join(", ", v.Lugares.Select(l => l.Codigo));
            Console.WriteLine($"Folio {v.Folio} | {v.Estado} | {v.Cliente} | {v.Sesion.Id} | {v.Zona} | {codigos} | ${v.Total:0.##} MXN");
        }
    }

    private void MostrarComprobante()
    {
        if (!int.TryParse(Pedir("Folio: "), out int folio))
        {
            Console.WriteLine("Folio inválido.");
            return;
        }

        try
        {
            Console.WriteLine(_motor.ObtenerComprobante(folio));
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static string Pedir(string mensaje)
    {
        Console.Write(mensaje);
        return (Console.ReadLine() ?? "").Trim();
    }

    private Sesion? PedirSesion()
    {
        var sesion = Catalogo.BuscarSesion(_motor.Catalogo, Pedir("ID de sesión (ej. CON-01): "));
        if (sesion == null) Console.WriteLine("Sesión no encontrada.");
        return sesion;
    }

    private static string? PedirZona(Sesion sesion)
    {
        string zonasDisponibles = string.Join(" / ", sesion.Lugares.Select(l => l.Zona).Distinct());
        string? zona = Catalogo.BuscarZona(sesion, Pedir($"Zona ({zonasDisponibles}): "));
        if (zona == null) Console.WriteLine("Zona no encontrada.");
        return zona;
    }
}