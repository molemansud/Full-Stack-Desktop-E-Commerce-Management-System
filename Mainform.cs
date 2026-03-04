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
    public partial class Mainform : Form
    {
        public Mainform()
        {
            InitializeComponent();
        }

        private void Mainform_Load(object sender, EventArgs e)
        {
            LoadProducts();
            if (!UserSession.IsLoggedIn)
            {
                pictureBox10.Visible = true;
            }
            pictureBox10.Visible = false;
        }


        //best sellers pannel loading 
        private void LoadProducts()
        {
            using (var db = new dbManager())
            {
                // take highest 4 sales products
                var products = db.Products
      .Where(p => p.SalesCount > 0)
      .OrderByDescending(p => p.SalesCount)
      .Take(4)
      .ToList();


                BestSellersPanel.Controls.Clear();

                if (products.Any())
                {
                    foreach (var product in products)
                    {
                        BestSalesCard card = new BestSalesCard(product);
                        BestSellersPanel.Controls.Add(card);
                    }
                }
                else
                {
                    Label noData = new Label();
                    noData.Text = "No best sellers yet";
                    noData.AutoSize = true;

                    BestSellersPanel.Controls.Add(noData);
                }
            }
        }
        private void label9_Click(object sender, EventArgs e)
        {
            new Mainform().Show();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            this.Hide();
            new MenCategory().Show();

        }

        private void label11_Click(object sender, EventArgs e)
        {
            this.Hide();
            new WomenCategory().Show();
        }

        private void label12_Click(object sender, EventArgs e)
        {
            this.AutoScrollPosition = new Point(0, label2.Top);

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            this.Hide();
            new CardForm().Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
             this.Hide();
            new WomenCategory().Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            new MenCategory().Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new AdminForm().Show();
        }

        private void BestSellersPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.AutoScrollPosition = new Point(0, pictureBox4.Top);
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            this.Hide();
            loginForm login = new loginForm();
            login.Show();
        }
    }
}
