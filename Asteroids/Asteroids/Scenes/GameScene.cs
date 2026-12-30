using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Asteroids.Core;
using Asteroids.Core.Scenes;
using Asteroids.GameObjects;
using System.Collections.Generic;
using Asteroids.Core.UI;
using Asteroids.Graphics.Core;
using Asteroids.Core.Graphics.Particles;

namespace Asteroids.Scenes;

public class GameScene : Scene
{
    private static readonly Random _random = new();
    private float _usableScreenWidth;
    private const int TOTAL_ASTEROIDS = 4;
    private const float MIN_ASTEROID_SIZE = 32f;
    private const int MAX_BULLETS = 4;

    private static int ScoreForSize(float size) => size switch {
        >= 128 => 20,
        >= 64 => 50,
        _ => 100,
    };

    private Texture2D _texture;
    private SpriteFont _smallFont;

    private bool _isPause;
    private bool _isGameOver;
    private bool _youWon;

    private Panel _panel;
    private Text _gameOverText;
    private Text _pauseText;
    private Button _restartButton;
    private Text _youWonText;

    private SpriteFont _mediumFont;

    private Spaceship _spaceship;

    private KeyboardState _previousKeyboardState;
    private int _score = 0;
    private Text _scoreText;

    private float _accelerationForce = 300f;
    private static readonly float _maxVelocity = 150f;

    private List<Bullet> _bulletlist;
    private int _bulletSize = 8;
    private Vector2 _bulletSpawnPos;
    private int _bulletsFired = 0;
    private List<Asteroid> _asteroidList;
    private List<Asteroid> _asteroidsToAdd;

    private int lives = 3;

    private Texture2D _spaceshipTexture;
    private Texture2D _bulletTexture;

    private ParticleSystem _particles;

    public GameScene(
        ContentManager contentManager,
        GraphicsDevice graphicsDevice,
        SpriteBatch spriteBatch,
        SceneManager sceneManager
    ) : base(contentManager, graphicsDevice, spriteBatch, sceneManager)
    {
    }

    public override void Initialize()
    {
        _usableScreenWidth = Globals.ScreenWidth / 6f;

        _isPause = false;
        _isGameOver = false;
        _youWon = false;

        _bulletlist = new List<Bullet>();
        _asteroidList = new List<Asteroid>();
        _asteroidsToAdd = new List<Asteroid>();

        _particles = new ParticleSystem(GraphicsDevice);
    }

