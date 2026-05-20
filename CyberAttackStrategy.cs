using GeoCrisis.Model;

namespace GeoCrisis.Strategies
{
    public class CyberAttackStrategy : AlertStrategy
    {
        public int CalculateSeverity(GeoAlert alert)
        {
            return alert.DangerLevel * 3;
        }
    }

}