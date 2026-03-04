using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Perfume_shop.Migrations;

namespace Perfume_shop
{
    public partial class CardForm : Form
    {
        decimal originalTotal = 0;
        decimal afterdiscount = 0;
        public CardForm()
        {
            InitializeComponent();
            //When the cart changes, call my function named CartManager_CartChanged
            CartManager.CartChanged += CartManager_CartChanged;
        }

        private void CardForm_Load(object sender, EventArgs e)
        {
            RefreshCartUI();
            // fixing not seei the panel issue 
            panel5.AutoScroll = true;
            panel5.SuspendLayout();
            RefreshCartUI(); // or in RefreshCartUI call Suspend/Resume
            panel5.ResumeLayout();
        }

        private void CartManager_CartChanged(object sender, EventArgs e)
        {
            // Ensure update runs on UI thread
            if (InvokeRequired)
            {
                this.Invoke(new Action(RefreshCartUI));
            }
            else
            {
                RefreshCartUI();
            }
        }


        private void RefreshCartUI()
        {
            // Clear existing dynamic controls in panel5 (big panel holder)
            panel5.Controls.Clear();

            int y = 0;
            int itemIndex = 0;
            foreach (var item in CartManager.Items.ToList()) // ToList to avoid collection modification while iterating
            {
                var p = CreateCartItemPanel(item, itemIndex);
                p.Location = new Point(10, y);
                panel5.Controls.Add(p);
                y += p.Height + 10;
                itemIndex++;
            }
            UpdateOrderSummary();
        }



