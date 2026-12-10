using System.Windows;
using System.Windows.Controls;

namespace PR12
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
                case "Task3": new Task3().Show(); break;
                case "Task4": new Task4().Show(); break;
            }
        }
    }
}
