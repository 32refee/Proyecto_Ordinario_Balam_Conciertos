using Ordinario.Boletos;

var motor = new MotorVentas(
    Catalogo.Crear(),
    new ReglasConcierto(),
    new PrecioConcierto(),
    new AsignadorOrdenRegistro(),
    new ComprobanteConcierto());

new Menu(motor).Ejecutar();