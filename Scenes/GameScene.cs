namespace SnakeGame.Scenes;

using Raylib_cs;
using SnakeGame.Entitys;
using SnakeGame.SoundEngine;
using SnakeGame.UIComponents;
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
    Grid _grid = new();
    Snake _snake = new();
    Apple _apple;

    public static bool _paused {get; private set;}= false;

    public static bool _winner {get; private set;} = false;



    TextBox gameOver = new("GameOver",20, new Vector2(Game.screenWidth/2,Game.screenHeigth/2), Color.Black, Color.White);
    TextBox restartText = new("Press 'R' to restart the game.",15,new Vector2(Game.screenWidth/2,Game.screenHeigth/2-250),Color.White,Color.Black);
    TextBox pausedText = new("Paused",20, new Vector2(Game.screenWidth/2,Game.screenHeigth/2), Color.Black, Color.White);
    TextBox unpauseText = new("Press 'P' to continue the game.",15,new Vector2(Game.screenWidth/2,Game.screenHeigth/2-250),Color.White,Color.Black);
    TextBox winnerTitle = new("You Win!",20, new Vector2(Game.screenWidth/2,Game.screenHeigth/2), Color.Black, Color.White);
    TextBox returnMenuText = new("Press 'SPACE' to return to the menu.",15,new Vector2(Game.screenWidth/2,Game.screenHeigth/2-275),Color.White,Color.Black);

    public GameScene()
    {
        _apple = new(_grid,_snake);
        SoundManager.PlayMusic("gameplay");
    }


    public override void Draw()
    {
        if(!_snake.isDeath) _apple.Draw(_grid);

        if(!_snake.isDeath) _snake.Draw(_grid);
        
        Raylib.DrawRectangleLinesEx(_boardBorder,2.0f, Color.White);

        if (_snake.isDeath)
        {
            Raylib.DrawRectangle(0,0,Game.screenWidth,Game.screenHeigth, Raylib.ColorAlpha(Color.Black, 0.5f));
            gameOver.Draw();
            restartText.Draw();
        }

        if (_paused)
        {
            Raylib.DrawRectangle(0,0,Game.screenWidth,Game.screenHeigth, Raylib.ColorAlpha(Color.Black, 0.5f));
            pausedText.Draw();
            unpauseText.Draw();
            returnMenuText.Draw();

        }

        if (_winner)
        {
            Raylib.DrawRectangle(0,0,Game.screenWidth,Game.screenHeigth, Raylib.ColorAlpha(Color.Black, 0.5f));
            winnerTitle.Draw();
            restartText.Draw();
            returnMenuText.Draw();
        }
    }

    public override void Update()
    {
        if(!_snake.isDeath && !_winner){
            _snake.Update(_grid,_apple);
        }
        else
        {
            if (Raylib.IsKeyPressed(KeyboardKey.R))
            {
                _paused = false;
                _winner = false;
                Game.actualScene = new GameScene();
            }
            
        }

        if(!_snake.isDeath && Raylib.IsKeyPressed(KeyboardKey.P))
        {
            _paused = !_paused;
        }
        if(_paused && Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            _paused = false;
            _winner = false;
            Game.actualScene = new Menu();
        }
        if(_winner && Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            _paused = false;
            _winner = false;
            Game.actualScene = new Menu();
        }
        if(_snake.SnakeBody.Count() >= 225 || Raylib.IsKeyPressed(KeyboardKey.J)) _winner = true;

        if (Raylib.IsKeyPressed(KeyboardKey.K))
        {
            _snake.isDeath = true;
        }
    }

    public override void DrawDebug()
    {
        _grid._drawCellBorders();
        Raylib.DrawText($"Move Timer: {_snake._moveTimer}",15,30, 15,Color.White);
        Raylib.DrawText($"Actual Moving: {_snake.actualMoving}",15,45, 15,Color.White);
        Raylib.DrawRectangleLinesEx(_snake.headHitBox, 5.0f, Color.Blue);
        Raylib.DrawRectangleLinesEx(_apple.appleHeadbox, 5.0f, Color.Blue);
        foreach (Rectangle part in _snake.bodyHitbox)
        {
            Raylib.DrawRectangleLinesEx(part, 5.0f, Color.SkyBlue);
        }
        
    }
}