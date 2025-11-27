namespace BuildingClass
{
    class Building
    {
        private static ulong _numcounter = 0;
        public ulong Id { get; }
        private float _height;
        private int _floors;
        private int _flats;
        private int _entrances;
        public ulong GenerateNewID()
        {
            _numcounter++;
            return _numcounter;
        }
        internal Building(float height)
        {
            Id = GenerateNewID();
            _height = height;
        }
        internal Building(float height, int floors)
        {
            Id = GenerateNewID();
            _height = height;
            _floors = floors;
        }
        internal Building(float height, int floors, int flats)
        {
            Id = GenerateNewID();
            _height = height;
            _floors = floors;
            _flats = flats;
        }
        internal Building(float height, int floors, int flats, int entrances)
        {
            Id = GenerateNewID();
            _height = height;
            _floors = floors;
            _flats = flats;
            _entrances = entrances;
        }
        public float HeightOfFloor(int floor)
        {
            if (floor > _floors)
            {
                return -1;
            }
            return _height / _floors * floor;
        }
        public int FlatsInEntrance(int entrance)
        {
            if (entrance > _entrances)
            {
                return -1;
            }
            else if (entrance == _entrances)
            {
                return _flats / _entrances + _flats % _entrances;
            }
            return _flats / _entrances;
        }
        public int FlatsInFloor(int floor)
        {
            int temp = _flats / _entrances;
            if (floor > _floors)
            {
                return -1;
            }
            else if (floor == _floors)
            {
                return temp / _floors + temp % _floors;
            }
            return temp / _floors;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"ID: {Id}\nHeight: {_height}\nFloors: {_floors}\nFlats: {_flats}\nEntrances: {_entrances}");
        }
    }
}
