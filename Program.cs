using System;
using GeoCrisis.Core;
using GeoCrisis.Infrastructure;

class Program
{
    static void Main(string[] args)
    {
        IGeoDataSource provider = GeoServerProvider.GetInstance();
        AlertProcessor processor = new AlertProcessor();
        EmergencyOrchestrator orchestrator = new EmergencyOrchestrator(provider, processor);
        orchestrator.ExecutePipeline();
    }
}