    public override void LoadContent()
    {
        _texture = new Texture2D(GraphicsDevice, 1, 1);
        _texture.SetData(new[] { Color.White });

        Sprite.DebugPixel = _texture;

        _smallFont = ContentManager.Load<SpriteFont>("fonts/small");
        _mediumFont = ContentManager.Load<SpriteFont>("fonts/medium");
        _spaceshipTexture = ContentManager.Load<Texture2D>("images/Spaceship");
        _bulletTexture = ContentManager.Load<Texture2D>("images/Bullet");

        _panel = new Panel(_texture, new Rectangle((int)_usableScreenWidth, 32, (int)_usableScreenWidth * 4, (int)_usableScreenWidth * 2));
        _restartButton = new Button(_texture, _mediumFont, new Rectangle(Globals.ScreenWidth / 2 - 140 / 2, 240, 140, 60), "Restart");

        var scale = 2;
        var text = "GAME OVER";
        var stringSize = _mediumFont.MeasureString(text) * scale;
        _gameOverText = new Text(_mediumFont, new Vector2(Globals.ScreenWidth / 2 - stringSize.X / 2, 100));
        _gameOverText.Scale = Vector2.One * scale;
        _gameOverText.Value = text;

        text = "PAUSE";
        stringSize = _mediumFont.MeasureString(text) * scale;
        _pauseText = new Text(_mediumFont, new Vector2(Globals.ScreenWidth / 2 - stringSize.X / 2, 100));
        _pauseText.Scale = Vector2.One * scale;
        _pauseText.Value = text;

        text = "YOU WON";
        stringSize = _mediumFont.MeasureString(text) * scale;
        _youWonText = new Text(_mediumFont, new Vector2(Globals.ScreenWidth / 2 - stringSize.X / 2, 100));
        _youWonText.Scale = Vector2.One * scale;
        _youWonText.Value = text;

        _restartButton.OnClick = () => {
            SceneManager.ChangeScene(new GameScene(ContentManager, GraphicsDevice, SpriteBatch, SceneManager));
        };

        var size = _spaceshipTexture.Bounds.Size.ToVector2() / 2;
        var center = new Vector2(Globals.ScreenWidth / 2 - size.X / 2, Globals.ScreenHeight / 2 - size.Y / 2);
        _spaceship = new Spaceship(_spaceshipTexture, center, size);
        _spaceship.SpriteColor = Color.White;

        _scoreText = new Text(_smallFont, new Vector2(32, 32));
        _scoreText.Scale = Vector2.One * scale;
        _scoreText.Value = _score.ToString();

        for (int i = 0; i < TOTAL_ASTEROIDS; i++) {
            var rect = new Rectangle(
                _random.Next(0, Globals.ScreenWidth), 
                _random.Next(0, Globals.ScreenHeight),
                128,
                128
            );
            while (rect.Intersects(_spaceship.Bounds)) {
                rect.X = _random.Next(0, Globals.ScreenWidth);
                rect.Y = _random.Next(0, Globals.ScreenHeight);
            }

            var asteroidRot = _random.Next(0, 40);
            var obj = new Asteroid(_texture, rect, asteroidRot);
            obj.Speed = 30f;
            _asteroidList.Add(obj);
        }
    }

    public override void Update(GameTime gameTime)
    {
        KeyboardState ks = Keyboard.GetState();
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (_isGameOver || _youWon) {
            _restartButton.Update();
            return;
        }

        if (ks.IsKeyDown(Keys.P) && !_previousKeyboardState.IsKeyDown(Keys.P)) {
            _isPause = !_isPause;
        }

        if (_isPause) {
            _restartButton.Update();
            _previousKeyboardState = ks;
            return;
        }

        if (ks.IsKeyDown(Keys.A)) {
            _spaceship.Rotation -= 10 * dt;
        }

        if (ks.IsKeyDown(Keys.D)) {
            _spaceship.Rotation += 10 * dt;
        }

        var forwardDirection = Vector2.Transform(Direction.Up, Matrix.CreateRotationZ(_spaceship.Rotation));

        var centerPos = _spaceship.Bounds.Center.ToVector2() - new Vector2(_bulletSize / 2, _bulletSize / 2);
        _bulletSpawnPos = centerPos + forwardDirection * (_spaceship.Size.Y * 0.5f);

        if (ks.IsKeyDown(Keys.W)) {
            _spaceship.Acceleration = forwardDirection * _accelerationForce;
            _spaceship.Velocity += _spaceship.Acceleration * dt;
        } else {
            _spaceship.Velocity *= MathF.Pow(0.01f, dt);
        }

        if (_bulletsFired < MAX_BULLETS) { 
            if (ks.IsKeyDown(Keys.Space) && !_previousKeyboardState.IsKeyDown(Keys.Space)) {
                var bullet = new Bullet(_bulletTexture, _bulletSpawnPos, new Vector2(_bulletSize, _bulletSize), _spaceship.Rotation);
                bullet.Speed = 544f;
                _bulletlist.Add(bullet);
                _bulletsFired += 1;
            }
        }

        float speed = _spaceship.Velocity.Length();
        if (speed > _maxVelocity) {
            _spaceship.Velocity = _spaceship.Velocity / speed * _maxVelocity;
        }

        _spaceship.Position += _spaceship.Velocity * dt;
        _spaceship.Update(gameTime);

        foreach (var bl in _bulletlist) {
            bl.Update(gameTime);
        }

        foreach (var asteroid in _asteroidList) {
            asteroid.Update(gameTime);

            if (!_spaceship.IsInvulnerable && asteroid.Bounds.Intersects(_spaceship.Bounds)) {
                _spaceship.IsInvulnerable = true;

                asteroid.ShouldBeDeleted = true;
                _score += ScoreForSize(asteroid.Size.X);
                _scoreText.Value = _score.ToString();
                CreateChildAsteroids(asteroid);

                lives -= 1;
                continue;
            }

            foreach (var bullet in _bulletlist) {
                if (asteroid.ShouldBeDeleted || bullet.ShouldBeDeleted)
                    continue;

                if (asteroid.Bounds.Intersects(bullet.Bounds)) {
                    bullet.ShouldBeDeleted = true;

                    asteroid.ShouldBeDeleted = true;
                    _score += ScoreForSize(asteroid.Size.X);
                    _scoreText.Value = _score.ToString();
                    CreateChildAsteroids(asteroid);
                    _particles.Explode(asteroid.Position, (int)asteroid.Size.X, Color.White);
                }
            }
        }

        _particles.Update(dt);

        if (_asteroidsToAdd.Count > 0) {
            _asteroidList.AddRange(_asteroidsToAdd);
            _asteroidsToAdd.Clear();
        }

        _bulletlist.RemoveAll(bl => {
            if (bl.ShouldBeDeleted) {
                _bulletsFired -= 1;
            }
            return bl.ShouldBeDeleted;
        });
        _asteroidList.RemoveAll(bl => bl.ShouldBeDeleted);

        if (lives == 0) {
            _isGameOver = true;
        }

        if (_asteroidList.Count == 0 && !_isGameOver) {
            _youWon = true;
        }

        _previousKeyboardState = ks;
    }

