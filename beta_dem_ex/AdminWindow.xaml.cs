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
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {

        catalogEntities db = new catalogEntities();
        public AdminWindow()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData() 
        {
            gridwin.ItemsSource = db.Tovar.ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            AddWindow add = new AddWindow();
            add.ShowDialog();
            LoadData();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var del = (Tovar)gridwin.SelectedItem;
            if (del != null) 
            {
                db.Tovar.Remove(del);
                db.SaveChanges();
                gridwin.ItemsSource = db.Tovar.ToList();
            }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            gridwin.ItemsSource = db.Tovar.ToList();
        }

        private void Redakt_Click(object sender, RoutedEventArgs e)
        {
            Tovar selectedTovar = gridwin.SelectedItem as Tovar;

            if (selectedTovar == null)
            {
                MessageBox.Show("Пожалуйста, выберите товар для редактирования.", "Внимание");
                return;
            }

           //редактирование,и ID выбранного товара
            RedaktWindow editWin = new RedaktWindow(selectedTovar.id);
            editWin.ShowDialog(); 

            gridwin.ItemsSource = db.Tovar.ToList();
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            var query = db.Tovar.AsQueryable();
            string searchText = search.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText))
            { query = query.Where(x => x.tovar_name.ToLower().Contains(searchText) || x.tovar_art.ToLower().Contains(searchText));}
            gridwin.ItemsSource = query.ToList();
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            new OrdersWindow().ShowDialog();

        }
    }
}
