using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Asteroids.Core.Graphics.Particles;

public struct Particle
{
    public Vector2 Position;
    public Vector2 Velocity;
    public float Life;
    public float MaxLife;
    public int Size;
    public Color Color;
}

public class ParticleSystem
{
    private readonly Particle[] _particles;
    private readonly Texture2D _pixel;
    private int _count;

    public ParticleSystem(GraphicsDevice device, int capacity = 32)
    {
        _particles = new Particle[capacity];
        _pixel = new Texture2D(device, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    public void Explode(Vector2 position, int amount, Color color)
    {
        for (var i = 0; i < amount && _count < _particles.Length; i++) {
            float angle = Random.Shared.NextSingle() * MathHelper.TwoPi;
            float speed = MathHelper.Lerp(40f, 180f, Random.Shared.NextSingle());
            float life = MathHelper.Lerp(0.3f, 0.9f, Random.Shared.NextSingle());

            _particles[_count++] = new Particle {
                Position = position,
                Velocity = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * speed,
                Life = life,
                MaxLife = life,
                Size = Random.Shared.Next(4, 8),
                Color = color
            };
        }
    }

    public void Update(float dt)
    {
        for (int i = _count -1; i >= 0; i--)
        {
            ref Particle p = ref _particles[i];
            p.Life -= dt;

            if (p.Life <= 0) {
                _particles[i] = _particles[--_count];
            }

            p.Position += p.Velocity * dt;
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        for (int i = 0; i < _count; i++)
        {
            ref Particle p = ref _particles[i];
            float alpha = p.Life / p.MaxLife;

            spriteBatch.Draw(_pixel, p.Position, null, p.Color * alpha, 0f, new Vector2(0.5f), p.Size, SpriteEffects.None, 0f);
        }
    }
}