    private void CreateChildAsteroids(Asteroid asteroid)
    {
        var childSize = asteroid.Size * 0.5f;
        if (childSize.X >= MIN_ASTEROID_SIZE) {
            var rotationPlus = asteroid.Rotation + 10;
            var rotationMinus = asteroid.Rotation - 10;

            var obj = new Asteroid(_texture, asteroid.Position, childSize, rotationPlus);
            obj.Speed = asteroid.Speed * 1.5f;
            _asteroidsToAdd.Add(obj);

            var obj2 = new Asteroid(_texture, asteroid.Position, childSize, rotationMinus);
            obj2.Speed = asteroid.Speed * 1.5f;
            _asteroidsToAdd.Add(obj2);
        }
    }

    public override void Draw(GameTime gameTime)
    {
        SpriteBatch.Begin();

        _spaceship.Draw(SpriteBatch);

        foreach (var bl in _bulletlist) {
            bl.Draw(SpriteBatch);
        }

        foreach (var al in _asteroidList) {
            al.Draw(SpriteBatch);
        }

        _particles.Draw(SpriteBatch);

        if (_isGameOver) {
            _panel.Draw(SpriteBatch);
            _gameOverText.Draw(SpriteBatch);
            _restartButton.Draw(SpriteBatch);
        }

        if (_isPause && !_isGameOver && !_youWon) {
            _panel.Draw(SpriteBatch);
            _pauseText.Draw(SpriteBatch);
            _restartButton.Draw(SpriteBatch);
        }

        if (_youWon) {
            _panel.Draw(SpriteBatch);
            _youWonText.Draw(SpriteBatch);
            _restartButton.Draw(SpriteBatch);
        }

        _scoreText.Draw(SpriteBatch);

        for (int i = 0; i < lives; i++) {
            var bounds = new Rectangle(32 + 40 * i, 72, _spaceship.Bounds.Width, _spaceship.Bounds.Height);
            SpriteBatch.Draw(_texture, bounds, Color.White);
        }

        SpriteBatch.End();
    }
}
