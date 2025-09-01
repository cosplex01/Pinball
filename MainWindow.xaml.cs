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
            InitializeGame();
        }

        private void InitializeGame()
        {
            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(16); // ~60 FPS
            gameTimer.Tick += GameTimer_Tick;

            // Initial ball position and velocity
            ballX = 180;
            ballY = 550;
            ballVelocityX = 0;
            ballVelocityY = 5; // The ball is initially at rest

            gameTimer.Start();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // 1. Apply gravity (acceleration)
            ballVelocityY += 0.5; // Simple gravity

            // 2. Update ball position
            ballX += ballVelocityX;
            ballY += ballVelocityY;

            // 3. Collision Detection (simplified)
            CheckForCollisions();

            Canvas.SetLeft(Pinball, ballX);
            Canvas.SetTop(Pinball, ballY);

            // 4. Update the UI using the TranslateTransform
            PinballTransform.X = ballX - 180;
            PinballTransform.Y = ballY - 550;
            // 5. Check game over conditions
            // ...
        }

        private void CheckForCollisions()
        {
            // Collision with walls
            Rect ballBounds = new Rect(ballX, ballY, Pinball.Width, Pinball.Height);
            // Collision with walls - Now using the correct method
            Rect topWallBounds = new Rect(Canvas.GetLeft(TopWall), Canvas.GetTop(TopWall), TopWall.Width, TopWall.Height);
            Rect leftWallBounds = new Rect(Canvas.GetLeft(LeftWall), Canvas.GetTop(LeftWall), LeftWall.Width, LeftWall.Height);
            Rect rightWallBounds = new Rect(Canvas.GetLeft(RightWall), Canvas.GetTop(RightWall), RightWall.Width, RightWall.Height);

            if (topWallBounds.IntersectsWith(ballBounds) || ballY <= 0)
            {
                ballVelocityY *= -1;
            }
            if (leftWallBounds.IntersectsWith(ballBounds) || ballX <= 0)
            {
                ballVelocityX *= -1;
            }
            if (rightWallBounds.IntersectsWith(ballBounds) || ballX >= GameCanvas.Width - Pinball.Width)
            {
                ballVelocityX *= -1;
            }

            // Collision with bumper
            Rect bumperBounds = new Rect(Canvas.GetLeft(Bumper1), Canvas.GetTop(Bumper1), Bumper1.Width, Bumper1.Height);
            if (bumperBounds.IntersectsWith(ballBounds))
            {
                ballVelocityX *= -1.5;
                ballVelocityY *= -1.5;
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

            // Collision with a bumper (e.g., `Bumper1`)
            var bumperRect = new Rect(Canvas.GetLeft(Bumper1), Canvas.GetTop(Bumper1), Bumper1.Width, Bumper1.Height);
            var ballRect = new Rect(ballX, ballY, Pinball.Width, Pinball.Height);


            // Collision with flippers
            // This is more complex as it involves user input and rotational physics.
            // You'd check for a collision and then apply a force based on the flipper's angle and rotation speed.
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
            // Add logic for Key.M for the right flipper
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
            rotateAnimation.To = -45; // Rotate up to 45 degrees
            if(flipper == RightFlipper) { rotateAnimation.To = 45; }
            rotateAnimation.Duration = TimeSpan.FromMilliseconds(100);

            RotateTransform rotateTransform = (RotateTransform)flipper.RenderTransform;
            rotateTransform.BeginAnimation(RotateTransform.AngleProperty, rotateAnimation);
        }

        private void AnimateFlipperDown(Path flipper)
        {
            DoubleAnimation rotateAnimation = new DoubleAnimation();
            rotateAnimation.From = -45;                        
            if (flipper == RightFlipper) { rotateAnimation.From = 45; }
            rotateAnimation.To = 0; // Rotate back to original position            
            rotateAnimation.Duration = TimeSpan.FromMilliseconds(100);

            RotateTransform rotateTransform = (RotateTransform)flipper.RenderTransform;
            rotateTransform.BeginAnimation(RotateTransform.AngleProperty, rotateAnimation);
        }

    }
}