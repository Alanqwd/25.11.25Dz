using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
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

namespace _25._11._25Dz
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        
       
       private void ZADANIEtwo(object sender, RoutedEventArgs e)
        {
          zadanie zadanie = new zadanie();
            zadanie.Owner = this;
            zadanie.Show();
        }

        private void Start(object sender, RoutedEventArgs e)
        {
            Thread progressThread = new Thread(() =>
            {
                for (int i = 0; i <= 100; i++)
                {
                    Thread.Sleep(100);
                    Dispatcher.Invoke(() =>
                    {
                        progressBar.Value = i;
                        StatusText.Text = $"Прогресс: {i}%";
                    });
                }
                Dispatcher.Invoke(() => StatusText.Text = "Задача завершена");
            });
            progressThread.IsBackground = true;
            progressThread.Start();
        }


        private void StartHight(object sender, RoutedEventArgs e)
        {
    
  
            Thread highThread = new Thread(() => Update(TextBlockHigh, ThreadPriority.Highest))
            {
                Priority = ThreadPriority.Highest
            };
            highThread.Start();
     
        }

        private void Update(TextBlock textBlock, ThreadPriority priority)
        {
     
            for (int i = 1; i <= 100; i++)
            {
                Thread.Sleep(100);
                Dispatcher.Invoke(() =>
                {
                    StatusText.Text = $"Поток {Thread.CurrentThread.ManagedThreadId} [{priority}]: {i}";
                });  
            }
            Dispatcher.Invoke(() => StatusText.Text = "Задача с высоким приоритетом завершена");
  
        }


        private void Update(object sender, RoutedEventArgs e)
        {

            Thread thread = new Thread(() =>
            {
                for (int i = 1; i <= 10; i++)
                {
                    Thread.Sleep(100);

                }
            });
            thread.IsBackground = true;
            thread.Start();
            StatusText.Text = "Ошибка,нельзя обновить UI без Dispatcher ";
        }
    }
}