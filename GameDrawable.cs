using Microsoft.Maui.Graphics;

namespace PingPongGame
{
    public class GameDrawable : IDrawable
    {
        public const int PLAYER_WIDTH = 20;
        public const int PLAYER_HEIGHT = 130;
        private const int BALL_SIZE = 20;
        private const int OPPONENT_WIDTH = 20;
        private const int OPPONENT_HEIGHT = 130;

        private float playerY;
        private float opponentY;
        private float ballX, ballY;
        private float ballSpeedX = 5f;
        private float ballSpeedY = 5f;
        private float opponentSpeed = 4f;

        private bool gameRunning = false;
        private bool gameStarted = false;
        private Random random = new Random();

        private float screenWidth = 800f;
        private float screenHeight = 600f;

        private int playerScore = 0;
        private int opponentScore = 0;
        private const int WINNING_SCORE = 5;

        public GameDrawable()
        {
            ResetPositions();
        }

        public void ResetPositions()
        {
            playerY = screenHeight / 2 - PLAYER_HEIGHT / 2;
            opponentY = screenHeight / 2 - OPPONENT_HEIGHT / 2;
            ballX = screenWidth / 2 - BALL_SIZE / 2;
            ballY = screenHeight / 2 - BALL_SIZE / 2;
        }

        public void StartGame()
        {
            if (!gameStarted)
            {
                gameStarted = true;
                gameRunning = true;

                ballSpeedX = 5f * (random.Next(0, 2) == 0 ? 1 : -1);
                ballSpeedY = 5f * (random.Next(0, 2) == 0 ? 1 : -1);
            }
        }

        public void ResetBall(bool serveToPlayer)
        {
            ballX = screenWidth / 2 - BALL_SIZE / 2;
            ballY = screenHeight / 2 - BALL_SIZE / 2;

            ballSpeedX = 5f * (serveToPlayer ? 1 : -1);
            ballSpeedY = 5f * (random.Next(0, 2) == 0 ? 1 : -1);
        }

        public void Update()
        {
            if (!gameRunning) return;

            ballX += ballSpeedX;
            ballY += ballSpeedY;

            UpdateOpponent();

            // Столкновение с правой границей (противник)
            if (ballX + BALL_SIZE > screenWidth)
            {
                if (IsOpponentCollided())
                {
                    ballSpeedX = -Math.Abs(ballSpeedX);
                    ballX = screenWidth - OPPONENT_WIDTH - BALL_SIZE;
                    ballSpeedX *= 1.05f;
                    ballSpeedY *= 1.05f;
                }
                else
                {
                    playerScore++;
                    if (playerScore >= WINNING_SCORE)
                    {
                        gameRunning = false;
                    }
                    else
                    {
                        ResetBall(false);
                    }
                    return;
                }
            }

            // Столкновение с левой границей (игрок)
            if (ballX < 0)
            {
                if (IsPlayerCollided())
                {
                    ballSpeedX = Math.Abs(ballSpeedX);
                    ballX = PLAYER_WIDTH;
                    ballSpeedX *= 1.05f;
                    ballSpeedY *= 1.05f;
                }
                else
                {
                    opponentScore++;
                    if (opponentScore >= WINNING_SCORE)
                    {
                        gameRunning = false;
                    }
                    else
                    {
                        ResetBall(true);
                    }
                    return;
                }
            }

            // Столкновение с верхней и нижней границами
            if (ballY < 0)
            {
                ballSpeedY = Math.Abs(ballSpeedY);
                ballY = 0;
            }
            else if (ballY + BALL_SIZE > screenHeight)
            {
                ballSpeedY = -Math.Abs(ballSpeedY);
                ballY = screenHeight - BALL_SIZE;
            }
        }

        private void UpdateOpponent()
        {
            float opponentCenter = opponentY + OPPONENT_HEIGHT / 2;
            float ballCenter = ballY + BALL_SIZE / 2;

            if (opponentCenter < ballCenter - 10)
            {
                opponentY += opponentSpeed;
            }
            else if (opponentCenter > ballCenter + 10)
            {
                opponentY -= opponentSpeed;
            }

            if (opponentY < 0)
                opponentY = 0;
            else if (opponentY + OPPONENT_HEIGHT > screenHeight)
                opponentY = screenHeight - OPPONENT_HEIGHT;
        }

