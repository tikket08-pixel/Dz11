using System;
using Tumakov14.Attributes;

namespace Tumakov13.Homework13_1
{
    [DeveloperOrganization("Кирилл", "ШМЯНДЕКС")]
    public class Building
    {
        private static int _lastId = 0;
        private int _id;
        private double _height;
        private int _floors;
        private int _apartments;
        private int _entrances;

        public int Id
        {
            get { return _id; }
        }

        public double Height
        {
            get { return _height; }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Высота должна быть > 0, значение не изменено.");
                    return;
                }

                _height = value;
            }
        }

        public int Floors
        {
            get { return _floors; }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Этажность должна быть > 0, значение не изменено.");
                    return;
                }

                _floors = value;
            }
        }

        public int Apartments
        {
            get { return _apartments; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Количество квартир не может быть отрицательным, значение не изменено.");
                    return;
                }

                _apartments = value;
            }
        }

        public int Entrances
        {
            get { return _entrances; }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Количество подъездов должно быть > 0, значение не изменено.");
                    return;
                }

                _entrances = value;
            }
        }

        public Building()
        {
            _id = GenerateId();
        }

        public Building(double height, int floors, int apartments, int entrances)
        {
            _id = GenerateId();
            Height = height;
            Floors = floors;
            Apartments = apartments;
            Entrances = entrances;
        }

        private static int GenerateId()
        {
            _lastId++;
            return _lastId;
        }

        public double FloorHeight()
        {
            if (Floors <= 0)
            {
                return 0;
            }

            return Height / Floors;
        }

        public double ApartmentsPerEntrance()
        {
            if (Entrances <= 0)
            {
                return 0;
            }

            return (double)Apartments / Entrances;
        }

        public double ApartmentsPerFloor()
        {
            if (Floors <= 0)
            {
                return 0;
            }

            return (double)Apartments / Floors;
        }

        public void Print()
        {
            Console.WriteLine("Здание #" + Id +
                ": высота " + Height +
                " м, этажей " + Floors +
                ", квартир " + Apartments +
                ", подъездов " + Entrances);
            Console.WriteLine("  высота этажа: " + FloorHeight().ToString("0.00") + " м");
            Console.WriteLine("  квартир в подъезде: " + ApartmentsPerEntrance());
            Console.WriteLine("  квартир на этаже: " + ApartmentsPerFloor());
        }
    }
}
