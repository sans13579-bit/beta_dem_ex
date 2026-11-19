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
    /// Логика взаимодействия для RedaktWindow.xaml
    /// </summary>
    public partial class RedaktWindow : Window
    {
        catalogEntities db = new catalogEntities();
        private int _tovarId; 

        public RedaktWindow(int id)
        {
            InitializeComponent();
            _tovarId = id;

            Tovar tovar = db.Tovar.FirstOrDefault(x => x.id == _tovarId);

            if (tovar != null)
            {
                art.Text = tovar.tovar_art;
                name.Text = tovar.tovar_name;
                ed.Text = tovar.ed_izmer;
                price.Text = tovar.price.ToString();
                post.Text = tovar.postavchik;
                skid.Text = tovar.tover_discount.ToString();
                prod.Text = tovar.proizvod;
                ost.Text = tovar.koll_na_sclade.ToString();
                cat.Text = tovar.tovar_category;
                desc.Text = tovar.tovar_description;
            }
        }

        private void Change_Click(object sender, RoutedEventArgs e)
        {
            Tovar tovar = db.Tovar.FirstOrDefault(x => x.id == _tovarId);

            if (tovar != null)
            {
                try
                {
                    tovar.tovar_art = art.Text;
                    tovar.tovar_name = name.Text;
                    tovar.ed_izmer = ed.Text;

                    tovar.price = Convert.ToDecimal(price.Text);

                    tovar.postavchik = post.Text;
                    tovar.tover_discount = Convert.ToDecimal(skid.Text);
                    tovar.proizvod = prod.Text;
                    tovar.koll_na_sclade = Convert.ToInt32(ost.Text);
                    tovar.tovar_category = cat.Text;
                    tovar.tovar_description = desc.Text;

                    db.SaveChanges();

                    MessageBox.Show("Товар успешно изменен!");
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении: " + ex.Message);
                }
            }
        }
    }
}
