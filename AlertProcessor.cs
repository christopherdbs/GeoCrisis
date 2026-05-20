using System;
using GeoCrisis.Model;
using GeoCrisis.Strategies;

namespace GeoCrisis.Core
{
    public class AlertProcessor
    {
        private AlertStrategy? _strategy;

        public void SetStrategy(AlertStrategy strategy)
        {
            _strategy = strategy;
        }

        public int AnalyzeCriticality(GeoAlert alert)
        {
            if (_strategy == null)
            {
                throw new InvalidOperationException("No strategy defined.");
            }

            return _strategy.CalculateSeverity(alert);
        }
    }
}