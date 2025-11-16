using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BattleShip
{
    public partial class Form1 : Form
    {        
        Cell[,] playerCells; //ячейки с короблями игрока
        Cell[,] pcCells; //ячейки с короблями компьютера
        List<Effect> effects = new List<Effect>(); //эффекты взрыва
        Image back; //задний фон
        int count = 10; //количество кораблей и клеток
        bool endGame = false; //проверка на остановку игры
        public Form1()
        {
            InitializeComponent();
        }
        void Update() //обновление кадра
        {
            Bitmap frame = new Bitmap(pictureBox1.Width, pictureBox1.Height); //создаём изображение
            Graphics g = Graphics.FromImage(frame); //получаем графику из зображения
            g.DrawImage(back,0,0,frame.Width,frame.Height); //рисуем фон
            for (int i = 0; i < count; i++) //рисуем ячейки игрока и ПК
                for (int j = 0; j < count; j++)
                {
                    pcCells[i, j].Draw(g);
                    playerCells[i, j].Draw(g);
                }
            if(effects.Count != 0)//рисуем эфекты
                foreach (var i in effects) 
                    i.Draw(g);
            CheckShips(pcCells, "You WIN", g); //проверяем количество кораблей
            CheckShips(playerCells, "PC WIN", g);
            pictureBox1.BackgroundImage = frame; //отображаем кадр
        }
        Cell[,] CreateField(int offset, bool player) //создаём ячейки
        {
            int cellSize = 40; //размер ячейки
            Cell[,] cells = new Cell[count, count]; //задаём матрицу ячеее
            for (int i = 0; i < count; i++)
                for (int j = 0; j < count; j++)
                {
                    cells[i, j] = new Cell(new Point(offset + (cellSize * i), 70 + (cellSize * j)), cellSize, player); //инициализируем
                }
            return cells;
        }
        void PcAttack()//атака компьютера
        {
            Random random = new Random();
            int x , y;
            Cell cell;
            do
            { 
                x = random.Next(0, count); //находим случайные ячейки
                y = random.Next(0, count);
            } while ((cell = playerCells[x, y]).isBreaking); //ячейки должны быть не сломаны
                cell.AttackCell(); //помечаем ячейку
            if (cell.isShip) //если попали в корабль, отображаем эффект взрыва
                AddEffect(cell);
        }
        void CheckShips(Cell[,] cells, string s, Graphics g) //проверка на наличие кораблей
        {            
            foreach (var i in cells)
                if (i.isShip && !i.isBreaking) //если в ячейки корабль и по нему не попали
                {
                    return; //то перестаём проверять       
                }         
                g.DrawString(s, new Font("Arial", 50), Brushes.Black, 370, 150); //если нет кораблей то выводим надпись
                endGame = true; //останавливаем игру
        }
        void CreateShip(ref Cell[,] cells, int offset) //создаём корабли
        {
            for(int i = 0; i<count;i++)
            {
                Random random = new Random(DateTime.Now.Millisecond - offset); //создаём рандом (если без offset то позиции кораблей могут совпадать)
                int x, y;
                do
                {
                    x = random.Next(0, count);
                    y = random.Next(0, count);
                } while (cells[x, y].isShip);
                cells[x, y].SetShip(true); //устанавливаем корабль в незанятую ячейку
            }
                
        }
        void AddEffect(Cell cell) => effects.Add(new Effect(new Point(cell.X, cell.Y), new Point(40, 40))); //создаём эффект взрыва
        private void Form1_Load(object sender, EventArgs e)
        {
            back = Image.FromFile("Water.png"); //загружаем фон
            Ship.SetImage(Image.FromFile("Ship.png"));//загружаем корабль
            Ship.SetSize(new Point(40,40)); //загружаем размеры корабля
            Effect.SetImage(Image.FromFile("Explosion.png")); //загружаем эффект
            playerCells = CreateField(50, true); //создаём ячейки игрока
            pcCells = CreateField(500, false); //создаём ячейки пк
            CreateShip(ref playerCells,50); //создаём корабли
            CreateShip(ref pcCells,897);
            Update(); //обновляем кадр
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e) //проверка нажатия мыши
        {         
            if(!endGame) //если игра не закончена
                foreach(var i in pcCells) //перебераем ячейки ПК
                {
                    if(i.AttackCell(new Point(e.X, e.Y))) //если нажатие по ячейки то обрабатываем её
                    {
                        if (i.isShip)
                            AddEffect(i); //если в ней был корабль воспроизводим эффект взрыва
                        PcAttack(); //и ходит компьютер
                        Update(); // обновляем кадр
                        return;
                    }
                }
            
        }
    }
}
