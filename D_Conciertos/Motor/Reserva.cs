namespace Ordinario.Boletos
{
    public class Reserva
    {
        public int Id { get; }
        public SolicitudVenta Solicitud { get; }

        public Reserva(int id, SolicitudVenta solicitud)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
            ArgumentNullException.ThrowIfNull(solicitud);

            Id = id;
            Solicitud = solicitud;
        }
    }
}