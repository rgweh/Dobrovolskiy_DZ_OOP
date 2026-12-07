using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ6Dobrovolskiy
{
    internal class Block
    {
        public Color Color;
        public Point[] Points;
        public int Speed;
        public static Random rand = new Random();

        private int _currentPoint = 0;

        public Block(Color color, int MaxX, int MaxY)
        {
            Color = color;
            Speed = rand.Next(1, 9);

            int pointAmount = rand.Next(2, 5);
            Point[] points = new Point[pointAmount];
            for(int i = 0; i < pointAmount; i++)
            {
                points[i] = new Point(rand.Next(MaxX), rand.Next(MaxY));
            }

            Points = points;
        }

        public Point NextPoint()
        {
            _currentPoint = (_currentPoint + 1) % Points.Length;
            return Points[_currentPoint];
        }
    }
}
