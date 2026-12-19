using Raylib_cs;
using System.Numerics;
using SnakeGame.Scenes;
namespace SnakeGame.Entitys;

class Apple
{
    public Vector2 Position { get; private set; }
    public Rectangle appleHeadbox {get; set;}
    public Apple(Grid grid, Snake snake)
    {
        _spawn(grid, snake);
    }

    public void _spawn(Grid grid, Snake snake)
    {
        do
        {
            int x = Raylib.GetRandomValue(0, grid.gridColumns - 1);
            int y = Raylib.GetRandomValue(0, grid.gridRows - 1);
            Position = new Vector2(x, y);
        }
        while (snake.SnakeBody.Contains(Position)); // Evita aparecer encima de la serpiente

        float px = grid.offsetx + (Position.X * grid.cellSize);
        float py = grid.offsety + (Position.Y * grid.cellSize);
        appleHeadbox = new Rectangle(px, py, grid.cellSize, grid.cellSize);
    }

    public void Draw(Grid grid)
    {
        int px = grid.offsetx + ((int)Position.X * grid.cellSize);
        int py = grid.offsety + ((int)Position.Y * grid.cellSize);

        Raylib.DrawRectangle(px, py, grid.cellSize, grid.cellSize, Color.Red);
    }
}