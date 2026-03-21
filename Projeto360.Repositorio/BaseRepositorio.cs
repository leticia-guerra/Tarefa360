public abstract class BaseRepositorio
{
    protected readonly Projeto360Contexto _contexto;

    public BaseRepositorio(Projeto360Contexto contexto)
    {
        _contexto = contexto;
    }
}