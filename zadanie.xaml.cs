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
using System.Windows.Shapes;

namespace _25._11._25Dz
{
    /// <summary>
    /// Логика взаимодействия для zadanie.xaml
    /// </summary>
    public partial class zadanie : Window
    {
        public zadanie()
        {
            InitializeComponent();
        }




        private void StartB(object sender, RoutedEventArgs e)
        {


            Thread threadLowest = new Thread(() => CountNumbers(1, LowestTextBlock)) { Priority = ThreadPriority.Lowest };

            Thread threadNormal = new Thread(() => CountNumbers(2, NormalTextBlock)) { Priority = ThreadPriority.Normal };

            Thread threadHighest = new Thread(() => CountNumbers(3, HighestTextBlock)) { Priority = ThreadPriority.Highest };


            threadLowest.Start();
            threadNormal.Start();
            threadHighest.Start();


            threadLowest.Join();
            threadNormal.Join();
            threadHighest.Join();

            MessageBox.Show("Все потоки завершены!");
        }

        private void CountNumbers(int threadId, TextBlock textBlock)
        {
            for (int i = 1; i <= 100; i++)
            {

                Dispatcher.Invoke(() => textBlock.Text = $"Поток {threadId}: {i}");
                Thread.Sleep(100);
            }
        }
    }
        
}
