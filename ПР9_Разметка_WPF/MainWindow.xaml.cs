using System.Windows;
using System.Windows.Controls;

namespace PR9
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
                case "Example1": new Example1().Show(); break;
                case "Example2": new Example2().Show(); break;
                case "Example3": new Example3().Show(); break;
                case "Example4a": new Example4a().Show(); break;
                case "Example4b": new Example4b().Show(); break;
                case "Example5a": new Example5a().Show(); break;
                case "Example5b": new Example5b().Show(); break;
                case "Example6a": new Example6a().Show(); break;
                case "Example6b": new Example6b().Show(); break;
                case "Example7a": new Example7a().Show(); break;
                case "Example7b": new Example7b().Show(); break;
                case "Example7c": new Example7c().Show(); break;
                case "Example8": new Example8().Show(); break;
                case "Example9a": new Example9a().Show(); break;
                case "Example9b": new Example9b().Show(); break;
                case "Example9c": new Example9c().Show(); break;
                case "Task": new Task().Show(); break;
            }
        }
    }
}
