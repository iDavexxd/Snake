namespace SnakeGame.UIComponents;

using Raylib_cs;
using System.Numerics;

class TextBox
{
    public string Text { get; set; }
    public int FontSize { get; }
    public Color TextColor { get; set; }
    public Color BackgroundColor { get; set; }

    

    public Vector2 _textPosition {get; private set;}
    private Rectangle _background;
    private int textWidth;
    public Vector2 TextSize {get; private set;}
    public TextBox(string text, int fontSize, Vector2 centerPosition, Color textColor, Color backgroundColor, int paddingX = 10, int paddingY = 5)
    {
        Text = text;
        FontSize = fontSize;
        TextColor = textColor;
        BackgroundColor = backgroundColor;
        

        textWidth = Raylib.MeasureText(text, fontSize);
        _textPosition = new Vector2(centerPosition.X - (textWidth / 2f), centerPosition.Y - (fontSize / 2f));
        
        _background = new Rectangle(
            _textPosition.X - paddingX,
            _textPosition.Y - paddingY,
            textWidth + (paddingX * 2),
            fontSize + (paddingY * 2)
        );

        TextSize = new(textWidth,FontSize);
    }

    public void Draw()
    {
        Raylib.DrawRectangleRec(_background, BackgroundColor);
        Raylib.DrawText(Text, (int)_textPosition.X, (int)_textPosition.Y, FontSize, TextColor);
    }
}