        public void UpdatePlayerPosition(float newY)
        {
            if (!gameRunning && gameStarted) return;

            playerY = newY;

            // Ограничиваем движение игрока в пределах экрана
            if (playerY < 0)
                playerY = 0;
            else if (playerY + PLAYER_HEIGHT > screenHeight)
                playerY = screenHeight - PLAYER_HEIGHT;
        }

        private bool IsPlayerCollided()
        {
            return ballX <= PLAYER_WIDTH &&
                   ballY + BALL_SIZE >= playerY &&
                   ballY <= playerY + PLAYER_HEIGHT;
        }

        private bool IsOpponentCollided()
        {
            return ballX + BALL_SIZE >= screenWidth - OPPONENT_WIDTH &&
                   ballY + BALL_SIZE >= opponentY &&
                   ballY <= opponentY + OPPONENT_HEIGHT;
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            screenWidth = dirtyRect.Width;
            screenHeight = dirtyRect.Height;

            canvas.FillColor = Colors.Black;
            canvas.FillRectangle(dirtyRect);

            // Рисуем центральную линию
            canvas.StrokeColor = Colors.White;
            canvas.StrokeSize = 2;
            canvas.StrokeDashPattern = new float[] { 10, 10 };
            canvas.DrawLine(screenWidth / 2, 0, screenWidth / 2, screenHeight);
            canvas.StrokeDashPattern = null;

            // Рисуем игрока (слева)
            canvas.FillColor = Colors.Blue;
            canvas.FillRectangle(0, playerY, PLAYER_WIDTH, PLAYER_HEIGHT);

            // Рисуем противника (справа)
            canvas.FillColor = Colors.Red;
            canvas.FillRectangle(screenWidth - OPPONENT_WIDTH, opponentY, OPPONENT_WIDTH, OPPONENT_HEIGHT);

            // Рисуем мяч
            canvas.FillColor = Colors.White;
            canvas.FillRectangle(ballX, ballY, BALL_SIZE, BALL_SIZE);

            // Рисуем счет
            canvas.FontColor = Colors.White;
            canvas.FontSize = 24;
            canvas.DrawString(playerScore.ToString(), screenWidth / 4, 30, HorizontalAlignment.Center);
            canvas.DrawString(opponentScore.ToString(), 3 * screenWidth / 4, 30, HorizontalAlignment.Center);

            // Подсказки по управлению
            if (!gameStarted)
            {
                canvas.FontColor = Colors.Yellow;
                canvas.FontSize = 16;
                canvas.DrawString("Drag to move paddle", screenWidth / 2, screenHeight / 2 - 20, HorizontalAlignment.Center);
                canvas.DrawString("Tap to start", screenWidth / 2, screenHeight / 2 + 10, HorizontalAlignment.Center);
            }
            else if (!gameRunning && gameStarted)
            {
                string message = playerScore >= WINNING_SCORE ? "You Win!" : "You Lose!";
                Color color = playerScore >= WINNING_SCORE ? Colors.Green : Colors.Red;

                canvas.FontColor = color;
                canvas.FontSize = 32;
                canvas.DrawString(message, screenWidth / 2, screenHeight / 2 - 30, HorizontalAlignment.Center);

                canvas.FontColor = Colors.Yellow;
                canvas.FontSize = 18;
                canvas.DrawString("Tap to play again", screenWidth / 2, screenHeight / 2 + 20, HorizontalAlignment.Center);
            }
        }

        public bool IsGameOver => !gameRunning && gameStarted;
        public bool IsGameStarted => gameStarted;
        public int PlayerScore => playerScore;
        public int OpponentScore => opponentScore;
        public int GetPlayerHeight() => PLAYER_HEIGHT;

        public void RestartGame()
        {
            playerScore = 0;
            opponentScore = 0;
            gameStarted = false;
            gameRunning = false;
            ResetPositions();
        }
    }
}