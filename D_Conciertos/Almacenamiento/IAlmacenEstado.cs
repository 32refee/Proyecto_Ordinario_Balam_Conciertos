namespace Ordinario.Boletos;

public interface IAlmacenEstado
{
    EstadoSistemaDto Cargar(string perfilEsperado);
    void Guardar(EstadoSistemaDto estado);
}
