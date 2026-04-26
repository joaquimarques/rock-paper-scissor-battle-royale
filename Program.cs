using System.Numerics;
using System.Security.AccessControl;
using Raylib_cs;

namespace HelloWorld;

class Stuff(float x, float y, int theType, float direction = 0f)
{
    public int type = theType; // 0 - ROCK, 1 - PAPER, 2 - SCISSOR
    public int speed = 30;
    public Vector2 pos = new(x, y);
    public Vector2 vel = new((float)Math.Cos(direction*(Math.PI/180)), (float)Math.Sin(direction*(Math.PI/180)));
    public Rectangle hitbox = new(3, 3, 26, 26);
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
    public static bool CollisionCheck(Rectangle r1, Rectangle r2)
    {
        return (r1.X+r1.Width>r2.X && r1.Y+r1.Height>r2.Y && r1.X < r2.X+r2.Width && r1.Y < r2.Y+r2.Height);
    }
    public static int CheckIfAnyoneWon(List<Stuff> objs)
    {
        int lastChecked = 0;
        for (int i=0; i<objs.Count; i++)
        {
            if (i == 0)
            {
                lastChecked = objs[i].type;
            } else {
                if (lastChecked != objs[i].type)
                {
                    return -1;
                }
                lastChecked = objs[i].type;
            }
        }
        return lastChecked;
    }
    public static void Main()
    {
        // INIT
        string finalText = "";
        Color textColor = Color.Black;
        int frames = 0;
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
        for (int y = 0; y < 10; y++)
        {
            for (int x = 0; x < 10; x++)
            {
                objs.Add(new(x*32, y*32, r.Next(0, 3), (float)r.NextDouble()*360));
            }
        }

        while (!Raylib.WindowShouldClose())
        {
            // UPDATE
            float gameDelta = Raylib.GetFrameTime();
            if (Raylib.IsKeyDown(KeyboardKey.Space))
            {
                gameDelta *= 4.0f;
            }
            float gameScale = (float)Math.Floor(Math.Min((float)Raylib.GetScreenWidth()/gameWidth, (float)Raylib.GetScreenHeight()/gameHeight));

            for (int i = 0; i < objs.Count; i++)
            {
                for (int j = i+1; j < objs.Count; j++)
                {
                    if (CollisionCheck(new(objs[i].pos+objs[i].hitbox.Position+objs[i].vel, objs[i].hitbox.Width, objs[i].hitbox.Height), new(objs[j].pos+objs[j].hitbox.Position+objs[j].vel, objs[j].hitbox.Width, objs[j].hitbox.Height)))
                    {
                        if (objs[i].DoesItWin(objs[j].type))
                        {
                            objs.RemoveAt(j);
                        } else if (objs[j].DoesItWin(objs[i].type))
                        {
                            objs.RemoveAt(i);
                        }
                    }
                }
                // Screen edge
                if (CollisionCheck(new(objs[i].pos+objs[i].hitbox.Position+objs[i].vel, objs[i].hitbox.Width, objs[i].hitbox.Height), new(0, -1, 320, 1)) || CollisionCheck(new(objs[i].pos+objs[i].hitbox.Position+objs[i].vel, objs[i].hitbox.Width, objs[i].hitbox.Height), new(0, 320, 320, 1)))
                {
                    objs[i].vel.Y *= -1;
                    objs[i].speed += 10;
                }
                if (CollisionCheck(new(objs[i].pos+objs[i].hitbox.Position+objs[i].vel, objs[i].hitbox.Width, objs[i].hitbox.Height), new(-1, 0, 1, 320)) || CollisionCheck(new(objs[i].pos+objs[i].hitbox.Position+objs[i].vel, objs[i].hitbox.Width, objs[i].hitbox.Height), new(320, 0, 1, 320)))
                {
                    objs[i].vel.X *= -1;
                    objs[i].speed += 10;
                }
                objs[i].Update(gameDelta);
            }

            if (frames % 80 == 0)
            {
                int winner = CheckIfAnyoneWon(objs);
                switch (winner)
                {
                    case 0:
                        finalText = "ROCK WINS!";
                        break;
                    case 1:
                        finalText = "PAPER WINS!";
                        break;
                    case 2:
                        finalText = "SCISSOR WINS!";
                        break;
                }
            }
            
            frames += 1;
            textColor = Raylib.ColorAlpha(Color.Black, (float)Math.Cos(Raylib.GetTime()*15.0));

            // DRAW
            Raylib.BeginTextureMode(target);
                Raylib.ClearBackground(Color.FromHSV(212f, 70f, 45f));
                for (int i = 0; i < objs.Count; i++)
                {
                    Raylib.DrawTexturePro(sprites, new Rectangle(objs[i].type*32, 0, 32, 32), new Rectangle(objs[i].pos.X, objs[i].pos.Y, 32, 32), new Vector2(0, 0), 0, Color.White);
                    //Raylib.DrawRectangle((int)(objs[i].pos.X+objs[i].hitbox.X), (int)(objs[i].pos.Y+objs[i].hitbox.Y), 26, 26, Color.Gold);
                }
                Raylib.DrawText(finalText, 12, 12, 20, textColor);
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