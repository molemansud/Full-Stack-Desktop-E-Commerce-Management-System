using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Identity.Client;

namespace Perfume_shop
{
    public partial class DetailsForm : Form
    {
        private Product productTemplate;

        public DetailsForm()
        {
            InitializeComponent();
        }
        // recueve item to put info : 
        public DetailsForm(Product item)
        {
            InitializeComponent();

            productTemplate = item ?? new Product();
            //
            //_item = item; // save the item
            //LoadItem();    // fill form with data
            label1.Text = productTemplate.Name;   // product name
            label2.Text = productTemplate.Price.ToString("0.00"); // price
            label3.Text = productTemplate.Description;


            // Load image safely from path
            if (!string.IsNullOrEmpty(productTemplate.ImagePath)
                && File.Exists(productTemplate.ImagePath))
            {
                pictureBox1.Image = Product.LoadImageSafe(productTemplate.ImagePath);
            }
            else
            {
                pictureBox1.Image = null; // optional placeholder
            }

           // MessageBox.Show(item.ImagePath + "\nExists? " + File.Exists(item.ImagePath));

        }







        public string selectedSize = null;


        private void SetSelectedSize(int index)
        {
            switch (index)
            {
                case 0:
                    selectedSize = "30 ml";
                    break;
                case 1:
                    selectedSize = "50 ml ";
                    break;
                case 2:
                    selectedSize = "75 ml";
                    break;
                case 3:
                    selectedSize = "100 ml";
                    break;
                case 4:
                    selectedSize = "150 ml";
                    break;
                case 5:
                    selectedSize = "200 ml";
                    break;
                default:
                    selectedSize = null;
                    break;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("Login required.");
                return;
            }
            SetSelectedSize(comboBox1.SelectedIndex);

            if (selectedSize != null)
            {
                int qty = (int)numericUpDown1.Value;

                if (qty <= 0)
                {
                    MessageBox.Show("Please select valid quantity");
                    return;
                }

                CartItem item = new CartItem
                {
                    Products = productTemplate,
                    Quantity = qty,
                    SelectedSize = selectedSize,
                    ProductImage = Product.LoadImageSafe(productTemplate.ImagePath)
                };

                CartManager.AddItem(item);

                MessageBox.Show("Added to cart");
            }
            else
            {
                MessageBox.Show("Choose a size please");
            }

        }

        private void DetailsForm_Load(object sender, EventArgs e)
        {
            if (!UserSession.IsLoggedIn)
            {
                pictureBox10.Visible = true;
            }
            pictureBox10.Visible = false;


        }

        private void label9_Click(object sender, EventArgs e)
        {
            this.Hide();
            Mainform mainform = new Mainform();
            mainform.Show();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            this.Hide();
            MenCategory menCategory = new MenCategory();
            menCategory.Show();

        }

        private void label11_Click(object sender, EventArgs e)
        {
            this.Hide();
            WomenCategory womenCategory = new WomenCategory();
            womenCategory.Show();
        }

        private void label12_Click(object sender, EventArgs e)
        {
            this.Hide();
            Mainform mainform = new Mainform();
            mainform.Show();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            CardForm cardForm = new CardForm();
            cardForm.Show();
            this.Hide();
        }
    }
}
