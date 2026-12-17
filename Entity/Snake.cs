using System.Numerics;
using SnakeGame.Scenes;
using Raylib_cs;
namespace SnakeGame.Entitys;

class Snake
{
    public List<Vector2> SnakeBody {get; private set;}
    public Vector2 _direction;

    public float _moveTimer {get; set;}
    public const float _moveTime = 0.3f;

    public Moving actualMoving {get; private set;} = Moving.Idle;
    public Snake()
    {
        SnakeBody = new()
        {
            new Vector2(9,7),
            new Vector2(8,7),
            new Vector2(7,7)
        };

        _direction = new(-1,0);
    }
    
    public void Move()
    {
        Vector2 last = SnakeBody.Last();

        Vector2 newCell = last + _direction;
        SnakeBody.Add(newCell);
        SnakeBody.RemoveAt(0);
    }
    public void Update()
    {
        float delta = Raylib.GetFrameTime();
        _moveTimer += delta;

        if(_moveTimer >= _moveTime)
        {
            Move();
            _moveTimer = 0;
        }

        // Arriba: (0,-1) Abajo (0,1) Derecha (1,0) Izquierda (-1,0)

        if (Raylib.IsKeyDown(KeyboardKey.W) && _direction != new Vector2(0,1) && (actualMoving == Moving.Idle))
        {
            _direction = new Vector2(0,-1);
            actualMoving = Moving.Up;
        }
        if (Raylib.IsKeyDown(KeyboardKey.S) && _direction != new Vector2(0,-1) && (actualMoving == Moving.Idle))
        {
            _direction = new Vector2(0,1);
            actualMoving = Moving.Down;
        }
        if (Raylib.IsKeyDown(KeyboardKey.A) && _direction != new Vector2(1,0) && (actualMoving == Moving.Idle))
        {
            _direction = new Vector2(-1,0);
            actualMoving = Moving.Left;

        }
        if (Raylib.IsKeyDown(KeyboardKey.D) && _direction != new Vector2(-1,0) && (actualMoving == Moving.Idle))
        {
            _direction = new Vector2(1,0);
            actualMoving = Moving.Right;
        }

        if(Raylib.IsKeyUp(KeyboardKey.W) && Raylib.IsKeyUp(KeyboardKey.A) && Raylib.IsKeyUp(KeyboardKey.S) && Raylib.IsKeyUp(KeyboardKey.D))
        {
            actualMoving = Moving.Idle;
        }

        //Debug
        
    }
    public void Draw(Grid grid)
    {

        foreach(Vector2 cell in SnakeBody){
            int px = grid.offsetx + ((int)cell.X * grid.cellSize);
            int py = grid.offsety + ((int)cell.Y * grid.cellSize);

            Raylib.DrawRectangle(px, py, grid.cellSize, grid.cellSize, Color.Green);
        }
    }
}