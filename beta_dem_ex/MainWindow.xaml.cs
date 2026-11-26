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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace beta_dem_ex
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        catalogEntities db = new catalogEntities();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = db.users.FirstOrDefault(x => x.login == Login.Text && x.password == Password.Password); //поиск польз в базе
                if (user == null)
                {
                    MessageBox.Show("Ошибка");
                    return;
                }
                if (user.role_id == 1)
                {
                    new AdminWindow().Show();
                    this.Close();
                }
                if (user.role_id == 2)
                {
                    new Menedger().Show();
                    this.Close(); 
                }

            }
            catch(Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            user user = new user();
            user.Show();
            this.Close();
        }
    }
}
