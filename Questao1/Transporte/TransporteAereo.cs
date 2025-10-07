public class TransporteAereo : MeioTransporte
{
    public TransporteAereo(float distanciaKM, float pesoKG)
    {
        DistanciaKM = distanciaKM;
        PesoKG = pesoKG;
        TaxaPorMedida = 2.0f;
    }

    public override float CalcularTaxa()
    {
        return base.CalcularTaxa() + this.PesoKG * this.TaxaPorMedida;
    }
}
