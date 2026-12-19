namespace SnakeGame;

using Raylib_cs;
using SnakeGame.Scenes;
using SnakeGame.SoundEngine;

class Game
{

    static bool debugMode = false;
    public static int gameFPS {get; private set;}= 75;
    public static int screenHeigth {get; private set;} = 600;
    public static int screenWidth {get; private set;} = 800;
    public static Scene? actualScene;
    private static void _init()
    {
        Raylib.InitWindow(screenWidth,screenHeigth,"Snake Game");
        Raylib.SetTargetFPS(gameFPS);
        SoundManager._init();
        actualScene = new Menu();
    }

    public static void Main()
    {
        _init();

        while (!Raylib.WindowShouldClose())
        {
            _update();

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);
            _draw();
            Raylib.EndDrawing();
        }
        // Deinit
        SoundManager._deInit();
        Raylib.CloseWindow();
    }

    private static void _update()
    {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
        actualScene.Update();
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        SoundManager.Update();
        if (Raylib.IsKeyPressed(KeyboardKey.F3))
        {
            debugMode = !debugMode;
        }
    }

    private static void _draw()
    {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
        actualScene.Draw();
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        if (debugMode)
        {
            actualScene.DrawDebug();
            Raylib.DrawFPS(0,0);
        }
    }

    public static void _changeScene(Scene newScene)
    {
        actualScene = newScene;
    }
    
}
