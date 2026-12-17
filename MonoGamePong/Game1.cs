using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;

namespace MonoGamePong;

public class Game1 : Game
{
    
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

  
    private const int ScreenWidth = 1280;
    private const int ScreenHeight = 720;

    
    private Rectangle player1;
    private Rectangle player2;

    private const int PaddleWidth = 20;
    private const int PaddleHeight = 120;
    private const int PaddleSpeed = 7;

    private Color player1Color = new Color(0, 220, 255);
    private Color player2Color = new Color(255, 80, 90);

   
    private Rectangle ball;

    private const int BallSize = 20;
    private const int StartingBallSpeed = 5;
    private const int MaxBallSpeed = 13;

    private int ballSpeedX = StartingBallSpeed;
    private int ballSpeedY = 4;

  
    private int player1Score = 0;
    private int player2Score = 0;
    private const int WinningScore = 10;

    
    private bool gameOver = false;
    private bool mainMenu = true;

   
    private Texture2D pixel;
    private Texture2D background;
    private SpriteFont scoreFont;

   
    private SoundEffect paddleHit;
    private SoundEffect wallBounce;
    private SoundEffect scorePoint;
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);

        _graphics.PreferredBackBufferWidth = ScreenWidth;
        _graphics.PreferredBackBufferHeight = ScreenHeight;

        Window.Title = "Pong";

        Content.RootDirectory = "Content";
        IsMouseVisible = false;
    }

    protected override void Initialize()
    {
        player1 = new Rectangle(50, ScreenHeight / 2 - PaddleHeight / 2, PaddleWidth, PaddleHeight);

        player2 = new Rectangle(ScreenWidth - 50 - PaddleWidth, ScreenHeight / 2 - PaddleHeight / 2, PaddleWidth, PaddleHeight);

        ball = new Rectangle(ScreenWidth / 2 - BallSize / 2,
                     ScreenHeight / 2 - BallSize / 2,
                     BallSize, BallSize);
        base.Initialize();
    }

    private void ResetBall()
    {
        ball.X = ScreenWidth / 2 - BallSize / 2;
        ball.Y = ScreenHeight / 2 - BallSize / 2;

        if (ballSpeedX > 0)
            ballSpeedX = -StartingBallSpeed;
        else
            ballSpeedX = StartingBallSpeed;
        ballSpeedY = 4;
    }
    private void RestartGame()
    {
        player1Score = 0;
        player2Score = 0;

        player1.Y = ScreenHeight / 2 - PaddleHeight / 2;
        player2.Y = ScreenHeight / 2 - PaddleHeight / 2;

        ResetBall();

        ballSpeedX = StartingBallSpeed;
        ballSpeedY = 4;

        gameOver = false;
    }
    private void DrawCenteredText(string text, int y, Color color)
    {
        Vector2 textSize = scoreFont.MeasureString(text);

        _spriteBatch.DrawString(scoreFont, text,
            new Vector2(ScreenWidth / 2 - textSize.X / 2, y),
            color);
    }
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        pixel = new Texture2D(GraphicsDevice, 1, 1);
        pixel.SetData(new[] { Color.White });
        scoreFont = Content.Load<SpriteFont>("ScoreFont");
        paddleHit = Content.Load<SoundEffect>("PaddleHit");
        wallBounce = Content.Load<SoundEffect>("WallBounce");
        scorePoint = Content.Load<SoundEffect>("ScorePoint");
        background = Content.Load<Texture2D>("Background");

    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        KeyboardState keyboard = Keyboard.GetState();
        
        if (mainMenu)
        {
            if (keyboard.IsKeyDown(Keys.Enter))
            {
                mainMenu = false;
                RestartGame();
            }

            return;
        }
        if (gameOver)
        {
            if (keyboard.IsKeyDown(Keys.R))
            {
                RestartGame();
            }

            else if (keyboard.IsKeyDown(Keys.M))
            {
                gameOver = false;
                mainMenu = true;
            }

            return;
        }
        if (keyboard.IsKeyDown(Keys.W))
            player1.Y -= PaddleSpeed;
        if (keyboard.IsKeyDown(Keys.S))
            player1.Y += PaddleSpeed;

        if (keyboard.IsKeyDown(Keys.Up))
            player2.Y -= PaddleSpeed;
        if (keyboard.IsKeyDown(Keys.Down))
            player2.Y += PaddleSpeed;
        player1.Y = MathHelper.Clamp(player1.Y, 0, ScreenHeight - PaddleHeight);
        player2.Y = MathHelper.Clamp(player2.Y, 0, ScreenHeight - PaddleHeight);
        
        ball.X += ballSpeedX;
        ball.Y += ballSpeedY;
        // Top wall collision
        if (ball.Top <= 0)
        {
            ball.Y = 0;
            ballSpeedY = -ballSpeedY;

            wallBounce.Play();
        }

        // Bottom wall collision
        if (ball.Bottom >= ScreenHeight)
        {
            ball.Y = ScreenHeight - BallSize;
            ballSpeedY = -ballSpeedY;

            wallBounce.Play();
        }

        if (ball.Intersects(player1) && ballSpeedX < 0)
        {
            ball.X = player1.Right;
            ballSpeedX = -ballSpeedX;

            if (ballSpeedX < MaxBallSpeed)
                ballSpeedX++;

            paddleHit.Play();
        }

        if (ball.Intersects(player2) && ballSpeedX > 0)
        {
            ball.X = player2.Left - BallSize;
            ballSpeedX = -ballSpeedX;

            if (ballSpeedX > -MaxBallSpeed)
                ballSpeedX--;

            paddleHit.Play();
        }

        if (ball.Right <= 0)
        {
            player2Score++;
            scorePoint.Play();
            ResetBall();
        }


        if (ball.Left >= ScreenWidth)
        {
            player1Score++;
            scorePoint.Play();
            ResetBall();
        }
        
        if (player1Score >= WinningScore || player2Score >= WinningScore)
        {
            gameOver = true;
        }
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(15, 15, 25));
        _spriteBatch.Begin();
        _spriteBatch.Draw(background,
            new Rectangle(0, 0, ScreenWidth, ScreenHeight),
            Color.White);

        if (mainMenu)
        {
            DrawCenteredText("PONG", 100, Color.Yellow);

            DrawCenteredText("Player 1: W / S", 250, player1Color);
            DrawCenteredText("Player 2: Up / Down", 310, player2Color);

            DrawCenteredText($"First to {WinningScore} points wins", 400, Color.Gray);

            DrawCenteredText("Press ENTER to play", 520, Color.Yellow);
            DrawCenteredText("Press ESC to quit", 590, Color.White);

            _spriteBatch.End();
            base.Draw(gameTime);
            return;
        }
        for (int i = 0; i < ScreenHeight; i += 30)
        {
            _spriteBatch.Draw(pixel,
                new Rectangle(ScreenWidth / 2 - 2, i, 4, 15),
                Color.White * 0.3f);
        }
        _spriteBatch.Draw(pixel, player1, player1Color);
        _spriteBatch.Draw(pixel, player2, player2Color);
        if (!gameOver)
        _spriteBatch.Draw(pixel, ball, Color.White);

        _spriteBatch.DrawString(scoreFont, player1Score.ToString(),
            new Vector2(ScreenWidth / 4, 30), player1Color);

        _spriteBatch.DrawString(scoreFont, player2Score.ToString(),
            new Vector2(ScreenWidth * 3 / 4, 30), player2Color);
        if (gameOver)
        {
            if (player1Score >= WinningScore)
                DrawCenteredText("Player 1 Wins!", 280, Color.Yellow);
            else
                DrawCenteredText("Player 2 Wins!", 280, Color.Yellow);

            DrawCenteredText("Press R to restart", 380, Color.White);
            DrawCenteredText("Press M for menu", 440, Color.White);
        }
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
