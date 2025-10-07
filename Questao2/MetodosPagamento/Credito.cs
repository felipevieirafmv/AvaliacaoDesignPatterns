public class Credito : IMetodoPagamento
{
    public void Pagar(double valor)
    {
        Console.WriteLine($"Credito: {valor}");
    }
}
