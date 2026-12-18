using System;
using Tumakov13.Homework13_1;

namespace Tumakov13.Homework13_2
{
    public class Buildings
    {
        private Building[] _buildings;

        public Buildings()
        {
            _buildings = new Building[10];
        }

        public int Count
        {
            get { return _buildings.Length; }
        }

        public Building this[int index]
        {
            get
            {
                if (index < 0 || index >= _buildings.Length)
                {
                    throw new IndexOutOfRangeException("Здание с номером " + index + " не найдено. Допустимые номера: от 0 до " + (_buildings.Length - 1) + ".");
                }

                return _buildings[index];
            }
            set
            {
                if (index < 0 || index >= _buildings.Length)
                {
                    throw new IndexOutOfRangeException("Здание с номером " + index + " не найдено. Допустимые номера: от 0 до " + (_buildings.Length - 1) + ".");
                }

                _buildings[index] = value;
            }
        }
    }
}
