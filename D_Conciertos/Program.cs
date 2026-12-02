using Ordinario.Boletos;

var catalogo = Catalogo.Crear();
var almacen = new AlmacenJson("estado_concierto.json", "concierto");

var motor = new MotorReservas(
    catalogo,
    new ReglasVentaConcierto(3),
    new PrecioConcierto(),
    new AsignadorConcierto(),
    new ComprobanteConcierto(),
    almacen);

new Menu(motor).Ejecutar();
