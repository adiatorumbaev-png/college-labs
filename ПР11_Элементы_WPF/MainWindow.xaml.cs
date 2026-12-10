using System.Windows;
using System.Windows.Controls;

namespace PR11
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
                case "Pr1": new Pr1().Show(); break;
                case "Pr2": new Pr2().Show(); break;
                case "Pr3a": new Pr3a().Show(); break;
                case "Pr3b": new Pr3b().Show(); break;
                case "Pr4": new Pr4().Show(); break;
                case "Pr5": new Pr5().Show(); break;
                case "Pr6": new Pr6().Show(); break;
                case "Pr7": new Pr7().Show(); break;
                case "Pr8": new Pr8().Show(); break;
            }
        }
    }
}
