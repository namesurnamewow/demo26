using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo26
{
    public partial class ProductControl : UserControl
    {
        public ProductControl()
        {
            InitializeComponent();
        }
        // Метод для установки данных товара
        public void SetData(
            string category,
            string name,
            string description,
            string manufacturer,
            string supplier,
            decimal price,
            string unit,
            int stock,
            decimal discount)
        {
            lblCategory.Text = "Категория: " + category + " | ";
            lblName.Text = "Наименование: " + name;
            lblDescription.Text = "Описание: " + description;
            lblManufacturer.Text = "Производитель: " + manufacturer;
            lblSupplier.Text = "Поставщик: " + supplier;
            lblPrice.Text = "Цена: " + price.ToString("C");
            lblUnit.Text = "Ед. измерения: " + unit;
            lblStock.Text = "На складе: " + stock.ToString();
            lblDiscount.Text = "Скидка: " + discount.ToString() + "%";

           
            
        }
    }
}

