using System.Numerics;
using SnakeGame.Scenes;
using Raylib_cs;
using System.Security;
using SnakeGame.SoundEngine;
namespace SnakeGame.Entitys;

class Snake
{
    public List<Vector2> SnakeBody {get; private set;}
    public Vector2 _direction;

    public float _moveTimer {get; set;}
    public const float _moveTime = 0.25f;
    public bool isDeath {set; get;}= false;
    public Moving actualMoving {get; private set;} = Moving.Idle;
    public Rectangle headHitBox {get; private set;}

    public List<Rectangle> bodyHitbox {get; private set;} = new();

    private bool _eated = false;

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
    
    public void Move(Vector2 newCell, Grid grid)
    {
        bool outOfBounds =
            newCell.X < 0 || newCell.X >= grid.gridColumns ||
            newCell.Y < 0 || newCell.Y >= grid.gridRows;

        if (outOfBounds)
        {
            isDeath = true;
            return;
        }

        SnakeBody.Add(newCell);
        SnakeBody.RemoveAt(0);
        SoundManager.PlaySound("move",0.1f);
    }

    public void Grew(Vector2 newCell,Grid grid)
    {
        bool outOfBounds =
            newCell.X < 0 || newCell.X >= grid.gridColumns ||
            newCell.Y < 0 || newCell.Y >= grid.gridRows;

        if (outOfBounds)
        {
            isDeath = true;
            return;
        }

        SnakeBody.Add(newCell);
        SoundManager.PlaySound("move",0.1f);
    }

    private void refreshHitboxes(Grid grid)
    {
        //Head
        Vector2 head = SnakeBody.Last();
        float px = grid.offsetx + (head.X * grid.cellSize);
        float py = grid.offsety + (head.Y * grid.cellSize);
        headHitBox = new Rectangle(px, py, grid.cellSize, grid.cellSize);

        bodyHitbox.Clear();
        for(int i = 0; i < SnakeBody.Count - 1; i++)
        {
            Vector2 cell = SnakeBody[i];
            bodyHitbox.Add(new Rectangle(
                grid.offsetx + (cell.X * grid.cellSize),
                grid.offsety + (cell.Y * grid.cellSize),
                grid.cellSize,
                grid.cellSize
            ));
        }
    }
    public void Update(Grid grid, Apple apple)
    {
        float delta = Raylib.GetFrameTime();
        if(!GameScene._paused && !GameScene._winner)_moveTimer += delta;

        if (_moveTimer >= _moveTime)
        {
            Vector2 last = SnakeBody.Last();
            Vector2 newCell = last + _direction;

            if (!_eated)
            {
                Move(newCell, grid);
            }
            else
            {
                Grew(newCell, grid);
                _eated = false;
            }

            _moveTimer = 0;

            if (isDeath)
            {
                refreshHitboxes(grid);
                return;
            }

            Vector2 currentHead = SnakeBody.Last();
            for (int i = 0; i < SnakeBody.Count - 1; i++)
            {
                if (SnakeBody[i] == currentHead)
                {
                    isDeath = true;
                    refreshHitboxes(grid);
                    return;
                }
            }

            if (currentHead == apple.Position)
            {
                apple._spawn(grid, this);
                _eated = true;
                SoundManager.PlaySound("eat");

            }
        }

        refreshHitboxes(grid);

        // Arriba: (0,-1) Abajo (0,1) Derecha (1,0) Izquierda (-1,0)
        if (Raylib.IsKeyDown(KeyboardKey.W) && _direction != new Vector2(0, 1) && actualMoving == Moving.Idle)
        {
            _direction = new Vector2(0, -1);
            actualMoving = Moving.Up;
        }
        if (Raylib.IsKeyDown(KeyboardKey.S) && _direction != new Vector2(0, -1) && actualMoving == Moving.Idle)
        {
            _direction = new Vector2(0, 1);
            actualMoving = Moving.Down;
        }
        if (Raylib.IsKeyDown(KeyboardKey.A) && _direction != new Vector2(1, 0) && actualMoving == Moving.Idle)
        {
            _direction = new Vector2(-1, 0);
            actualMoving = Moving.Left;
        }
        if (Raylib.IsKeyDown(KeyboardKey.D) && _direction != new Vector2(-1, 0) && actualMoving == Moving.Idle)
        {
            _direction = new Vector2(1, 0);
            actualMoving = Moving.Right;
        }

        if (Raylib.IsKeyUp(KeyboardKey.W) && Raylib.IsKeyUp(KeyboardKey.A) && Raylib.IsKeyUp(KeyboardKey.S) && Raylib.IsKeyUp(KeyboardKey.D))
        {
            actualMoving = Moving.Idle;
        }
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