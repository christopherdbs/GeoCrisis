using System;
using System.Collections.Generic;
using GeoCrisis.Model;
using System.Net.Http;
using System.Text.Json;
using NetTopologySuite.Geometries;

namespace GeoCrisis.Infrastructure
{
    public class GeoServerProvider : IGeoDataSource
    {
        private static GeoServerProvider? _instance;
        private static readonly object _lock = new object();
        private readonly HttpClient _httpClient;
        private readonly string _geoserverWfsUrl = "http://localhost:8080/geoserver/geocrisis/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=geocrisis%3Acrises&outputFormat=application%2Fjson&maxFeatures=50";
        private GeoServerProvider() 
        {
            _httpClient = new HttpClient();
        }

        public static GeoServerProvider GetInstance()
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new GeoServerProvider();
                }
                return _instance;
            }
        }

        public List<GeoAlert> GetAlerts()
        {
            var alertsList = new List<GeoAlert>();
            Console.WriteLine("Fetching alerts from GeoServer WFS endpoint...");

            try
            {
                string geoResponse = _httpClient.GetStringAsync(_geoserverWfsUrl).GetAwaiter().GetResult();

                using (JsonDocument doc = JsonDocument.Parse(geoResponse))
                {
                    JsonElement features = doc.RootElement.GetProperty("features");

                    foreach (JsonElement feature in features.EnumerateArray())
                    {
                        JsonElement properties = feature.GetProperty("properties");
                        int id = properties.GetProperty("id").GetInt32();
                        string name = properties.GetProperty("name").GetString();
                        int dangerLevel = properties.GetProperty("danger_lev").GetInt32();
                        
                        string categoryStr = properties.GetProperty("category").GetString();
                        AlertCategory category = (AlertCategory)Enum.Parse(typeof(AlertCategory), categoryStr, true);

                        JsonElement coordinates = feature.GetProperty("geometry").GetProperty("coordinates");
                        double lon = coordinates[0].GetDouble();
                        double lat = coordinates[1].GetDouble();

                        Point geometry = new Point(lon, lat);

                        var alert = new GeoAlert(id, name, geometry, dangerLevel, category);
                        alertsList.Add(alert);
                    }
                }
                Console.WriteLine($"{alertsList.Count} alerts fetched !");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: Impossible to fetch alerts : {ex.Message}");
                alertsList.Add(new GeoAlert(999, "Fallback Alert (Connexion Offline)", new Point(4.44, 50.88), 10, AlertCategory.FLOOD));
            }

            return alertsList;
        }
    }
}