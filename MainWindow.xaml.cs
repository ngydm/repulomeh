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
        private double fallingSpeed = 1.5;
        private double gravity = 0.20;      
        private double jumpStrength = -5;
        private int score = 0;
        private DispatcherTimer timer;
        public MainWindow()
        {

            InitializeComponent();
            this.Focusable = true;
            this.Focus();
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(10);
            timer.Tick += Timer_Tick;
        }
        

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            // Check if Space key is pressed
            if (e.Key == Key.Space)
            {
                e.Handled = true;
                fallingSpeed = jumpStrength;

                timer.Start();
                double fel = Canvas.GetTop(bee);

                Canvas.SetTop(bee, fel);


            }
            
        }
        private void Timer_Tick(object? sender, EventArgs e)
        {
            Collisioncheck();
            PipeMove();

        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void Collisioncheck()
        {
            
            double Pozicio =Canvas.GetTop(bee);


            fallingSpeed += gravity;
            if (fallingSpeed > 12)
            {
                fallingSpeed = 12;
            }
            double frisstes = Pozicio + fallingSpeed;
            Canvas.SetTop(bee, frisstes);

            if (Pozicio <= 0 || Pozicio >= 300)
            {
                timer.Stop();
                MessageBox.Show("Game Over");

            }

        }
        private void PipeMove()
        {
            double pipe1Poz = Canvas.GetLeft(pipefent);
            double PipeMoveSpeed = 2;

            Canvas.SetLeft(pipefent, pipe1Poz + PipeMoveSpeed);
            Canvas.SetLeft(pipelent, pipe1Poz + PipeMoveSpeed);
            double BeePoz = Canvas.GetTop(bee);
            tbcheck.Text = BeePoz.ToString("0.0") + pipe1Poz.ToString();
            if (pipe1Poz <= 700 && pipe1Poz >= 570)
            {
                if (BeePoz <= 100 || BeePoz >= 200)
                {
                    timer.Stop();
                    MessageBox.Show("Game Over");
                }
            }
            if (pipe1Poz == 650)
            {
                score++;
                tbscore.Text = "Pontszám:0" + score.ToString();
            }

            if (pipe1Poz == 280)
            {
                SpawnObstacle();
            }
        }

            private void SpawnObstacle()
            {
                Rectangle fent = new Rectangle();
                fent.Width = 80;
                fent.Height = 190;
                fent.Fill = Brushes.DarkGreen;
                fent.Stroke = Brushes.Black;
                fent.Name = "fent";


            Canvas.SetLeft(fent, -40);
                Canvas.SetBottom(fent, 250); 

            Rectangle lent = new Rectangle();
            lent.Width = 80;
            lent.Height = 190;
            lent.Fill = Brushes.DarkGreen;
            lent.Stroke = Brushes.Black;
            lent.Name = "lent";


            Canvas.SetLeft(lent, -40);
            Canvas.SetTop(lent, 250);


            palya.Children.Add(fent);
            palya.Children.Add(lent);
        }

         
    }
}