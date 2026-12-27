using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using __PROJECT_NAME__.Core;
using __PROJECT_NAME__.Core.Scenes;
using __PROJECT_NAME__.Graphics.Core;

namespace __PROJECT_NAME__.Scenes;

// Escena inicial de __PROJECT_NAME__.
// Este stub compila y corre tal cual: reemplazalo por tu juego.
// (Ojo: las fuentes del template solo tienen ASCII, sin acentos ni "¡".)
public class GameScene : Scene
{
    private Texture2D _pixel;
    private SpriteFont _smallFont;

    public GameScene(
        ContentManager contentManager,
        GraphicsDevice graphicsDevice,
        SpriteBatch spriteBatch,
        SceneManager sceneManager
    ) : base(contentManager, graphicsDevice, spriteBatch, sceneManager)
    {
    }

    public override void LoadContent()
    {
        // Textura blanca de 1x1: la usan Sprite.DrawDebug, Panel y Button.
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        Sprite.DebugPixel = _pixel;

        _smallFont = ContentManager.Load<SpriteFont>("fonts/small");
    }

    public override void Draw(GameTime gameTime)
    {
        SpriteBatch.Begin();

        var text = "Hello from __PROJECT_NAME__!";
        var textSize = _smallFont.MeasureString(text);
        var position = new Vector2(
            Globals.ScreenWidth / 2f - textSize.X / 2,
            Globals.ScreenHeight / 2f - textSize.Y / 2
        );
        SpriteBatch.DrawString(_smallFont, text, position, Color.White);

        SpriteBatch.End();
    }
}
