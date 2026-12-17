namespace SnakeGame;

using Raylib_cs;
using SnakeGame.Scenes;

class Game
{

    static bool debugMode = false;
    public static int gameFPS {get; private set;}= 75;
    public static int screenHeigth {get; private set;} = 600;
    public static int screenWidth {get; private set;} = 800;
    public static Scene actualScene;
    private static void _init()
    {
        Raylib.InitWindow(screenWidth,screenHeigth,"Snake Game");
        Raylib.SetTargetFPS(gameFPS);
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
        Raylib.CloseWindow();
    }

    private static void _update()
    {
        actualScene.Update();
        if (Raylib.IsKeyPressed(KeyboardKey.F3))
        {
            debugMode = !debugMode;
        }
    }

    private static void _draw()
    {
        actualScene.Draw();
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
