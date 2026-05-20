using NetTopologySuite.Geometries;

namespace GeoCrisis.Model
{
    public class GeoAlert
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Point Geometry { get; set; }
        public int DangerLevel { get; set; }
        public AlertCategory Category { get; set; }

        public GeoAlert(int id, string name, Point geometry, int dangerLevel, AlertCategory category)
        {
            Id = id;
            Name = name;
            Geometry = geometry;
            DangerLevel = dangerLevel;
            Category = category;
        }
    }
}