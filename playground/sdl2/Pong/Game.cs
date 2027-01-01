using Janset.SDL2;

// The rules of Pong. Nothing here draws or reads a key.
internal sealed class Game(Sounds sounds)
{
    public const int Width = 800;
    public const int Height = 600;
    public const int BallRadius = 9;
    public const int WinningScore = 11;

    private const int PaddleWidth = 14;
    private const int PaddleHeight = 90;
    private const float PaddleSpeed = 480;
    private const float ServeSpeed = 380;

    // A faster ball could jump over a paddle between two pictures.
    private const float MaxBallSpeed = 1000;

    // The computer is slower than a person, or nobody could beat it.
    private const float ComputerSpeed = 0.5f;

    private float _leftY = (Height - PaddleHeight) / 2f;
    private float _rightY = (Height - PaddleHeight) / 2f;
    private float _speedX;
    private float _speedY;
    private int _serveTo = 1;
    private bool _computerPlays = true;

    public float BallX { get; private set; } = Width / 2f;

    public float BallY { get; private set; } = Height / 2f;

    public int LeftScore { get; private set; }

    public int RightScore { get; private set; }

    public bool WaitsForServe => _speedX == 0;

    public SDL_FRect LeftPaddle => new() { x = 30, y = _leftY, w = PaddleWidth, h = PaddleHeight };

    public SDL_FRect RightPaddle => new() { x = Width - 30 - PaddleWidth, y = _rightY, w = PaddleWidth, h = PaddleHeight };

    public void Serve()
    {
        if (!WaitsForServe)
        {
            return;
        }

        if (Math.Max(LeftScore, RightScore) == WinningScore)
        {
            LeftScore = 0;
            RightScore = 0;
        }

        _speedX = _serveTo * ServeSpeed;
        _speedY = Random.Shared.Next(-200, 201);
    }

    public void Update(float seconds, int left, int right)
    {
        // The computer plays the right side until somebody touches its keys.
        if (right != 0)
        {
            _computerPlays = false;
        }

        if (_computerPlays)
        {
            right = FollowBall();
        }

        _leftY = MovePaddle(_leftY, left * seconds);
        _rightY = MovePaddle(_rightY, right * seconds * (_computerPlays ? ComputerSpeed : 1));

        BallX += _speedX * seconds;
        BallY += _speedY * seconds;

        if ((BallY < BallRadius && _speedY < 0) || (BallY > Height - BallRadius && _speedY > 0))
        {
            _speedY = -_speedY;
            sounds.Wall();
        }

        // The ball turns only when it flies towards a paddle. Otherwise it could get stuck inside.
        if (_speedX < 0 && Touches(LeftPaddle))
        {
            Return(_leftY);
        }
        else if (_speedX > 0 && Touches(RightPaddle))
        {
            Return(_rightY);
        }
        else if (BallX < -BallRadius)
        {
            RightScore++;
            EndRally(serveTo: -1);
        }
        else if (BallX > Width + BallRadius)
        {
            LeftScore++;
            EndRally(serveTo: 1);
        }
    }

    private static float MovePaddle(float y, float amount) => Math.Clamp(y + amount * PaddleSpeed, 0, Height - PaddleHeight);

    private int FollowBall()
    {
        var distance = BallY - (_rightY + PaddleHeight / 2f);
        return Math.Abs(distance) < 15 ? 0 : Math.Sign(distance);
    }

    private bool Touches(SDL_FRect paddle)
    {
        var ball = new SDL_FRect { x = BallX - BallRadius, y = BallY - BallRadius, w = 2 * BallRadius, h = 2 * BallRadius };
        return SDL.SDL_HasIntersectionF(ball, paddle);
    }

    private void Return(float paddleY)
    {
        // Each hit makes the ball 5 % faster, up to the limit. The place where it meets the paddle decides the angle.
        _speedX = Math.Clamp(_speedX * -1.05f, -MaxBallSpeed, MaxBallSpeed);
        _speedY = (BallY - (paddleY + PaddleHeight / 2f)) * 7;
        sounds.Paddle();
    }

    private void EndRally(int serveTo)
    {
        BallX = Width / 2f;
        BallY = Height / 2f;
        _speedX = 0;
        _speedY = 0;
        _serveTo = serveTo;
        sounds.Point();
    }
}
