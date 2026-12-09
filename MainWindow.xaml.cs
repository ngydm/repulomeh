using System.IO.Pipelines;
using System.Security.AccessControl;
using System.Text;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace ugromadar
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer gametimer;
        private readonly Random random = new();

        private const double DefajumpStrength = -4;
        private const double RainyjumpStength = -2;

        private double fallingSpeed = 1.5;
        private double gravity = 0.20;      
        private double jumpStrength = -4;

        private int score = -2;
        private DispatcherTimer timer;
        private int spawnTickCounter = 20;
        private const int SpawnIntervalTicks = 35;
        private bool isGameOver = false;
        public MainWindow()
        {

            InitializeComponent();
            Focusable = true;
            Focus();
            

            gametimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(20)
            };
            gametimer.Tick += Timer_Tick;
        }


        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space && !e.IsRepeat && !isGameOver)
            {

                e.Handled = true;
                fallingSpeed = jumpStrength;

                if (!gametimer.IsEnabled)
                {
                    gametimer.Start();
                    Reset.IsEnabled = true;
                }
            }
        }

        private async void Timer_Tick(object? sender, EventArgs e)
        {
            if (isGameOver)
            {
                return;
            }


            UpdateBee();
            UpdateBee();
            SpawnObstaclesPeriodically();
            MoveObstacles();

            if (HasHitBoundary() || CheckObstacleCollision())
            {
                await TriggerGameOverAsync();
            }
        }

        private void UpdateBee()
        {
            double Top = Canvas.GetTop(bee);
            if (double.IsNaN(Top))
            {
                Top = 120;
            }

            fallingSpeed += gravity;
            if (fallingSpeed > 7)
            {
                fallingSpeed = 7;
            }

            Top += fallingSpeed;
            Canvas.SetTop(bee, Top);
        }

        private void SpawnObstaclesPeriodically()
        {
            spawnTickCounter++;
            if (spawnTickCounter >= SpawnIntervalTicks)
            {
                spawnTickCounter = 0;
                SpawnObstaclePair();
            }
        }

        private void SpawnObstaclePair()
        {
            double canvasHeight = palya.Height;
            double gapHeight = 110;
            double pipeWidth = 80;
            double minPipeHeight = 35;

            double maxTopHeight = canvasHeight - gapHeight - minPipeHeight;
            double topHeight = random.Next((int)minPipeHeight, (int)Math.Max(minPipeHeight + 1, maxTopHeight));
            double bottomTop = topHeight + gapHeight;
            double bottomHeight = Math.Max(0, canvasHeight - bottomTop);

            Rectangle topPipe = CreatePipeRectangle(pipeWidth, topHeight, 0, 0);
            Rectangle bottomPipe = CreatePipeRectangle(pipeWidth, bottomHeight, 0, bottomTop);

            palya.Children.Add(topPipe);
            palya.Children.Add(bottomPipe);
            score++;
            tbscore.Text = "Pontszám: "+score.ToString();
        }

        private static Rectangle CreatePipeRectangle(double width, double height, double left, double top)
        {
            Rectangle rect = new()
            {
                Width = width,
                Height = height,
                Fill = Brushes.DarkGreen,
                Stroke = Brushes.Black,
                StrokeThickness = 1,

                Tag = "obstacle"
            };
            Canvas.SetLeft(rect, left-80);
            Canvas.SetTop(rect, top);
            return rect;
        }

        private void MoveObstacles()
        {
            for (int i = palya.Children.Count - 1; i >= 0; i--)
            {
                if (palya.Children[i] is Rectangle rect && rect.Tag as string == "obstacle")
                {
                    double Left = Canvas.GetLeft(rect);
                    if (double.IsNaN(Left))
                    {
                        Left = 0;
                    }

                    Left += 10;
                    Canvas.SetLeft(rect, Left);

                    if (Left < -rect.Width - 20)
                    {
                        palya.Children.RemoveAt(i);
                    }
                }
            }
        }

        private bool HasHitBoundary()
        {
            double top = Canvas.GetTop(bee);
            if (double.IsNaN(top))
            {
                top = 0;
            }

            double beeHeight = bee.ActualHeight > 0 ? bee.ActualHeight : bee.Height;
            return top <= 0 || (top + beeHeight) >= palya.Height;
        }

        private bool CheckObstacleCollision()
        {
            Rect beeRect = GetElementBounds(bee, palya);
            beeRect.Inflate(-4, -8);

            foreach (var child in palya.Children)
            {
                if (child is Rectangle rect && rect.Tag as string == "obstacle")
                {
                    Rect obstacleRect = GetElementBounds(rect, palya);
                    if (beeRect.IntersectsWith(obstacleRect))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static Rect GetElementBounds(FrameworkElement element, Canvas canvas)
        {
            double left = Canvas.GetLeft(element);
            double top = Canvas.GetTop(element);

            if (double.IsNaN(left)) left = 0;
            if (double.IsNaN(top)) top = 0;

            if (element.Parent is FrameworkElement parent && !ReferenceEquals(parent, canvas))
            {
                Point offset = parent.TranslatePoint(new Point(0, 0), canvas);
                left += offset.X;
                top += offset.Y;
            }

            double width = element.ActualWidth > 0 ? element.ActualWidth : element.Width;
            double height = element.ActualHeight > 0 ? element.ActualHeight : element.Height;

            return new Rect(left, top, Math.Max(0, width), Math.Max(0, height));
        }

        private async Task TriggerGameOverAsync()
        {
            isGameOver = true;
            gametimer.Stop();

            await Task.Delay(350);
            MessageBox.Show("Game Over");
        }
        private void SetBackground(string relativePath)
        {
            MainBackground.Source = new BitmapImage(new Uri("/" + relativePath.TrimStart('/'), UriKind.Relative));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            SetBackground("pixellandscape.jpg");
            kodOverlay.Visibility = Visibility.Collapsed;
            jumpStrength = DefajumpStrength;
            Alap.IsEnabled = false;
            Eso.IsEnabled = true;
            Kod.IsEnabled = true;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            SetBackground("rainybackgroundforflap.png");
            kodOverlay.Visibility = Visibility.Collapsed;
            jumpStrength = RainyjumpStength;
            Alap.IsEnabled = true;
            Eso.IsEnabled = false;
            Kod.IsEnabled = true;

            
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            kodOverlay.Visibility = Visibility.Visible;
            Alap.IsEnabled = true;
            Eso.IsEnabled = true;
            Kod.IsEnabled = false;
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            gametimer.Stop();
            isGameOver = false;

            fallingSpeed = 1.5;
            score = -2;
            spawnTickCounter = 20;
            tbscore.Text = "Pontszám: " + score.ToString();

            for (int i = palya.Children.Count - 1; i >= 0; i--)
            {
                if (palya.Children[i] is Rectangle rect && rect.Tag as string == "obstacle")
                {
                    palya.Children.RemoveAt(i);
                }
            }

            Canvas.SetTop(bee, 120);

            Alap.IsEnabled = true;
            Eso.IsEnabled = true;
            Kod.IsEnabled = true;
            Reset.IsEnabled = false;

        }
    }
}