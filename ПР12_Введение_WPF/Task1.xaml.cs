using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Threading;

namespace PR12
{
    public partial class Task1 : Window
    {
        public Task1()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (textBoxName.Text == string.Empty)
            {
                MessageBox.Show("Вы не ввели свое имя!");
            }
            else
            {
                MessageBox.Show("Привет!" + textBoxName.Text);
            }
        }
    }
}
