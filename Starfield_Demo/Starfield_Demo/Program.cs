using System;
using System.Numerics;
using Raylib_cs;
namespace Starfield_Demo
{
    class Program
    {
        public static void Main()
        {
            Raylib.InitWindow(800, 600, "Starfield Demo");
            Raylib.SetTargetFPS(60); // 60 FPS
            Random generator = new Random(); // rng
            float[] posX = new float[1000];
            Color[] colors = new Color[posX.Length];


            for (int i = 0; i < posX.Length; i++)
            {
                posX[i] = generator.Next(-5, Raylib.GetScreenWidth());
                // posx[0]
                // posx[1] 
                // posx[2]
                // posx[3]
                colors[i] = new Color((byte)generator.Next(256), (byte)generator.Next(256), (byte)generator.Next(256), (byte)255); // rng värit
            }

            while (!Raylib.WindowShouldClose())
            {
                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.Black);


                for (int i = 0; i < posX.Length; i++)
                {
                    posX[i] += 200 * Raylib.GetFrameTime();
                    if (posX[i] > Raylib.GetScreenWidth())
                    {
                        posX[i] = -5;
                        colors[i] = new Color((byte)generator.Next(256), (byte)generator.Next(256), (byte)generator.Next(256), (byte)255);
                    }
                    Raylib.DrawRectangle((int)posX[i], i * 10, 10, 10, colors[i]);
                }
                Raylib.EndDrawing();
            }
        }
    }
}