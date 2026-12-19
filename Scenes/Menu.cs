namespace SnakeGame.Scenes;

using Raylib_cs;
using System.Numerics;
using SnakeGame.UIComponents;
using SnakeGame.SoundEngine;

class Menu : Scene
{
    private Color titleBGColor = Color.White;
    private Color titleTextColor = Color.Black;
    private Color textColor = Color.White;
    private Color textBGColor = Color.Black;
    private Color textHoverColor = Color.Black;
    private Color hoverBgColor = Color.White;

    private TextBox tittle;
    private TextBox jugar;    
    private Vector2 screenCenter = new(Game.screenWidth / 2, Game.screenHeigth / 2);

    Rectangle playButtonHitbox;
    public Menu()
    {
        tittle = new("Snake",50,new(screenCenter.X, screenCenter.Y - 250), titleTextColor, titleBGColor);        
        jugar = new("Jugar!",20,screenCenter,textColor,textBGColor);

        playButtonHitbox = new(jugar._textPosition,jugar.TextSize);

        SoundManager.PlayMusic("title_screen");
    }

    public override void Update()
    {
        // Jugar hover check
        bool _jugarColision = Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(),playButtonHitbox);

        if(_jugarColision) 
        {
            jugar.TextColor = textHoverColor;
            jugar.BackgroundColor = hoverBgColor;
        }
        else
        {
            jugar.TextColor = textColor;
            jugar.BackgroundColor = textBGColor;
        }

        if(_jugarColision && Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            Game._changeScene(new GameScene());
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Enter))
        {
            Game._changeScene(new GameScene());
        }
    }

    public override void Draw()
    {
        tittle.Draw();
        jugar.Draw();
    }
    
}