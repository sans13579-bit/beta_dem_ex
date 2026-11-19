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
    /// Логика взаимодействия для AddWindow.xaml
    /// </summary>
    public partial class AddWindow : Window
    {

        catalogEntities db = new catalogEntities();
        public AddWindow()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Tovar tovar = new Tovar();
                tovar.tovar_art = art.Text;
                tovar.tovar_name = name.Text;
                tovar.ed_izmer = ed.Text;
                tovar.price = Convert.ToDecimal(price.Text);
                tovar.postavchik = post.Text;
                tovar.proizvod = prod.Text;
                tovar.tovar_category = cat.Text;
                tovar.tover_discount = Convert.ToDecimal(skid.Text);
                tovar.koll_na_sclade = Convert.ToInt32(ost.Text);
                tovar.tovar_description = desc.Text;
                db.Tovar.Add(tovar);
                db.SaveChanges();
                AdminWindow adminWin = new AdminWindow();
                adminWin.Show();
                this.Close();
            }
            catch { }
        }
    }
}
