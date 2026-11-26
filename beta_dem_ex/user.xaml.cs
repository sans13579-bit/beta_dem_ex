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

namespace beta_dem_ex
{
    /// <summary>
    /// Логика взаимодействия для user.xaml
    /// </summary>
    public partial class user : Window
    {
        catalogEntities db = new catalogEntities();
        public user()
        {
            InitializeComponent();
            LoadData();

        }
        private void LoadData()
        {

            gridwin.ItemsSource = db.Tovar.ToList();
        }

    
    }
}
