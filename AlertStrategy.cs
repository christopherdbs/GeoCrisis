using GeoCrisis.Model;

namespace GeoCrisis.Strategies
{
    public interface AlertStrategy
    {
        int CalculateSeverity(GeoAlert alert);
    }

}