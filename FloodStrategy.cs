using GeoCrisis.Model;

namespace GeoCrisis.Strategies
{
    public class FloodStrategy : AlertStrategy
    {
        public int CalculateSeverity(GeoAlert alert)
        {
            return alert.DangerLevel * 2; 
        }
    }

}