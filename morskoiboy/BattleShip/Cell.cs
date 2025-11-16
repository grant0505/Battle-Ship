using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip
{
    class Cell: GameObject
    {
        bool breaking = false; //ячейка сломана
        bool forPlayer = false; //ячейка игрока
        bool ship = false; //на ячейки корабль
        public Cell(Point position, int size, bool forPlayer) //инициализируем
        {            
            SetPosition(position);
            SetScale(new Point(size,size));
            this.forPlayer = forPlayer;
        } 
        public void SetShip(bool value) => ship = value; //устанавливаем корабль
        public bool isShip => ship;
        public bool isBreaking => breaking;
        public override void Draw(Graphics g) //рисуем
        {
            if (!breaking) // проверяем ячейку на попадание
            {
                g.DrawRectangle(new Pen(Color.White), X, Y, Width, Height); //рисуем сетку
                if (forPlayer && ship) //если ячейка игрока и на ней корабль, то рисуем на ней корабль
                    Ship.Draw(g, X, Y);
            }                
            else
                g.FillRectangle(Brushes.Red,X, Y, Width, Height); //если ячека повреждена то закрашиваем её
        }
        public bool AttackCell() => breaking = true; //попадаем в ячейку
        public bool AttackCell(Point pos) //проверяем попадание в ячейку по координатам
        {
            if (pos.X > X && pos.X < X + Width && pos.Y > Y && pos.Y < Y + Height && !breaking)                            
                return AttackCell();    
            return false; //если ячейка уже разбита или игрок не нажал на неё, то не производим с ней действий
        }
    }
}
