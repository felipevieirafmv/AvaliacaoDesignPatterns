public class MeioTransporte
{
    public float DistanciaKM { get; set; }
    public float PesoKG { get; set; }
    public float TaxaPorMedida { get; protected set; }

    public virtual float CalcularTaxa()
    {
        return 10f;
    }
}
