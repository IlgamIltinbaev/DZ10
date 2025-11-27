using System.Collections;
using BuildingClass;
namespace BuildingFabric
{
    public class Creator
    {
        private static Hashtable buildings = new Hashtable();
        private Creator() { }
        public static ulong CreateBuild(float height)
        {
            Building building = new Building(height);
            buildings.Add(building.Id, building);
            return building.Id;
        }
        public static ulong CreateBuild(float height, int floors)
        {
            Building building = new Building(height, floors);
            buildings.Add(building.Id, building);
            return building.Id;
        }
        public static ulong CreateBuild(float height, int floors, int apartments)
        {
            Building building = new Building(height, floors, apartments);
            buildings.Add(building.Id, building);
            return building.Id;
        }
        public static ulong CreateBuild(float height, int floors, int apartments, int entrances)
        {
            Building building = new Building(height, floors, apartments, entrances);
            buildings.Add(building.Id, building);
            return building.Id;
        }

        public static void RemoveBuilding(ulong BuildId)
        {
            if (buildings.ContainsKey(BuildId))
                buildings.Remove(BuildId);
        }
    }
}
