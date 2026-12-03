namespace Ordinario.Boletos;

public class AsignadorOrdenRegistro : IAsignadorLugar
{
    // 'disponibles' llega en orden de registro: se entregan los primeros.
    public IReadOnlyList<Lugar> Asignar(IReadOnlyList<Lugar> disponibles, int cantidad)
    {
        return disponibles.Take(cantidad).ToList();
    }
}