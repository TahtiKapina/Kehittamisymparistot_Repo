using Raylib_cs;
using System.Numerics;

namespace Lunar_Lander
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Program LunarGame = new Program();
            LunarGame.run();
        }

        // ---------------------------------------

        // Pelin muuttujat

        Texture2D shipTexture;
        Texture2D flameTexture;
        Vector2 gravityForce;

        Sound winSound;
        Sound crashSound;
        Sound thrusterSound;

        public void MoveShip(float delta, Vector2 position, Vector2 Rotation, Vector2 velocity, Vector2 gravity, bool engineOn, Vector2 enginepower)
        {

        }
        // Pelin funktiot

        public void run()
        {
            Raylib.InitWindow(1200, 1000, "Lunar Lander");

            Raylib.InitAudioDevice();

            shipTexture = Raylib.LoadTexture("ship.png");
            flameTexture = Raylib.LoadTexture("Engine Fire sprite.png");

            winSound = Raylib.LoadSound("Win Sound.mp3");
            crashSound = Raylib.LoadSound("Lose Sound.mp3");
            thrusterSound = Raylib.LoadSound("Thruster.mp3");

            Raylib.SetSoundVolume(winSound, 0.2f);
            Raylib.SetSoundVolume(crashSound, 0.2f);
            Raylib.SetSoundVolume(thrusterSound, 0.2f);

            Ship ship = new Ship();
            ship.init(flameTexture, thrusterSound);
            gravityForce = new Vector2(0, 160);

            Rectangle landingPad = new Rectangle(710, 950, 80, 50);

            while (Raylib.WindowShouldClose() == false)
            {
                if (Raylib.IsKeyPressed(KeyboardKey.R))
                {
                    ship.Reset();
                }

                ship.Move(Raylib.GetFrameTime(), gravityForce);

                Rectangle shipBounds = ship.GetBounds(shipTexture.Width, shipTexture.Height);


                if (!ship.isLanded && Raylib.CheckCollisionRecs(shipBounds, landingPad))
                {
                    if (ship.velocity.Length() < 200f)
                    {
                        ship.position.Y = landingPad.Y - (shipTexture.Height / 2f);
                        ship.velocity = Vector2.Zero;
                        ship.isLanded = true;

                        Raylib.PlaySound(winSound);
                    }
                    else
                    {
                        ship.position.Y = landingPad.Y - (shipTexture.Height / 2f);
                        ship.velocity = Vector2.Zero;
                        ship.isCrashed = true;

                        Raylib.PlaySound(crashSound);

                    }
                }

                Raylib.BeginDrawing();

                // Kaikki pelin piirtäminen

                Raylib.ClearBackground(Color.Black);

                ship.Draw(shipTexture);

                Raylib.DrawText($"Fuel: {ship.fuel:F2}", 10, 10, 20, Color.Gold);

                Raylib.DrawText($"Velocity: {ship.velocity.Length():F2}", 10, 40, 20, Color.Gold);

                Raylib.DrawRectangle(710, 950, 80, 50, Color.Blue);

                if (ship.isLanded)
                {
                    Raylib.DrawText("You Are Winner", 250, 350, 90, Color.Gold);
                    Raylib.DrawText("Olet Viineri", 350, 550, 90, Color.Gold);
                }

                if (ship.isCrashed)
                { 
                    Raylib.DrawText("You Are Loser", 250, 350, 90, Color.Red);
                    Raylib.DrawText("Olet Luuseri", 300, 550, 90, Color.Red);
                }
                
                Raylib.EndDrawing();
            }
            Raylib.UnloadSound(winSound);
            Raylib.UnloadSound(crashSound);
            Raylib.UnloadSound(thrusterSound);
            Raylib.CloseAudioDevice();

            Raylib.UnloadTexture(shipTexture);
            Raylib.UnloadTexture(flameTexture);
            Raylib.CloseWindow();
        }


    }
}