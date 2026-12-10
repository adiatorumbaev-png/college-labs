using System.Windows;
using System.Windows.Controls;

namespace PR10
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            string name = (string)((Button)sender).Tag;
            switch (name)
            {
                case "Task1": new Task1().Show(); break;
                case "Task2": new Task2().Show(); break;
            }
        }
    }
}
