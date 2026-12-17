namespace SnakeGame.Scenes;

using Raylib_cs;
using SnakeGame.Entitys;
using System.Dynamic;
using System.Numerics;

enum Moving
{
    Up,
    Down,
    Right,
    Left,
    Idle
}
class Grid
{
    public int gridColumns {get; private set;}= 15;
    public int gridRows {get; private set;} = 15;
    public int cellSize {get; private set;}= 40;
    public int offsetx {get; private set;}= 100;
    public int offsety {get; private set;} = 0;
    public Grid()
    {
        
    }

    public void _drawCellBorders()
    {
        

        for(int y = 0;y < gridRows; y++)
        {
            for(int x = 0; x < gridColumns; x++)
            {
                int px = offsetx + (x * cellSize);
                int py = offsety + (y * cellSize);

                Raylib.DrawRectangleLines(px,py,cellSize,cellSize,Color.DarkGray);
                Raylib.DrawText($"({x},{y})",px + 4,py + 4, 10, Color.DarkGray);
            }
        }
    }
}
class GameScene : Scene
{
    Rectangle _boardBorder = new(100,0,600,600);

    static Grid _grid = new();
    static Snake _snake = new();
    static Apple _apple = new(_grid,_snake);
    
    public override void Draw()
    {
        Raylib.DrawRectangleLinesEx(_boardBorder,2.0f, Color.White);
        _snake.Draw(_grid);
        _apple.Draw(_grid);
    }

    public override void Update()
    {
        _snake.Update();

        if (Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            _apple.Respawn(_grid,_snake);
        }
    }

    public override void DrawDebug()
    {
        _grid._drawCellBorders();
        Raylib.DrawText($"Move Timer: {_snake._moveTimer}",15,30, 15,Color.White);
        Raylib.DrawText($"Actual Moving: {_snake.actualMoving}",15,45, 15,Color.White);

    }
}