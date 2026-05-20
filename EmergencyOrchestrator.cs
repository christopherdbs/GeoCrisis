using System;
using System.Collections.Generic;
using GeoCrisis.Model;
using GeoCrisis.Infrastructure;
using GeoCrisis.Strategies;

namespace GeoCrisis.Core
{
    public class EmergencyOrchestrator
    {
        private readonly IGeoDataSource _dataProvider;
        private readonly AlertProcessor _alertProcessor;
        private readonly Dictionary<AlertCategory, AlertStrategy> _strategiesList;
        private List<GeoAlert> _alerts;

        public EmergencyOrchestrator(IGeoDataSource dataProvider, AlertProcessor alertProcessor)
        {
            _dataProvider = dataProvider;
            _alertProcessor = alertProcessor;
            _alerts = new List<GeoAlert>();

            _strategiesList = new Dictionary<AlertCategory, AlertStrategy>
            {
                { AlertCategory.FIRE, new FireStrategy() },
                { AlertCategory.FLOOD, new FloodStrategy() },
                { AlertCategory.RADIO, new RadioInterferenceStrategy() },
                { AlertCategory.CYBER, new CyberAttackStrategy() }
            };
        }

        public void ExecutePipeline()
        {
            _alerts = _dataProvider.GetAlerts();

            if (_alerts.Count == 0)
            {
                Console.WriteLine("Orchestrator: No Alerts to process.");
                return;
            }

            foreach (var alert in _alerts)
            {
                if (_strategiesList.TryGetValue(alert.Category, out var selectedStrategy))
                {
                    _alertProcessor.SetStrategy(selectedStrategy);
                    
                    int finalSeverity = _alertProcessor.AnalyzeCriticality(alert);
                    
                    Console.WriteLine($"\nOrchestrator: Processing Alert ID: {alert.Id}");
                    Console.WriteLine($"Name : {alert.Name}");
                    Console.WriteLine($"Position : [{alert.Geometry.X}, {alert.Geometry.Y}]");
                    Console.WriteLine($"Category : {alert.Category} | Base Danger : {alert.DangerLevel}");
                    Console.WriteLine($"Final Criticality calculated by the strategy : {finalSeverity}");
                }
                else
                {
                    Console.WriteLine($"Orchestrator: No strategy found for category : {alert.Category}");
                }
            }
        }
    }
}