namespace Veterinaria.Web.Services;

public interface IContadorVisitas
{
    int Incrementar();
}

public class ContadorVisitas : IContadorVisitas
{
    private int _valor;

    public int Incrementar() => Interlocked.Increment(ref _valor);
}
