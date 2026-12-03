using Ordinario.Boletos;

var motor = new Motor(
    new ReglasConcierto(),
    new PrecioConcierto(),
    new AsignadorOrdenRegistro(),
    new ComprobanteConcierto(),
    Catalogo.Crear());

new Menu(motor).Ejecutar();

/*
...

/*
using Ordinario.Boletos;

var motor = new MotorVentas(
    Catalogo.CrearDeportes(), 
    new ReglasDeportes(),
    new PrecioDeportes(),
    new AsignadorOrdenRegistro(),
    new ComprobanteDeportes());

new Menu(motor).Ejecutar();
*/



/*
using Ordinario.Boletos;

var motor = new MotorVentas(
    Catalogo.CrearCine(), 
    new ReglasCine(),
    new PrecioCine(),
    new AsignadorOrdenRegistro(),
    new ComprobanteCine());

new Menu(motor).Ejecutar();
*/

/*
using Ordinario.Boletos;

var motor = new MotorVentas(
    Catalogo.CrearTeatro(), 
    new ReglasTeatro(),
    new PrecioTeatro(),
    new AsignadorOrdenRegistro(),
    new ComprobanteTeatro());

new Menu(motor).Ejecutar();
*/