using System;
using Asteroids.Core;
using Asteroids.Graphics.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Asteroids.GameObjects;

public class Asteroid : Sprite
{
    public bool ShouldBeDeleted { get; set; }
    public float RotationSpeed { get; set; } = 1f;
    public int Health = 3;

    public Asteroid(Texture2D texture, Vector2 position, Vector2 size, float rotation)
    : base(texture, position, size)
    {
        Rotation = rotation;
        ShouldBeDeleted = false;

        var direction = Vector2.Transform(Direction.Up, Matrix.CreateRotationZ(Rotation));
        Velocity = direction;
    }

    public Asteroid(Texture2D texture, Rectangle posSize, float rotation)
    : base(texture, new Vector2(posSize.X, posSize.Y), new Vector2(posSize.Width, posSize.Height))
    {
        Rotation = rotation;
        ShouldBeDeleted = false;

        var direction = Vector2.Transform(Direction.Up, Matrix.CreateRotationZ(Rotation));
        Velocity = direction;
    }

    public void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (Bounds.Bottom < 0) {
            Position = new Vector2(Position.X, Globals.ScreenHeight);
        }

        if (Bounds.Top > Globals.ScreenHeight) {
            Position = new Vector2(Position.X, 0);
        }

        if (Bounds.Right < 0) {
            Position = new Vector2(Globals.ScreenWidth, Position.Y);
        }

        if (Bounds.Left > Globals.ScreenWidth) {
            Position = new Vector2(0, Position.Y);
        }

        Rotation += RotationSpeed * dt;
        Position += Velocity * Speed * dt;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        DrawRotated(spriteBatch);
        // base.DrawDebug(spriteBatch);
    }
}