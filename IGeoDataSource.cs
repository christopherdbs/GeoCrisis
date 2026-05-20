using System;
using System.Collections.Generic;
using GeoCrisis.Model;

namespace GeoCrisis.Infrastructure
{
    public interface IGeoDataSource
    {
        List<GeoAlert> GetAlerts();
    }
}