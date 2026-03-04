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
    public partial class BestSalesCard : UserControl
    {
        private Product xproduct; // store the product 
        public BestSalesCard(Product product)
        {
            InitializeComponent();
            xproduct = product;

            label1.Text = product.Name;
            label2.Text = product.Price.ToString("0.00");
            label3.Text = product.Description;

            if (!string.IsNullOrEmpty(product.ImagePath))
                pictureBox1.Image = Product.LoadImageSafe(product.ImagePath);
        }

        private void BestSalesCard_Load(object sender, EventArgs e)
        {
           
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var existing = Application.OpenForms.OfType<DetailsForm>()
                   .FirstOrDefault(f => f.Tag == xproduct);

            if (existing == null)
            {
                DetailsForm d = new DetailsForm(xproduct);
                d.Tag = xproduct; // optional, track which product
                d.Show();
            }
            else
            {
                existing.BringToFront();
            }
        }
    }
}
