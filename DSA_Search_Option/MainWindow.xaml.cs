using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DSA_Search_Option
{
    public partial class MainWindow : Window
    {
        public class Product
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; } = "";
            public string Description { get; set; } = "";
            public decimal Price { get; set; }
        }

        private readonly List<Product> _productList = new List<Product>();
        private readonly List<Product> _cartList = new List<Product>();
        public ObservableCollection<Product> Products { get; } = new ObservableCollection<Product>();
        public ObservableCollection<Product> CartItems { get; } = new ObservableCollection<Product>();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            _productList.AddRange(new List<Product>
            {
                new Product { ProductID = 1,  ProductName = "Laptop",          Description = "15-inch gaming laptop",     Price = 55999.00m },
                new Product { ProductID = 2,  ProductName = "Mechanical Keyboard", Description = "RGB mechanical keyboard", Price = 2999.00m },
                new Product { ProductID = 3,  ProductName = "Wireless Mouse",   Description = "Ergonomic wireless mouse",  Price = 1299.00m },
                new Product { ProductID = 4,  ProductName = "Monitor",          Description = "27-inch 4K display",        Price = 18500.00m },
                new Product { ProductID = 5,  ProductName = "Headphones",       Description = "Noise-cancelling headset",  Price = 4799.00m },
                new Product { ProductID = 6,  ProductName = "Webcam",           Description = "1080p HD webcam",           Price = 1899.00m },
                new Product { ProductID = 7,  ProductName = "USB Hub",          Description = "7-port USB 3.0 hub",        Price = 799.00m  },
                new Product { ProductID = 8,  ProductName = "External SSD",     Description = "1TB portable SSD",          Price = 3499.00m },
                new Product { ProductID = 9,  ProductName = "Desk Lamp",        Description = "LED adjustable desk lamp",  Price = 649.00m  },
                new Product { ProductID = 10, ProductName = "Mousepad",         Description = "XL extended gaming pad",    Price = 499.00m  },
                new Product { ProductID = 11, ProductName = "Floral Sundress",     Description = "Light summer floral dress",  Price = 1299.00m  },
                new Product { ProductID = 12, ProductName = "Evening Gown",        Description = "Elegant full-length gown",   Price = 4999.00m  },
                new Product { ProductID = 13, ProductName = "Casual Midi Dress",   Description = "Everyday cotton midi dress", Price = 899.00m   },
                new Product { ProductID = 14, ProductName = "Cocktail Dress",      Description = "Sleeveless party dress",     Price = 2499.00m  },
                new Product { ProductID = 15, ProductName = "Wrap Dress",          Description = "V-neck adjustable wrap",     Price = 1599.00m  },
        });

            RefreshProductGrid();
            RefreshCartGrid();
        }

        private void RefreshProductGrid()
        {
            Products.Clear();
            foreach (var p in _productList)
                Products.Add(p);
        }

        private void RefreshCartGrid()
        {
            CartItems.Clear();
            foreach (var p in _cartList)
                CartItems.Add(p);
        }

        private Product ReadInputs()
        {
            if (!int.TryParse(txtID.Text.Trim(), out int id))
            {
                MessageBox.Show("Product ID must be a whole number.", "Validation",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return null;
            }
            if (!decimal.TryParse(txtSalary.Text.Trim(), out decimal price))
            {
                MessageBox.Show("Price must be a number.", "Validation",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return null;
            }
            return new Product
            {
                ProductID = id,
                ProductName = txtName.Text.Trim(),
                Description = txtTitle.Text.Trim(),
                Price = price
            };
        }


        private void FillInputs(Product p)
        {
            txtID.Text = p.ProductID.ToString();
            txtName.Text = p.ProductName;
            txtTitle.Text = p.Description;
            txtSalary.Text = p.Price.ToString("0.##");
        }

        private void ClearInputs()
        {
            txtID.Text = "";
            txtName.Text = "";
            txtTitle.Text = "";
            txtSalary.Text = "";
        }


        private void MyDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (myDataGrid.SelectedItem is Product p)
                FillInputs(p);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var product = ReadInputs();
            if (product == null) return;

            if (_productList.Exists(x => x.ProductID == product.ProductID))
            {
                MessageBox.Show("A product with ID " + product.ProductID + " already exists.", "Duplicate ID",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _productList.Add(product);
            RefreshProductGrid();
            ClearInputs();
            MessageBox.Show("Product '" + product.ProductName + "' added successfully.", "Add",
                            MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (myDataGrid.SelectedItem is Product selected)
            {
                _productList.RemoveAll(x => x.ProductID == selected.ProductID);
                RefreshProductGrid();
                ClearInputs();
                MessageBox.Show("Product '" + selected.ProductName + "' removed successfully.", "Remove",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Select a row to remove.", "Remove",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void AddToCartButton_Click(object sender, RoutedEventArgs e)
        {

            if (myDataGrid.SelectedItem is Product selected)
            {
                _cartList.Add(new Product
                {
                    ProductID = selected.ProductID,
                    ProductName = selected.ProductName,
                    Description = selected.Description,
                    Price = selected.Price
                });

                RefreshCartGrid();
                MessageBox.Show("'" + selected.ProductName + "' added to cart.", "Add to Cart",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Select a product from Available Items to add to cart.", "Add to Cart",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RemoveFromCartButton_Click(object sender, RoutedEventArgs e)
        {

            if (cartDataGrid.SelectedItem is Product selected)
            {
                _cartList.RemoveAll(x => x.ProductID == selected.ProductID);
                RefreshCartGrid();
                MessageBox.Show("'" + selected.ProductName + "' removed from cart.", "Remove from Cart",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Select an item from the cart to remove.", "Remove from Cart",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshProductGrid();
            RefreshCartGrid();
            myDataGrid.UnselectAll();
            ClearInputs();
            MessageBox.Show("All records have been cleared.", "Clear",
                            MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterProducts(txtSearch.Text.Trim());
        }

        private void ClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            FilterProducts("");
        }

        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterProducts(txtSearch?.Text.Trim() ?? "");
        }

        private void FilterProducts(string keyword)
        {
            var results = string.IsNullOrEmpty(keyword)
                ? new List<Product>(_productList)
                : _productList.FindAll(p =>
                    p.ProductID.ToString().Contains(keyword) ||
                    p.ProductName.ToLower().Contains(keyword.ToLower()) ||
                    p.Description.ToLower().Contains(keyword.ToLower()) ||
                    p.Price.ToString().Contains(keyword));

            var selected = (cmbSort?.SelectedItem as ComboBoxItem)?.Content?.ToString();

            switch (selected)
            {
                case "A - Z (Name)":
                    results = results.OrderBy(p => p.ProductName).ToList();
                    break;
                case "Price (High - Low)":
                    results = results.OrderByDescending(p => p.Price).ToList();
                    break;
                default: // Recent Added — preserve _productList insertion order
                    break;
            }

            Products.Clear();
            foreach (var p in results)
                Products.Add(p);
        }
    }
}