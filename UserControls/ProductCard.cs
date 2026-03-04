using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Perfume_shop.UserControls
{
    public partial class ProductCard : UserControl
    {
        private Product _product; // store the product 
        public ProductCard(Product product)
        {
            InitializeComponent();
            _product = product;

            label1.Text = product.Name;
            label2.Text = product.Price.ToString("0.00");
            label3.Text = product.Description;

            if (!string.IsNullOrEmpty(product.ImagePath))
                pictureBox1.Image = Product.LoadImageSafe(product.ImagePath);

        }

        private void ProductCard_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            //PictureBox clickedImage = sender as PictureBox;
            //this.Hide();
            //if (clickedImage?.Tag is Product item)
            //{
            //    new DetailsForm(item);
            //}
            new DetailsForm(_product).Show();
        }

        private void ProductCard_Click(object sender, EventArgs e)
        {
            new DetailsForm(_product).Show();
        }
    }
}
