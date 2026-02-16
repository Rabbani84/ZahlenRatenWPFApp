using System.Text;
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

namespace ZahlenRathenWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        int z1, z2, z3;
        Functions func = new Functions();
        Models model = new Models();
        HashSet<int> randomZahl = new HashSet<int>();

        private DispatcherTimer timer = new DispatcherTimer();
        private int seconds;

        
       
        public MainWindow()
        {
            InitializeComponent();

            randomZahl = func.zahlenRathen();
            //randomText.Text = func.getzahlenRathen(randomZahl);
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            seconds++;
            zeitText.Content = $"{seconds} Seconds";
        }

        private void eintragen_Click(object sender, RoutedEventArgs e)
        {
            z1 = ersteZ.Value ?? 0;
            z2 = zweiZ.Value ?? 0;
            z3 = dreiZ.Value ?? 0;

            HashSet<int> eingabe = new HashSet<int>();

            int countVerglich = func.zahlVergleicheninZahl(eingabe, randomZahl);
            int posVerglich = func.zahlVergleicheninPos(eingabe, randomZahl);

            eingabe.Add(z1);
            eingabe.Add(z2);
            eingabe.Add(z3);
            model.Eingabe = func.zahleneingeben(z1, z2, z3);

            eingabelist.Items.Add(func.geteingabeZahlen(model.Eingabe));
            rictigelist.Items.Add(func.zahlVergleicheninZahl(eingabe, randomZahl));
            poslist.Items.Add(func.zahlVergleicheninPos(eingabe, randomZahl));
            if (func.zahlVergleicheninZahl(eingabe, randomZahl) == 3 && func.zahlVergleicheninPos(eingabe, randomZahl) == 3)
            {
                ergbnis.Text = "!!!!!!!!!!GEWONNEN!!!!!!!!!!";
                timer.Stop();
                MessageBoxResult result = MessageBox.Show("Möchten Sie noch einmal spielen? ","!!!GEWONNEN!!!",  MessageBoxButton.OKCancel);
                if (result == MessageBoxResult.OK)
                {
                    InitializeComponent();
                    ergbnis.Text = "";
                    eingabelist.Items.Clear();
                    rictigelist.Items.Clear();
                    poslist.Items.Clear();

                    ersteZ.Value = null;
                    zweiZ.Value  = null;
                    dreiZ.Value  = null;
                    
                    
                    randomZahl = func.zahlenRathen();
                    //randomText.Text = func.getzahlenRathen(randomZahl);
                    timer.Interval = TimeSpan.FromSeconds(1);
                    seconds = 0;
                    
                    timer.Start();
                    eintragen_Click(sender, e);
                }
                else
                {
                    Environment.Exit(0);
                }
            }



        }
    }
    
}
