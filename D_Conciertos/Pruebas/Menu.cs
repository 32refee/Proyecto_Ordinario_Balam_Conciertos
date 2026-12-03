namespace Ordinario.Boletos;

public class Menu
{
    private readonly Motor _motor;

    public Menu(Motor motor)
    {
        _motor = motor;
    }

    public void Ejecutar()
    {
        bool salir = false;
        while (!salir)
        {
            Console.WriteLine();
            Console.WriteLine($"=== BOLETOS | Minuto {_motor.Reloj} ===");
            Console.WriteLine("1. Ver sesiones");
            Console.WriteLine("2. Consultar disponibilidad");
            Console.WriteLine("3. Solicitar reserva");
            Console.WriteLine("4. Confirmar reserva");
            Console.WriteLine("5. Cancelar reserva");
            Console.WriteLine("6. Avanzar reloj");
            Console.WriteLine("7. Historial");
            Console.WriteLine("8. Comprobante por folio");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");

            switch ((Console.ReadLine() ?? "").Trim())
            {
                case "1": MostrarSesiones(); break;
                case "2": ConsultarDisponibilidad(); break;
                case "3": Solicitar(); break;
                case "4": Confirmar(); break;
                case "5": Cancelar(); break;
                case "6": AvanzarReloj(); break;
                case "7": MostrarHistorial(); break;
                case "8": MostrarComprobante(); break;
                case "0": salir = true; Console.WriteLine("Hasta luego."); break;
                default: Console.WriteLine("Entrada inválida. Elige una opción del menú."); break;
            }
        }
    }

    private void MostrarSesiones()
    {
        foreach (var s in _motor.Sesiones)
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

        try
        {
            var libres = _motor.ConsultarDisponibles(sesion.Id, zona);
            string codigos = libres.Count > 0 ? string.Join(", ", libres.Select(l => l.Codigo)) : "ninguno";
            Console.WriteLine($"Quedan {libres.Count} lugares en {zona}: {codigos}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void Solicitar()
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
            var reserva = _motor.Solicitar(sesion.Id, cliente, zona, cantidad);
            if (reserva.Estado == EstadoReserva.EnEspera)
            {
                Console.WriteLine($"Reserva {reserva.Id} en espera.");
            }
            else
            {
                string codigos = string.Join(", ", reserva.Lugares.Select(l => l.Codigo));
                Console.WriteLine($"Reserva {reserva.Id} pendiente hasta el minuto {reserva.VencimientoMinuto}. Lugares: {codigos} | ${reserva.Importe:0.##} MXN");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Solicitud rechazada: {ex.Message}");
        }
    }

    private void Confirmar()
    {
        if (!int.TryParse(Pedir("ID de reserva a confirmar: "), out int id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }

        try
        {
            var venta = _motor.Confirmar(id);
            Console.WriteLine($"Reserva {id} confirmada. Folio {venta.Folio}.");
            Console.WriteLine(_motor.ObtenerComprobante(venta.Folio));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"No se pudo confirmar: {ex.Message}");
        }
    }

    private void Cancelar()
    {
        if (!int.TryParse(Pedir("ID de reserva a cancelar: "), out int id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }

        try
        {
            _motor.Cancelar(id);
            Console.WriteLine($"Reserva {id} cancelada y lugares liberados.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"No se pudo cancelar: {ex.Message}");
        }
    }

    private void AvanzarReloj()
    {
        if (!int.TryParse(Pedir("Minutos a avanzar: "), out int minutos) || minutos <= 0)
        {
            Console.WriteLine("Los minutos deben ser un entero positivo.");
            return;
        }

        try
        {
            _motor.AvanzarReloj(minutos);
            Console.WriteLine($"Reloj en el minuto {_motor.Reloj}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void MostrarHistorial()
    {
        var historial = _motor.Historial();
        if (historial.Count == 0)
        {
            Console.WriteLine("Sin reservas registradas.");
            return;
        }

        foreach (var r in historial)
        {
            string folio = r.Folio.HasValue ? r.Folio.Value.ToString() : "-";
            Console.WriteLine($"Reserva {r.Id} | {r.Estado} | Folio {folio} | {r.Solicitud.Cliente} | {r.Solicitud.IdSesion} | {r.Solicitud.Zona} | x{r.Solicitud.Cantidad}");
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
        string id = Pedir("ID de sesión (ej. CON-01): ");
        var sesion = _motor.Sesiones.FirstOrDefault(s =>
            string.Equals(s.Id.Trim(), id, StringComparison.OrdinalIgnoreCase));
        if (sesion == null) Console.WriteLine("Sesión no encontrada.");
        return sesion;
    }

    private static string? PedirZona(Sesion sesion)
    {
        var zonas = sesion.Lugares.Select(l => l.Zona).Distinct().ToList();
        string entrada = Pedir($"Zona ({string.Join(" / ", zonas)}): ");
        string? zona = zonas.FirstOrDefault(z =>
            string.Equals(z.Trim(), entrada, StringComparison.OrdinalIgnoreCase));
        if (zona == null) Console.WriteLine("Zona no encontrada.");
        return zona;
    }
}