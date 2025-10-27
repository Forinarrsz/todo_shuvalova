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

namespace todo_shuvalova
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
        private void AddTodoButon_Click(object sender, RoutedEventArgs e)
        {
            string TodoText = ToDoInput.Text;
            if (!string.IsNullOrEmpty(TodoText))
            {
                TextBlock TodoItem = new TextBlock() { Text = TodoText, Margin = new Thickness(20) };
                ToDoList.Children.Add(TodoItem);
                ToDoInput.Clear();
            }
        }
    }
}