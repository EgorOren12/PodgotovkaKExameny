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
using Подготовка_к_экзамену.data;
using Подготовка_к_экзамену.Новая_папка;

namespace Подготовка_к_экзамену
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ContextDB db;
        public MainWindow()
        {
            InitializeComponent();
            db = new ContextDB();
            db.Database.EnsureCreated();
            LoadData();
        }

        private void LoadData()
        {
            d.ItemsSource = db.Books.ToList();
        }

        private void dobavit_Click(object sender, RoutedEventArgs e)
        {
            string error = "";
            if(NameText.Text == "")
            {
                error += "vu menia zadolbali yshe";
            }

            if (PublisherText.Text == "")
            {
                error += "vu menia zadolbali yshe";
            }

            if (YearPublishedText.Text == "")
            {
                error += "vu menia zadolbali yshe";
            }

            if (TotalCopiesText.Text == "")
            {
                error += "vu menia zadolbali yshe";
            }

            if (AuthorIDText.Text == "")
            {
                error += "vu menia zadolbali yshe";
            }

            if (error != "")
            {
                MessageBox.Show(error);
                return;
            }

            try
            {
                Books bookes = new Books()
                {
                    Name = NameText.Text,
                    Publisher = PublisherText.Text,
                    YearPublished = Convert.ToInt32(YearPublishedText.Text),
                    TotalCopies = Convert.ToInt32(TotalCopiesText.Text),
                    DostypnoDlyaVudachi = DostypnoDlyaVudachiText.IsChecked.Value,
                    AuthorID = Convert.ToInt32(AuthorIDText.Text),
                };
                db.Books.Add(bookes);
                db.SaveChanges();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error");
            }
        }

        private void delete_Click(object sender, RoutedEventArgs e)
        {
            if (d.SelectedItem is not Books selected)
            {
                MessageBox.Show("d", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                db.Books.Remove(selected);
                db.SaveChanges();
                LoadData();
            }

            catch (Exception ex)
            {
                MessageBox.Show("error");
            }
        }

        private void EDIT_Click(object sender, RoutedEventArgs e)
        {
            if (d.SelectedItem is not Books selected)
            {
                MessageBox.Show("d", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string error = "";
            if (NameText.Text == "")
            {
                error += "vu menia zadolbali yshe";
            }

            if (PublisherText.Text == "")
            {
                error += "vu menia zadolbali yshe";
            }

            if (YearPublishedText.Text == "")
            {
                error += "vu menia zadolbali yshe";
            }

            if (TotalCopiesText.Text == "")
            {
                error += "vu menia zadolbali yshe";
            }

            if (AuthorIDText.Text == "")
            {
                error += "vu menia zadolbali yshe";
            }

            if (error != "")
            {
                MessageBox.Show(error);
                return;
            }

            try
            {

                selected.Name = NameText.Text;
                selected.Publisher = PublisherText.Text;
                selected.YearPublished = Convert.ToInt32(YearPublishedText.Text);
                selected.TotalCopies = Convert.ToInt32(TotalCopiesText.Text);
                selected.DostypnoDlyaVudachi = DostypnoDlyaVudachiText.IsChecked.Value;
                selected.AuthorID = Convert.ToInt32(AuthorIDText.Text);

                db.SaveChanges();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error");
            }
        }

        private void filtr_Click(object sender, RoutedEventArgs e)
        {
            var author = (from a in db.Books where a.Publisher == FiltrZnach.Text select a).ToList();
            d.ItemsSource = author;
            
        }
    }
}