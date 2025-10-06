using EXAM.DATABASE;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EXAM
{
    /// <summary>
    /// Логика взаимодействия для ProductWindow.xaml
    /// </summary>
    public partial class ProductWindow : Window
    {

        private ExamenForMatEntities _db = new ExamenForMatEntities();
        public ProductWindow()
        {
            InitializeComponent();
            LoadProducts();
        }

        public ProductWindow(User user)
        {
            InitializeComponent();
            LoadProducts();
        }


        private void LoadProducts()
        {
            var products = _db.Product.ToList();
            List<ProductViewModel> list = new List<ProductViewModel>();

            foreach (var product in products)
            {
                list.Add(new ProductViewModel(product));
            }
            // var product = _db.Product.Select(p => ProductViewModel(p)).ToList;
            ProductList.ItemsSource = list;
        }


        private void LogOutButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentSession.CurrentUser = null;
            new MainWindow().Show();
            Close();
        }

        private void Border_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            MessageBox.Show((sender as Border).Tag.ToString());
        }
    }
    public class ProductViewModel
    {
        private Product _product;
        public ProductViewModel(Product product)
        {
            _product = product;

            Id = _product.Id;
            Article = _product.Article;
            Name = _product.Name;
            UnitId = _product.UnitId;
            Price = _product.Price;
            ProviderId = _product.ProviderId;
            ProducerId = _product.ProducerId;
            CategoryId = _product.CategoryId;
            Discount = _product.Discount;
            AmountInStock = _product.AmountInStock;
            Description = _product.Description;
            Photo = _product.Photo;
            Category = _product.Category;
            Producer = _product.Producer;
            Provider = _product.Provider;
            Unit = _product.Unit;

            GetBackground();
            GetPrice();


        }
        public int Id { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public int UnitId { get; set; }
        public decimal Price { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public int ProviderId { get; set; }
        public int ProducerId { get; set; }
        public int CategoryId { get; set; }
        public decimal Discount { get; set; }
        public decimal AmountInStock { get; set; }
        public string Description { get; set; }
        public string Photo { get; set; }

        public virtual Category Category { get; set; }
        public virtual Producer Producer { get; set; }
        public virtual Provider Provider { get; set; }
        public virtual Unit Unit { get; set; }

        public Brush CardBackGround { get; set; }

        private void GetBackground()
        {
            if (Discount >= 15)
            {
                CardBackGround = (Brush)new BrushConverter().ConvertFromString("#2E8B57");
                return;

            }
            if (AmountInStock == 0)
            {
                CardBackGround = Brushes.LightBlue;
                return;
            }
            CardBackGround = (Brush)new BrushConverter().ConvertFromString("#7fff00");
        }

        private void GetPrice()
        {
            if (Discount == 0)
            {
                NewPrice = Price;
                return;
            }
            OldPrice = Price;
            NewPrice = Price * (1 - Discount / 100);
        }

    }
}
