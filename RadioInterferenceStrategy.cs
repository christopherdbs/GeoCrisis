using GeoCrisis.Model;

namespace GeoCrisis.Strategies
{
    public class RadioInterferenceStrategy : AlertStrategy
    {
        public int CalculateSeverity(GeoAlert alert)
        {
            return alert.DangerLevel + 5;
        }
    }
}