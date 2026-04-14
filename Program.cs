using System.Numerics;
using Raylib_cs;

namespace HelloWorld;

class Stuff(float x, float y, int theType, float direction = 0f)
{
    public int type = theType; // 0 - ROCK, 1 - PAPER, 2 - SCISSOR
    public int speed = 75;
    public Vector2 pos = new(x, y);
    public Vector2 vel = new((float)Math.Cos(direction*(Math.PI/180)), (float)Math.Sin(direction*(Math.PI/180)));
    public void Update(float delta)
    {
        pos += vel * speed * delta;
    }
    public bool DoesItWin(int otherType)
    {
        return Raymath.Wrap(type - 1, 0, 3) == otherType && type != otherType;
    }
}

internal static class Program
{
    // STAThread is required if you deploy using NativeAOT on Windows - See https://github.com/raylib-cs/raylib-cs/issues/301
    [System.STAThread]
    public static void Main()
    {
        const int gameWidth = 320, gameHeight = 320;
        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow | ConfigFlags.VSyncHint);
        Raylib.InitWindow(gameWidth*3, gameHeight*3, "Rock, Paper & Scissor");
        Raylib.SetWindowMinSize(gameWidth, gameHeight);

        RenderTexture2D target = Raylib.LoadRenderTexture(gameWidth, gameHeight);
        Raylib.SetTextureFilter(target.Texture, TextureFilter.Point);
        Raylib.SetTargetFPS(120);

        Random r = new();
        Texture2D sprites = Raylib.LoadTexture("res/objects.png");
        List<Stuff> objs = [];
        for (int i = 0; i < 10; i++)
        {
            objs.Add(new(i*32, 32, r.Next(0, 3), (float)r.NextDouble()*360));
        }

        while (!Raylib.WindowShouldClose())
        {
            float gameScale = (float)Math.Floor(Math.Min((float)Raylib.GetScreenWidth()/gameWidth, (float)Raylib.GetScreenHeight()/gameHeight));
            
            for (int i = 0; i < objs.Count; i++)
            {
                objs[i].Update(Raylib.GetFrameTime());
            }

            Raylib.BeginTextureMode(target);
                Raylib.ClearBackground(Color.RayWhite);
                Raylib.DrawText("Hello, world!", 12, 12, 20, Color.Black);
                for (int i = 0; i < objs.Count; i++)
                {
                    Raylib.DrawTexturePro(sprites, new Rectangle(objs[i].type*32, 0, 32, 32), new Rectangle(objs[i].pos.X, objs[i].pos.Y, 32, 32), new Vector2(0, 0), 0, Color.White);
                }
            Raylib.EndTextureMode();
            Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.Black);
                Raylib.DrawTexturePro(
                    target.Texture,
                    new Rectangle(0, 0, (float)target.Texture.Width, (float)-target.Texture.Height),
                    new Rectangle( (Raylib.GetScreenWidth()-((float)gameWidth*gameScale) )*0.5f, (Raylib.GetScreenHeight()-((float)gameHeight*gameScale))*0.5f, (float)gameWidth*gameScale, (float)gameHeight*gameScale),
                    new Vector2(0, 0),
                    0f,
                    Color.White);
            Raylib.EndDrawing();
        }
        Raylib.UnloadTexture(sprites);
        Raylib.UnloadRenderTexture(target);
        
        Raylib.CloseWindow();
    }
}