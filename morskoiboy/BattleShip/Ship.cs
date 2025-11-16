using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip
{
    class Ship
    {
        static Image image; //задаём картинку корабля
        static int Width, Height; //задаём размеры корабля
        static public void SetImage(Image value) => image = value; //устанавливаем картинку корабля
        static public void SetSize(Point size) //устанавливаем размер корабля
        {
            Width = size.X;
            Height = size.Y;
        }
        public static void Draw(Graphics g,int X,int Y) => g.DrawImage(image, X, Y, Width, Height); //рисуем
    }
}
