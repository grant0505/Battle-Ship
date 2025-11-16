using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip
{
    class Effect:GameObject
    {
        static Image image; //изображение взрыва
        public static void SetImage(Image value) => image = value; //установка изображения
        public Effect( Point position,Point size) //инициализация
        {            
            SetPosition(position);
            SetScale(size);
        }

        public override void Draw(Graphics g) => g.DrawImage(image, X, Y, Width, Height); //рисуем
    }
}
