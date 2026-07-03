using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Подготовка_к_экзамену.data;
using Подготовка_к_экзамену.Новая_папка;

namespace Подготовка_к_экзамену
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow1.xaml
    /// </summary>
    public partial class LoginWindow1 : Window
    {
        private ContextDB db;
        public LoginWindow1()
        {
            InitializeComponent();
            db = new ContextDB();
            db.Database.EnsureCreated();
            if (!db.Users.Any())
            {
                db.Users.Add(new User
                {
                    Login = "Оператор",
                    Password = "123"
                });
                db.SaveChanges();
            }
        }

        private void EnterLogin_Click(object sender, RoutedEventArgs e)
        {
            string error = "";
            if(LoginEnter.Text == "")
            {
                error += "TU TYPOI";
            }

            if (PasswordEnter.Password == "")
            {
                error += "TU TYPOI";
            }

            if (error != "")
            {
                MessageBox.Show(error);
                return;
            }
            var user = (from u in db.Users
                       where u.Login == LoginEnter.Text
                       select u).FirstOrDefault();
            if (user == null)
            {
                MessageBox.Show("erorr");
                return;
            }

            if (user.Password == PasswordEnter.Password)
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show ();
                this.Close ();
            }

            else
            {
                MessageBox.Show("ERROR DUMB");
                return;
            }
    }
}
}
