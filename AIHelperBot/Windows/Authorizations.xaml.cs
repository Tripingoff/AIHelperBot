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

namespace AIHelperBot.Windows
{
    /// <summary>
    /// Логика взаимодействия для Authorizations.xaml
    /// </summary>
    public partial class Authorizations : Window
    {
        public Authorizations()
        {
            InitializeComponent();
        }

        private void BtnOpenPB_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnRegForm_Click(object sender, RoutedEventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();

            Authorizations authorizations = new Authorizations();
            authorizations.Owner= this;
            this.Close();
        }

        private void BtnCloseWindow_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnOpenLoginWindow_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }
}
