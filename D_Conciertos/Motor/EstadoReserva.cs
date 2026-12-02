using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ordinario.boletos
{
    public enum EstadoReserva
    {
        EnEspera,
        Pendiente,
        Confirmado,
        Cancelada,
        Vencida

    }


    public enum ZonaReserva
    {
        General,
        Vip,
        Plata
    }

    public enum EstatusReserva
    {
        EnEspera,
        Confirmada,
        Cancelada,
        Vencida
    }
}
