using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace PingPongGame
{
    public partial class MainPage : ContentPage
    {
        private GameDrawable gameDrawable;
        private bool isDragging = false;

        public MainPage()
        {
            InitializeComponent();
            SetupGame();
        }

        private void SetupGame()
        {
            gameDrawable = new GameDrawable();
            gameView.Drawable = gameDrawable;

            // Запускаем игровой цикл
            StartGameLoop();

            // Обработка касаний для управления ракеткой
            var panGesture = new PanGestureRecognizer();
            panGesture.PanUpdated += OnPanUpdated;
            gameView.GestureRecognizers.Add(panGesture);

            // Обработка тапов для старта/рестарта
            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += OnTapped;
            gameView.GestureRecognizers.Add(tapGesture);
        }

        private async void StartGameLoop()
        {
            while (true)
            {
                UpdateGame();
                await Task.Delay(16); // ~60 FPS
            }
        }

        private void OnPanUpdated(object sender, PanUpdatedEventArgs e)
        {
            switch (e.StatusType)
            {
                case GestureStatus.Started:
                    isDragging = true;
                    break;

                case GestureStatus.Running:
                    if (isDragging)
                    {
                        // Прямое управление ракеткой по Y координате
                        float touchY = (float)e.TotalY;
                        float racketCenterY = touchY - (gameDrawable.GetPlayerHeight() / 2);
                        gameDrawable.UpdatePlayerPosition(racketCenterY);
                    }
                    break;

                case GestureStatus.Completed:
                case GestureStatus.Canceled:
                    isDragging = false;
                    break;
            }
        }

        private void UpdateGame()
        {
            gameDrawable.Update();
            gameView.Invalidate();
        }

        private void OnTapped(object sender, TappedEventArgs e)
        {
            if (!gameDrawable.IsGameStarted)
            {
                gameDrawable.StartGame();
            }
            else if (gameDrawable.IsGameOver)
            {
                gameDrawable.RestartGame();
            }
        }
    }
}