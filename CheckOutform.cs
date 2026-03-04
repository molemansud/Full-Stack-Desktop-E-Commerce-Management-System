using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Perfume_shop
{
    public partial class CheckOutform : Form
    {
        public decimal total;
        public CheckOutform(decimal afterdiscount)
        {
            InitializeComponent();
            label4.Text = afterdiscount.ToString("0.00");
            total = afterdiscount;
            txtCode.Text = UserSession.CurrentUser.PhoneNumber;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

            //Updat the sales count 
            using (var db = new dbManager())
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        foreach (var cartItem in CartManager.Items)
                        {
                            var productInDb = db.Products
                                .FirstOrDefault(p => p.Id == cartItem.Products.Id);

                            if (productInDb != null)
                                productInDb.SalesCount += cartItem.Quantity;
                           
                                productInDb.StockQuantity -= cartItem.Quantity;
                           
                            //HERE MIGHT NEED THE NOTI IN CASE A PRODUCT ENDED 
                        }

                        db.SaveChanges();
                        MessageBox.Show("Thank you for your Order !");
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        MessageBox.Show("Something went wrong.");
                        return;
                    }
                }
            }


            string address = textBox1.Text.Trim();
            string phone = txtCode.Text.Trim();

            if (string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Enter address and phone.");
                return;
            }

            try
            {
                using (var db = new dbManager())
                {
                    var order = new Order
                    {
                        AccountId = UserSession.CurrentUser.Id,
                        OrderDate = DateTime.Now,

                        FinalAmount = total,
                        TotalAmount = total, // or store subtotal separately if you want
                        DiscountAmount = 0, // optional if you want later

                        Status = "Pending",

                        ShippingAddress = address,
                        PhoneNumber = UserSession.CurrentUser.PhoneNumber,

                        Items = new List<OrderItem>()
                    };

                    foreach (var cartItem in CartManager.Items)
                    {
                        order.Items.Add(new OrderItem
                        {
                            ProductId = cartItem.Products.Id,
                            ProductName = cartItem.Products.Name,
                            UnitPrice = cartItem.Products.Price,
                            Quantity = cartItem.Quantity,
                            Size = cartItem.SelectedSize
                        });
                    }

                    db.Orders.Add(order);
                    db.SaveChanges();

                    //// update sales count
                    //foreach (var cartItem in CartManager.Items)
                    //{
                    //    var product = db.Products.FirstOrDefault(p => p.Id == cartItem.Products.Id);
                    //    if (product != null)
                    //        product.SalesCount += cartItem.Quantity;
                    //}

                    // db.SaveChanges();

                    CartManager.Clear();

                    MessageBox.Show("Order placed successfully!");

                    this.Close();
                    //May need to clear the items ????
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }




        private void CheckOutform_Load(object sender, EventArgs e)
        {


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
