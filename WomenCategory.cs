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
    public partial class WomenCategory : Form
    {
        public WomenCategory()
        {
            InitializeComponent();
        }

        private void WomenCategory_Load(object sender, EventArgs e)
        {
            LoadProducts();
            if (!UserSession.IsLoggedIn)
            {
                pictureBox10.Visible = true;
            }
            pictureBox10.Visible = false;
        }
        private void LoadProducts()
        {
            using (var db = new dbManager())
            {
                var products = db.Products
                    .Where(p => p.Gender == "Female")
                    .ToList();

                PanelProducts.Controls.Clear();

                foreach (var product in products)
                {
                    var card = new ProductCard(product);
                    PanelProducts.Controls.Add(card);
                }
            }
        }

        private void PanelProducts_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
            this.Hide();
            MenCategory men = new MenCategory();
            men.Show();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            this.Hide();
            Mainform main = new Mainform();
            main.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Mainform main = new Mainform();
            main.Show();

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            CardForm  card =new CardForm();
            this.Hide();
            card.Show();
        }
    }
}
