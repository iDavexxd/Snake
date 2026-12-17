namespace SnakeGame.Scenes;

abstract class Scene
{
    public abstract void Draw();
    public abstract void Update();

    public virtual void DrawDebug()
    {
        
    }
}