using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip
{
    abstract class GameObject //абстрактный класс для игровых объектов
    {
        Point position; //храним позицию
        Point scale; //размер
        public void SetPosition(Point value) => position = value; //задаём позицию
        public void SetScale(Point value) => scale = value;//задаём размер
        public int X => position.X; //получаем позицию
        public int Y => position.Y;
        public int Width => scale.X; //получаем размер
        public int Height => scale.Y;
        public abstract void Draw(Graphics g); //абстрактный метод для отображения
    }
}
