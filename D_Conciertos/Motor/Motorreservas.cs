// =================================================================================
// GUÍA DE INTEGRACIÓN PARA GUARDADO Y RECUPERACIÓN EN EL MOTOR (MotorReservas)
// =================================================================================
// Este archivo está vacío para que implementen el motor común.
// Así es como se conecta tu parte (JSON + Guardado y Recuperación) con el Motor:
//
// 1. DEPENDENCIA EN EL CONSTRUCTOR (Escalabilidad):
//    El motor recibe el catálogo, los 4 componentes (IReglasVenta, IEstrategiaPrecio,
//    IAsignadorLugar, IFormateadorComprobante), el nombre del perfil (ej. "Conciertos")
//    y tu interfaz IAlmacenEstado (ej. new AlmacenJson("estado_conciertos.json")).{
//
// 2. RECUPERACIÓN AL INICIAR (en el constructor del motor o un método Inicializar()):
//    - Llamar a: EstadoSistemaDto dto = _almacen.Cargar(_perfil);
//      (Si el JSON es inválido o de otro perfil, Program.cs captura la excepción,
//       muestra el error al usuario y NO borra ni pisa el archivo).
//    - Restaurar:
//      a) _minutoActual = dto.MinutoActual;
//      b) _siguienteIdReserva = dto.SiguienteIdReserva;
//      c) _siguienteFolio = dto.SiguienteFolio;
//      d) Reconstruir Dictionary<int, Reserva> (por Id) y Dictionary<int, Venta> (por Folio,
//         para reservas Confirmada o Cancelada que ya tenían Folio).
//      e) Reconstruir las colas Queue<int> por (IdSesion, Zona) respetando el orden
//         de dto.ColasEspera (o el orden de llegada / Id de las reservas en EnEspera).
//      f) Marcar como ocupados los lugares de las reservas en estado Pendiente y Confirmada
//         (usando los CodigosLugares guardados y buscándolos en Sesion.Lugares).
//
// 3. GUARDADO TRAS CADA CAMBIO DE ESTADO (método privado ExportarYGuardar()):
//    - Crear un EstadoSistemaDto con el estado actual en memoria (Perfil, MinutoActual,
//      SiguienteIdReserva, SiguienteFolio, todas las Reservas convertidas a ReservaDto,
//      y las Queue<int> convertidas a Dictionary<string, List<int>>).
//    - Llamar a: _almacen.Guardar(dto);
//    - Invocar ExportarYGuardar() ÚNICAMENTE cuando la operación fue exitosa y cambió el estado:
//      * SolicitarReserva (si quedó Pendiente o EnEspera)
//      * ConfirmarReserva (si pasó a Confirmada y recibió Folio)
//      * CancelarReserva (si pasó a Cancelada, incluyendo si promovió colas)
//      * AvanzarReloj (si avanzó minutos, venció reservas o promovió colas)
//    - Si una operación es RECHAZADA, NO llamar a ExportarYGuardar().
// =================================================================================