        private Panel CreateCartItemPanel(CartItem item, int index)
        {
            // Panel size — adapt to your UI
            Panel panel = new Panel
            {
                //Width = panel5.ClientSize.Width - 10,
                Width = panel5.ClientSize.Width - 20,
                Height = 105,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            //crrete the button then save it in panel 
            Button btnRemove = new Button
            {
                Text = "X",
                Name = "btnRemove_" + index,
                Size = new Size(25, 25),
                Location = new Point(panel.Width - 40, 5),
                // having same place at top right even if we chnged the form size :
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnRemove.Click += (s, e) =>
            {
                // Remove action
                CartManager.RemoveItem(item);
                // delet the pane from memory
                panel.Dispose();
            };
            // add it in panel
            panel.Controls.Add(btnRemove);




            // PictureBox1 inside the small rectangle
            PictureBox pic = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(10, 10),
                Size = new Size(80, 80),
                // Call the static method from Product class using the path stored in the item
                Image = Product.LoadImageSafe(item.Products.ImagePath)
            };
            panel.Controls.Add(pic);


            //name
            Label lblName = new Label
            {
                Text = item.Products.Name,
                Location = new Point(100, 10),
                AutoSize = false,
                Size = new Size(240, 20),
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            panel.Controls.Add(lblName);



            // Label8 - size
            Label lblSize = new Label
            {
                Text = "Size: " + (string.IsNullOrEmpty(item.Products.Size) ? "-" : item.Products.Size),
                Location = new Point(100, 34),
                AutoSize = true
            };
            panel.Controls.Add(lblSize);



            // Label10 - price
            Label lblPrice = new Label
            {
                Text = item.Products.Price.ToString("0.00") + " LYD",
                //100-54
                Location = new Point(190, 34),
                AutoSize = true
            };
            panel.Controls.Add(lblPrice);



            // NumericUpDown for quantity 
            NumericUpDown nud = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 999,
                Value = item.Quantity > 0 ? item.Quantity : 1,
                //150
                Location = new Point(panel.Width - 220, 40),
                Size = new Size(60, 24),
                Name = "nudQty_" + index,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            nud.ValueChanged += (s, e) =>
            {
                int newQty = (int)nud.Value;
                CartManager.UpdateQuantity(item, newQty);



                // Update subtotal label inside this panel
                var lblSub = panel.Controls.Find("lblSub_" + index, false).FirstOrDefault() as Label;
                if (lblSub != null)
                    lblSub.Text = (item.Products.Price * newQty).ToString("0.00") + " LYD";
            };
            panel.Controls.Add(nud);



            // Label11 - subtotal (name it lblSub_index)
            Label lblSubTotal = new Label
            {
                Name = "lblSub_" + index,
                Text = (item.Products.Price * item.Quantity).ToString("0.00") + " LYD",
                Location = new Point(panel.Width - 100, 46),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            panel.Controls.Add(lblSubTotal);

            return panel;
        }



        private void UpdateOrderSummary()
        {
            // label55 = item count (how many rectangle panels inside panel5)
            label18.Text = CartManager.TotalItems().ToString();

            // label54 = subtotal label for summary
            decimal subtotal = CartManager.Subtotal();
            label15.Text = subtotal.ToString("0.00") + " LYD";


            decimal shipping = 5; // example fixed shipping
            decimal taxes = subtotal * 0.05m; // example 5% taxes

            try
            {

                label17.Text = taxes.ToString("0.00") + " LYD";

            }
            catch { }

            decimal finalTotal = subtotal + shipping + taxes;
            label19.Text = finalTotal.ToString("0.00") + " LYD";

            //DISCOUNT NEEDS 
            originalTotal = finalTotal;
            afterdiscount = originalTotal;

            label25.Text = afterdiscount.ToString("0.00");

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }




        private void button2_Click(object sender, EventArgs e)
        {
            string enteredCode = textBox1.Text;
            // btnApply.Enabled = false;
            // Apply the discount part 
            using (var db = new dbManager())
            {
                var discount = db.Discounts
                    .FirstOrDefault(d => d.CouponName == enteredCode
                                         && d.ValidUntil >= DateTime.Now);

                if (discount == null)
                {
                    MessageBox.Show("Invalid or expired coupon.");
                    return;
                }

                decimal discountAmount = 0;


                //  APPLY LOGIC
                //if (discount.DiscountType == "Percentage")
                //{
                //    discountAmount = (originalTotal * discount.DiscountValue) / 100;
                //    label24.Text = "-" + discount.DiscountValue + "%";
                //}
                //else if (discount.DiscountType == "Fixed Amount")
                //{
                //    discountAmount = discount.DiscountValue;
                //    label24.Text = "-" + discount.DiscountValue.ToString("0.00");
                //}
                //else if (discount.DiscountType == "Free Shipping")
                //{
                //    discountAmount = 10; // example shipping cost
                //    label24.Text = "Free Shipping";
                //}
                //else if (discount.DiscountType == "Buy X Get Y")
                //{
                //    // For now keep it simple
                //    label24.Text = "Buy X Get Y Applied";
                //}
                decimal eligibleTotal = 0;

                if (!CartManager.Items.Any())
                {
                    MessageBox.Show("Cart is empty.");
                    return;
                }

                foreach (var item in CartManager.Items)
                {
                    bool isEligible = false;

                    if (discount.ApplyToAll)
                        isEligible = true;

                    else if (discount.BrandId != null &&
                             item.Products.BrandId == discount.BrandId)
                        isEligible = true;

                    else if (!string.IsNullOrEmpty(discount.Category) &&
                             item.Products.Gender == discount.Category)
                        isEligible = true;

                    if (isEligible)
                        eligibleTotal += item.Products.Price * item.Quantity;
                }

                //
                //// afterdiscount = originalTotal - discountAmount;
                //if (discount.DiscountType == "Percentage") 
                //{
                //    discountAmount = (eligibleTotal * discount.DiscountValue) / 100;
                //    label24.Text = "-" + discount.DiscountValue + "%";
                //}
                //else if (discount.DiscountType == "Fixed Amount")
                //{
                //    discountAmount = discount.DiscountValue;

                //    // Optional safety:
                //    if (discountAmount > eligibleTotal)
                //        discountAmount = eligibleTotal;

                //    label24.Text = "-" + discount.DiscountValue.ToString("0.00");
                //}
                // Use ToUpper or Equals for safety
                string type = discount.DiscountType?.Trim() ?? "";

                if (type.Equals("Percentage", StringComparison.OrdinalIgnoreCase))
                {
                    discountAmount = (eligibleTotal * discount.DiscountValue) / 100;
                    label24.Text = "-" + discount.DiscountValue + "%";
                }
                else if (type.Equals("Fixed Amount", StringComparison.OrdinalIgnoreCase))
                {
                    discountAmount = discount.DiscountValue;
                    if (discountAmount > eligibleTotal) discountAmount = eligibleTotal;
                    label24.Text = "-" + discount.DiscountValue.ToString("0.00") + " LYD";
                }
                else if (type.Equals("Free Shipping", StringComparison.OrdinalIgnoreCase))
                {
                    discountAmount = 5.00m; // This should match the 'shipping' variable in UpdateOrderSummary
                    label24.Text = "Free Shipping";
                }
                else
                {
                    // If it reaches here, the type in DB doesn't match your code
                    label24.Text = "Type: " + type + "doesnt match";
                }
                //
                afterdiscount = originalTotal - discountAmount;
                if (afterdiscount < 0)
                    afterdiscount = 0;

                label25.Text = afterdiscount.ToString("0.00");

                // ONLY ADD THE REDEMPTIONCOUNT IF THE DESCOUNT HAPPENED 
                if (discountAmount > 0)
                {
                    discount.RedemptionCount += 1;
                    db.SaveChanges();
                }

                db.SaveChanges();
            }







        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            //check if card is empty 
            if (!CartManager.Items.Any())
            {
                MessageBox.Show("Your cart is empty! Please add some products before checkout.", "Cart Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // stop here
            }

            CheckOutform checkOutform = new CheckOutform(afterdiscount);
            checkOutform.ShowDialog();
        }

        private void label29_Click(object sender, EventArgs e)
        {
            Mainform main = new Mainform();
            this.Hide();
            main.Show();

        }

        private void label28_Click(object sender, EventArgs e)
        {
            MenCategory men = new MenCategory();
            this.Hide();
            men.Show();
        }

        private void label27_Click(object sender, EventArgs e)
        {
            WomenCategory womenCategory = new WomenCategory();
            this.Hide();
            womenCategory.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Mainform main = new Mainform();
            this.Hide();
            main.Show();
        }
    }
}
