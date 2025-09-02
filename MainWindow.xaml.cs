using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Pinball
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer gameTimer;
        private double ballX, ballY, ballVelocityX, ballVelocityY;
        private bool isLeftFlipperUp, isRightFlipperUp; // Tracks the state of the flipper

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(16); // ~60 FPS
            gameTimer.Tick += GameTimer_Tick;

            // CRITICAL FIX: Manually set the initial position to match the XAML.
            // This ensures the logical position is in sync with the visual one from the start.
            ballX = 150;
            ballY = 10;

            // Initial velocity, so the ball starts falling
            ballVelocityX = 0;
            ballVelocityY = 0.01;

            gameTimer.Start();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // 1. Apply gravity (acceleration)
            ballVelocityY += 0.05; // Simple gravity

            // 2. Update ball position
            ballX += ballVelocityX;
            ballY += ballVelocityY;

            // 3. Collision Detection (simplified)
            CheckForCollisions();

            // 4. Update the UI: Set the position of the Pinball element directly.
            //    This is the crucial step that connects your logic to the visuals.
            Canvas.SetLeft(Pinball, ballX);
            Canvas.SetTop(Pinball, ballY);

            // 5. Check game over conditions
            // ...
        }

        private void CheckForCollisions()
        {
            // Get the current boundaries of the ball
            Rect ballBounds = new Rect(ballX, ballY, Pinball.Width, Pinball.Height);

            // Collision with walls
            if (ballY <= 0)
            {
                ballY = 0;
                ballVelocityY *= -0.01;
            }
            if (ballX <= 0)
            {
                ballX = 0;
                ballVelocityX *= -0.01;
            }
            if (ballX >= GameCanvas.ActualWidth - Pinball.Width)
            {
                ballX = GameCanvas.ActualWidth - Pinball.Width;
                ballVelocityX *= -0.01;
            }
            if (ballY >= GameCanvas.ActualHeight - Pinball.Height)
            {
                ballY = GameCanvas.ActualHeight - Pinball.Height;
                ballVelocityY *= -0.01;
            }

            // Collision with bumper
            Rect bumperBounds = new Rect(Canvas.GetLeft(Bumper1), Canvas.GetTop(Bumper1), Bumper1.Width, Bumper1.Height);
            if (bumperBounds.IntersectsWith(ballBounds))
            {
                ballVelocityX *= -0.05;
                ballVelocityY *= -0.05;
            }

            // Collision with flipper
            Rect flipperBounds = LeftFlipper.RenderedGeometry.Bounds;
            Rect flipperBounds1 = RightFlipper.RenderedGeometry.Bounds;
            if (isLeftFlipperUp && flipperBounds.IntersectsWith(ballBounds))
            {
                // Simple physics: Apply an upward and outward force to the ball
                double flipperAngle = ((RotateTransform)LeftFlipper.RenderTransform).Angle;
                double forceMagnitude = 15; // How hard the ball is hit

                // Calculate the new velocity based on the flipper's angle
                ballVelocityX = -Math.Cos(flipperAngle * Math.PI / 180) * forceMagnitude;
                ballVelocityY = -Math.Sin(flipperAngle * Math.PI / 180) * forceMagnitude;
            }

            if (isRightFlipperUp && flipperBounds1.IntersectsWith(ballBounds))
            {
                // Simple physics: Apply an upward and outward force to the ball
                double flipperAngle = ((RotateTransform)RightFlipper.RenderTransform).Angle;
                double forceMagnitude = 15; // How hard the ball is hit

                // Calculate the new velocity based on the flipper's angle
                ballVelocityX = -Math.Cos(flipperAngle * Math.PI / 180) * forceMagnitude;
                ballVelocityY = -Math.Sin(flipperAngle * Math.PI / 180) * forceMagnitude;
            }
        }

        /// <summary>
        /// Helper method to check for a collision between two UI elements.
        /// </summary>
        private bool CheckCollision(Rect rect1, FrameworkElement element2)
        {
            Rect rect2 = new Rect(Canvas.GetLeft(element2), Canvas.GetTop(element2), element2.ActualWidth, element2.ActualHeight);
            return rect1.IntersectsWith(rect2);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Z && !isLeftFlipperUp)
            {
                isLeftFlipperUp = true;
                AnimateFlipperUp(LeftFlipper);
            }
            if (e.Key == Key.X && !isRightFlipperUp)
            {
                isRightFlipperUp = true;
                AnimateFlipperUp(RightFlipper);
            }
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Z && isLeftFlipperUp)
            {
                isLeftFlipperUp = false;
                AnimateFlipperDown(LeftFlipper);
            }
            if (e.Key == Key.X && isRightFlipperUp)
            {
                isRightFlipperUp = false;
                AnimateFlipperDown(RightFlipper);
            }
        }

        private void AnimateFlipperUp(Path flipper)
        {
            DoubleAnimation rotateAnimation = new DoubleAnimation();
            rotateAnimation.From = 0;
            rotateAnimation.To = -45;
            if (flipper == RightFlipper) { rotateAnimation.To = 45; }
            rotateAnimation.Duration = TimeSpan.FromMilliseconds(100);

            RotateTransform rotateTransform = (RotateTransform)flipper.RenderTransform;
            rotateTransform.BeginAnimation(RotateTransform.AngleProperty, rotateAnimation);
        }

        private void AnimateFlipperDown(Path flipper)
        {
            DoubleAnimation rotateAnimation = new DoubleAnimation();
            rotateAnimation.From = -45;
            if (flipper == RightFlipper) { rotateAnimation.From = 45; }
            rotateAnimation.To = 0;
            rotateAnimation.Duration = TimeSpan.FromMilliseconds(100);

            RotateTransform rotateTransform = (RotateTransform)flipper.RenderTransform;
            rotateTransform.BeginAnimation(RotateTransform.AngleProperty, rotateAnimation);
        }

    }
}