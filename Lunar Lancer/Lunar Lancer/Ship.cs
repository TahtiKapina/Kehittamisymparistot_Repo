using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;

namespace Lunar_Lander
{
    internal class Ship
    {
        public Vector2 position;
        public float rotation;
        public float fuel = 100;
        public bool isLanded = false;
        public bool isCrashed = false;

        private Texture2D flameTexture;
        private Sound thrusterSound;

        public Vector2 velocity;
        Vector2 enginepower;

        public void init(Texture2D flameTex, Sound thrustSound)
        {
            position = Raylib.GetScreenCenter();
            rotation = 0f;
            velocity = Vector2.Zero;
            enginepower = new Vector2(0, -400);
            isLanded = false;

            flameTexture = flameTex;
            thrusterSound = thrustSound;
        }
        public Rectangle GetBounds(float width, float height)
        {
            return new Rectangle(
                position.X - (width / 2),
                position.Y - (height / 2),
                width,
                height
            );
        }

        public void Reset()
        {
            position = Raylib.GetScreenCenter();
            rotation = 0f;
            velocity = Vector2.Zero;
            fuel = 100f;
            isLanded = false;
            isCrashed = false;
        }


        public void Move(float delta, Vector2 gravity)
        {
            if (isLanded) return;
            if (isCrashed) return;
            Vector2 acceleration = gravity;

            float rotationSpeed = 120f;
            if (Raylib.IsKeyDown(KeyboardKey.A))
            {
                rotation -= rotationSpeed * delta;
            }
            if (Raylib.IsKeyDown(KeyboardKey.D))
            {
                rotation += rotationSpeed * delta;
            }

            float rad = rotation * (MathF.PI / 180f);
            Vector2 engineDir = new Vector2(MathF.Sin(rad), -MathF.Cos(rad));
            float thrust = 400f;

            if (Raylib.IsKeyDown(KeyboardKey.Space) && fuel > 0)
            {
                enginepower = engineDir * thrust;
                acceleration += enginepower;
                fuel -= delta * 10;

                if (!Raylib.IsSoundPlaying(thrusterSound))
                {
                    Raylib.PlaySound(thrusterSound);
                }
            }
            else
            {
                if (Raylib.IsSoundPlaying(thrusterSound))
                {
                    Raylib.StopSound(thrusterSound);
                }
            }

                velocity += acceleration * delta;
            // Kiihtyvyys cap
            if (velocity.Length() > 300)
            {
                velocity = Vector2.Normalize(velocity) * 300;
            }
            position += velocity * delta;
        }

        public void Draw(Texture2D shipTexture)
        {
            Rectangle shipSource = new Rectangle(0, 0, shipTexture.Width, shipTexture.Height);
            Rectangle shipDest = new Rectangle(position.X, position.Y, shipTexture.Width, shipTexture.Height);
            Vector2 shipOrigin = new Vector2(shipTexture.Width / 2f, shipTexture.Height / 2f);

            Raylib.DrawTexturePro(shipTexture, shipSource, shipDest, shipOrigin, rotation, Color.White);

            if (Raylib.IsKeyDown(KeyboardKey.Space) && fuel > 0 && !isLanded)
            {
                Rectangle flameSource = new Rectangle(0, 0, flameTexture.Width, flameTexture.Height);
                Rectangle flameDest = new Rectangle(position.X, position.Y, flameTexture.Width, flameTexture.Height);

                Vector2 flameOrigin = new Vector2(flameTexture.Width / 2f, -shipTexture.Height / 2f);

                Raylib.DrawTexturePro(flameTexture, flameSource, flameDest, flameOrigin, rotation, Color.White);
            }
        }

    }
}
