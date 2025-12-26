using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseWork
{
    public class Location
    {
        private char zone;
        private char rack;
        private char row;
        private int cell;

        public char Zone 
        { 
            get { return zone; }
            set
            {
                if (value < 'A' || value > 'Z')
                    throw new ArgumentException("Сектор должен быть от A до Z");

                zone = value;
            }
        }
        public char Rack
        {
            get { return rack; }
            set
            {
                if (value < '1' || value > '9')
                    throw new ArgumentException("Стелаж должен быть от 1 до 9");

                rack = value;
            }
        }
        public char Row
        {
            get { return row; }
            set
            {
                row = value;
            }
        }
        public int Cell
        {
            get { return cell; }
            set
            {
                cell = value;
            }
        }
        public Location(char zone, char rack, char row, int cell) 
        {
            Zone = zone;
            Rack = rack;
            Row = row;
            Cell = cell;
        }

        public override string ToString()
        {
            return $"{Zone}-{Rack}-{Row}-{Cell}";
        }

    }
}
