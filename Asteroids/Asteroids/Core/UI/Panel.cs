using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Asteroids.Core.UI;

public class Panel
{
    private Texture2D _texture;
    private Rectangle _bounds;

    public Panel(Texture2D texture, Rectangle bounds)
    {
        _texture = texture;
        _bounds = bounds;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_texture, new Rectangle(_bounds.X + 2, _bounds.Y + 2, _bounds.Width - 4, _bounds.Height - 4), new Color(10, 10, 10, 100));
        spriteBatch.Draw(_texture, _bounds, new Color(10, 10, 10, 100));
    }
}