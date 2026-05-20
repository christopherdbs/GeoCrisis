using GeoCrisis.Model;

namespace GeoCrisis.Strategies
{
    public class FireStrategy : AlertStrategy
    {
        public int CalculateSeverity(GeoAlert alert)
        {
            return alert.DangerLevel + 10;
        }
    }

}