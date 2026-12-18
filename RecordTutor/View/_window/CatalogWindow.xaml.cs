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

namespace RecordTutor.View._window
{
    /// <summary>
    /// Логика взаимодействия для CatalogWindow.xaml
    /// </summary>
    public partial class CatalogWindow : Window
    {
        public CatalogWindow()
        {
            InitializeComponent();
        }

        private void LOG_OUT_CLICK(object sender, RoutedEventArgs e)
        {
            var Auth = new AuthWindow();
            Auth.Show();
            this.Close();
        }

        private void openProduct_CLICK(object sender, RoutedEventArgs e)
        {
            var product = new ProductWindow();
            product.Show();
            this.Close();
        }
    }
}
