using Instruments.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace Toys.Helpers
{
    public class ProductItem
    {
        public Products Entity { get; set; }
        public string Article { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string ManufacturerName { get; set; }
        public string SupplierName { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; }
        public int StockQuantity { get; set; }
        public int Discount { get; set; }
        public ImageSource Photo { get; set; }

        public bool HasDiscount => Discount > 0;
        public decimal FinalPrice => Price - Price * Discount / 100;
        private const int BigDiscountThreshold = 17;


        public Brush RowForeground => (StockQuantity > 0 && Discount > 17) ? Brushes.White : Brushes.Black;
        public Brush RowBackground
        {
            get
            {
                if (StockQuantity == 0)
                {
                    return (Brush)Application.Current.FindResource("OutOfStockBrush");
                }
                if (Discount > BigDiscountThreshold)
                {
                    return (Brush)Application.Current.FindResource("BigDiscountBrush");
                }
                return (Brush)Application.Current.FindResource("BackgroundBrush");
            }
        }

        public static ProductItem FromEntity(Products p)
        {

            return new ProductItem
            {
                Entity = p,
                Article = p.AIrticle,
                ProductName = p.Product_Name,
                CategoryName = p.Categories.Name,
                Description = p.Description,
                ManufacturerName = p.Manufacturers.Name,
                SupplierName = p.Suppliers.Name,
                Price = p.Price,
                Unit = p.Unit,
                StockQuantity = p.Stock_Quantity,
                Discount = (int)p.Discount,
                Photo = ImageHelper.Load(p.PhotoPath)
            };
        }
    }
}
