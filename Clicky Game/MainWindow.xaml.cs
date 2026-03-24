using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
namespace Clicky_Game
{

    public partial class MainWindow : Window
    {
        DispatcherTimer gameTimer = new DispatcherTimer();

        List<Ellipse> removeThis = new List<Ellipse>();


        int spawnRate = 60;
        int currentRate;
        int lastScore = 0;
        int health = 350;
        int posX;
        int posY;
        int score = 0;

        double growthRate = 0.6;

        Random rand = new Random();



        MediaPlayer playClickSound = new MediaPlayer(); //pt sunet
        MediaPlayer playerPopSound = new MediaPlayer();



        Uri ClickedSound;
        Uri PoppedSound;


        Brush brush;

        public MainWindow()
        {
            InitializeComponent();



            gameTimer.Tick += GameLoop;
            gameTimer.Interval = TimeSpan.FromMilliseconds(20);
            gameTimer.Start();

            currentRate = spawnRate;



            ClickedSound = new Uri("pack://siteoforigin:,,,/sound/clickedpop.mp3");
            PoppedSound = new Uri("pack://siteoforigin:,,,/sound/pop.mp3");

        }

        private void GameLoop(object sender, EventArgs e) //contor joc
        {




            txtScore.Content = "Score: " + score;
            txtLastScore.Content = "Last Score: " + lastScore;


            currentRate -= 5;


            if (currentRate < 1)
            {

                currentRate = spawnRate;


                posX = rand.Next(0, (int)(MyCanvas.ActualWidth - 70));
                posY = rand.Next(0, (int)(MyCanvas.ActualHeight - 70));



                brush = new SolidColorBrush(Color.FromRgb((byte)rand.Next(1, 255), (byte)rand.Next(1, 255), (byte)rand.Next(1, 255)));


                Ellipse circle = new Ellipse
                {

                    Tag = "circle",
                    Height = 10,
                    Width = 10,
                    Stroke = Brushes.Black,
                    StrokeThickness = 1,
                    Fill = brush

                };

                //baga bilutele noi colorate in joc
                Canvas.SetLeft(circle, posX);

                Canvas.SetTop(circle, posY);

                MyCanvas.Children.Add(circle);
            }

            //cresc bilutlele

            foreach (var x in MyCanvas.Children.OfType<Ellipse>())
            {


                x.Height += growthRate;
                x.Width += growthRate;
                x.RenderTransformOrigin = new Point(0.5, 0.5);


                //daca dimensiunea bilutei ajunge deasupra 70 explodeaza si scade viata
                if (x.Width > 70)
                {

                    removeThis.Add(x);
                    health -= 15;
                    playerPopSound.Open(PoppedSound);
                    playerPopSound.Play();

                }

            }


            if (health > 1)
            {

                healthBar.Width = health;
            }
            else
            {

                GameOverFunction();
            }


            foreach (Ellipse i in removeThis)
            {

                MyCanvas.Children.Remove(i);
            }


            if (score > 5)
            {

                spawnRate = 25;
            }


            if (score > 20)
            {

                spawnRate = 15;
                growthRate = 1.5;
            }


        }

        private void ClickOnCanvas(object sender, MouseButtonEventArgs e)
        {
            //click event


            if (e.OriginalSource is Ellipse)
            {

                Ellipse circle = (Ellipse)e.OriginalSource;


                MyCanvas.Children.Remove(circle);


                score++;


                playClickSound.Open(ClickedSound);
                playClickSound.Play();

            }
        }

        private void GameOverFunction()
        {


            gameTimer.Stop();


            MessageBox.Show("Game Over" + Environment.NewLine + "You Scored: " + score + Environment.NewLine + "Click Ok to play again!");


            foreach (var y in MyCanvas.Children.OfType<Ellipse>())
            {

                removeThis.Add(y);
            }
            //sterge ce era pe ecran dupa game over
            foreach (Ellipse i in removeThis)
            {
                MyCanvas.Children.Remove(i);
            }

            // reseteaza jocul
            growthRate = .6;
            spawnRate = 60;
            lastScore = score;
            score = 0;
            currentRate = 5;
            health = 350;
            removeThis.Clear();
            gameTimer.Start();


        }
    }
}
