using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Perfume_shop.UserControls;

namespace Perfume_shop
{
    public partial class MenCategory : Form
    {
        public MenCategory()
        {
            InitializeComponent();
        }

        private void MenCategory_Load(object sender, EventArgs e)
        {
            LoadProducts();
            if (!UserSession.IsLoggedIn)
            {
                pictureBox10.Visible = true;
            }
            pictureBox10.Visible = false;
        }
        //TO LOAD PRODUCTS FROM DB 
        private void LoadProducts()
        {
            using (var db = new dbManager())
            {
                var products = db.Products
                    .Where(p => p.Gender == "Male")
                    .ToList();

                PanelProducts.Controls.Clear();

                foreach (var product in products)
                {
                    var card = new ProductCard(product);
                    PanelProducts.Controls.Add(card);
                }
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Mainform mainform = new Mainform();
            mainform.ShowDialog();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            CardForm card = new CardForm();
            this.Hide();
            card.Show();
        }

        private void label11_Click(object sender, EventArgs e)
        {
            WomenCategory womenCategory = new WomenCategory();
            womenCategory.Show();
            this.Hide();
        }

        private void label12_Click(object sender, EventArgs e)
        {
            Mainform mainform = new Mainform();
            mainform.ShowDialog();
            this.Hide();
        }
    }
}
