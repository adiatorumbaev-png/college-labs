using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Threading;

namespace PR12
{
    public partial class Task4 : Window
    {
        public Task4()
        {
            InitializeComponent();
        }

        private void Answer_Click(object sender, RoutedEventArgs e)
        {
            this.Cursor = Cursors.Wait;
            Thread.Sleep(1000);
            txtAnswer.Text = AnswerGenerator.GetRandomAnswer();
            this.Cursor = null;
        }
    }
}
