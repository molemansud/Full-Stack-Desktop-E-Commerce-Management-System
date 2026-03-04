using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Perfume_shop
{
    public partial class AdminForm : Form
    {
        // this is the variable thats gonna store the image path 
        private string selectedImagePath;
        private int selectedProductId;

        public AdminForm()
        {
            InitializeComponent();
            InvantoryPanel.Visible = false;
            ShippingPanle.Visible = false;
            DiscountsPanel.Visible = false;
            // OrderPanel.Visible = true;
            AnalyticsPanel.Visible = false;
            UserPanel.Visible = false;

            OrdersPanel.Visible = false;



        }

        private void LoadProducts()
        {
            using (var db = new dbManager())
            {
                var products = db.Products
                    .Include(p => p.Brand) // so we can show brand name
                    .ToList();

                dataGridView1.DataSource = products;
                //the show image part .
                dataGridView1.Columns["ImagePath"].Visible = false;
                DataGridViewImageColumn imgColumn = new DataGridViewImageColumn();
                imgColumn.Name = "ImagePreview";
                imgColumn.HeaderText = "Image";

                dataGridView1.Columns.Add(imgColumn);

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    string path = row.Cells["ImagePath"].Value?.ToString();

                    if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    {
                        using (var temp = Image.FromFile(path))
                        {
                            row.Cells["ImagePreview"].Value = new Bitmap(temp);
                        }
                    }
                }


            }
        }

        private void LoadBrands()
        {
            using (var db = new dbManager())
            {
                var brands = db.Brands.ToList();

                BrandComboBox.DataSource = brands.ToList();
                BrandComboBox.DisplayMember = "Name";
                BrandComboBox.ValueMember = "Id";

                comboBox2.DataSource = brands.ToList();
                comboBox2.DisplayMember = "Name";
                comboBox2.ValueMember = "Id";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            UserPanel.Visible = true;
            InvantoryPanel.Visible = false;
            ShippingPanle.Visible = false;
            DiscountsPanel.Visible = false;
            OrdersPanel.Visible = false;
            AnalyticsPanel.Visible = false;
            // show the users 
            LoadUsers();
            //COLOR CHNAGING 
            InventoryButton.BackColor = Color.LightGray;
            ShippingButton.BackColor = Color.LightGray;
            DiscountsButton.BackColor = Color.LightGray;
            OrdersButton.BackColor = Color.LightGray;
            AnalyticsButton.BackColor = Color.LightGray;
            UsersButton.BackColor = Color.Silver;
        }
        private void LoadUsers()
        {
            using (var db = new dbManager())
            {
                var users = db.Accounts
                    .Select(u => new
                    {
                        u.Id,
                        u.FirstName,
                        u.LastName,
                        u.Email,
                        u.Role,
                        u.CreatedAt
                    })
                    .ToList();

                UserTable.DataSource = users;

                label92.Text = users.Count.ToString(); // total users
            }
        }


        private void button5_Click(object sender, EventArgs e)
        {
            AnalyticsPanel.Visible = true;
            InvantoryPanel.Visible = false;
            ShippingPanle.Visible = false;
            DiscountsPanel.Visible = false;
            OrdersPanel.Visible = false;
            UserPanel.Visible = false;
            LoadTopBestSellers();
            LoadLowStock();
            LoadTotalRevenue();
            LoadTopCategory();
            LoadTopSellers();
            //LOAD TOTAL ORDERS 
            using (var db = new dbManager())
            {
                int totalOrders = db.Orders.Count();
                label58.Text = totalOrders.ToString();
            }
            // female and male products number 
            using (var db = new dbManager())
            {
                int femaleCount = db.Products
                    .Count(p => p.Gender.ToLower() == "female");

                int maleCount = db.Products
                    .Count(p => p.Gender.ToLower() == "male");

                label68.Text = femaleCount.ToString(); // Female
                label67.Text = maleCount.ToString();   // Male
            }
            //COLOR CHNAGING 
            InventoryButton.BackColor = Color.LightGray;
            ShippingButton.BackColor = Color.LightGray;
            DiscountsButton.BackColor = Color.LightGray;
            OrdersButton.BackColor = Color.LightGray;
            AnalyticsButton.BackColor = Color.Silver;
            UsersButton.BackColor = Color.LightGray;


        }
        private void LoadTopSellers()
        {
            using (var db = new dbManager())
            {
                var topProducts = db.Products
                    .OrderByDescending(p => p.SalesCount)
                    .Take(5)
                    .Select(p => new
                    {
                        p.Name,
                        p.SalesCount,
                        p.Price,
                        p.StockQuantity
                    })
                    .ToList();

                dataGridView5.DataSource = topProducts;
            }
        }
        private void LoadTopCategory()
        {
            using (var db = new dbManager())
            {
                var categorySales = db.Orderitems
                    .Join(db.Products,
                          oi => oi.ProductId,
                          p => p.Id,
                          (oi, p) => new { p.Gender, oi.Quantity })
                    .GroupBy(x => x.Gender)
                    .Select(g => new
                    {
                        Gender = g.Key,
                        TotalSold = g.Sum(x => x.Quantity)
                    })
                    .OrderByDescending(g => g.TotalSold)
                    .FirstOrDefault();

                label59.Text = categorySales?.Gender ?? "N/A";
            }
        }
        private void LoadTotalRevenue()
        {
            using (var db = new dbManager())
            {
                decimal totalRevenue = db.Orders
                    .Sum(o => (decimal?)o.FinalAmount) ?? 0;

                label57.Text = totalRevenue.ToString("0.00") + " LYD";
            }
        }
        public void LoadLowStock()
        {
            using (var db = new dbManager())
            {
                var lowStockProducts = db.Products
                    .Where(p => p.StockQuantity < 3)
                    .ToList();

                listView2.Items.Clear();

                foreach (var product in lowStockProducts)
                {
                    ListViewItem item = new ListViewItem(product.Name);
                    item.SubItems.Add(product.StockQuantity.ToString());
                    item.SubItems.Add(product.Price.ToString("0.00"));

                    listView2.Items.Add(item);
                }
            }
        }
        private void LoadTopBestSellers()
        {
            using (var db = new dbManager())
            {
                var topProducts = db.Products
                    .OrderByDescending(p => p.SalesCount)
                    .Take(5)
                    .Select(p => new
                    {
                        p.Name,
                        p.SalesCount,
                        p.Price
                    })
                    .ToList();
                dataGridView5.DataSource = topProducts;
            }
        }
        private void InventoryButton_Click(object sender, EventArgs e)
        {
            InvantoryPanel.Visible = true;
            ShippingPanle.Visible = false;
            DiscountsPanel.Visible = false;
            OrdersPanel.Visible = false;
            AnalyticsPanel.Visible = false;
            UserPanel.Visible = false;

            InventoryButton.BackColor = Color.Silver;
            ShippingButton.BackColor = Color.LightGray;
            DiscountsButton.BackColor = Color.LightGray;
            OrdersButton.BackColor = Color.LightGray;
            AnalyticsButton.BackColor = Color.LightGray;
            UsersButton.BackColor = Color.LightGray;
            // this load the combo box with brands from db 
            LoadBrands();
            // load the product to datagridview 
            LoadProducts();
        }

        // This is add product button 
        private void button1_Click(object sender, EventArgs e)
        {
            string inputBrand = BrandComboBox.Text;

            using (var db = new dbManager())
            {
                // Validate price safely
                if (!decimal.TryParse(txtPerfumePrice.Text, out decimal price))
                {
                    MessageBox.Show("Please enter a valid price");
                    return;
                }

                // Check if brand exists
                var brand = db.Brands.FirstOrDefault(b => b.Name == inputBrand);

                // If brand does NOT exist → create it
                if (brand == null && !string.IsNullOrWhiteSpace(inputBrand))
                {
                    brand = new Brand { Name = inputBrand };
                    db.Brands.Add(brand);
                    db.SaveChanges();

                    // Reload combobox list
                    LoadBrands();
                }

                // If still null → admin didn't type anything
                if (brand == null)
                {
                    MessageBox.Show("Please enter or select a brand");
                    return;
                }

                // Gender selection
                string gender = "";
                if (formale.Checked)
                    gender = "Male";
                else if (forfemale.Checked)
                    gender = "Female";
                else if (forboth.Checked)
                    gender = "Both";

                int stock;
                try
                {
                    stock = int.Parse(textBox10.Text);
                }
                catch
                {
                    MessageBox.Show("Invalid stock number ");
                    return;
                }
                if (textPerfumeSize.Text == "")
                {
                    textPerfumeSize.Text = "Standard";
                }
                var existingProduct = db.Products.FirstOrDefault(p => p.Name == txtPerfumeName.Text);
                if (existingProduct == null)
                {
                    // Create product
                    var newProduct = new Product
                    {
                        Name = txtPerfumeName.Text,
                        Price = price,
                        Size = textPerfumeSize.Text,
                        Description = txtPerfumeDescription.Text,
                        BrandId = brand.Id,   // ✅ THIS is the correct fix
                        Gender = gender,
                        ImagePath = selectedImagePath, // assuming you stored upload path
                        SalesCount = 0,
                        StockQuantity = stock

                    };
                    // make sure the admin uploaded a picture 
                    if (string.IsNullOrEmpty(selectedImagePath))
                    {
                        MessageBox.Show("Please upload an image");
                        return;
                    }

                    db.Products.Add(newProduct);
                    db.SaveChanges();

                    MessageBox.Show("Product added successfully ✨");
                    LoadProducts();
                    cleartextbox();
                }
                else
                {
                    //update the existing one 
                    existingProduct.Price = price;
                    existingProduct.Size = textPerfumeSize.Text;
                    existingProduct.Description = txtPerfumeDescription.Text;
                    existingProduct.BrandId = brand.Id;
                    existingProduct.Gender = gender;
                    existingProduct.ImagePath = selectedImagePath;

                    MessageBox.Show("Product updated successfully! ✨");
                }

            }
            pictureBoxPerfume.Image = pictureBoxPerfume.Image = Properties.Resources.Galeria_Vector_ícone_PNG___Album__Background__Base_Imagem_PNG_e_Vetor_Para_Download_Gratuito1;

        }

        private void cleartextbox()
        {
            txtPerfumeName.Text = "";
            txtPerfumePrice.Text = "";
            txtPerfumeDescription.Text = "";
            textPerfumeSize.Text = "";
            formale.Checked = false; forfemale.Checked = false; forboth.Checked = false;
            BrandComboBox.SelectedIndex = 0;
            pictureBoxPerfume.Image = null;
            selectedProductId = 0;
        }
        private void UploadImageButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string originalPath = dialog.FileName;

                // Create Images folder inside program directory
                string folder = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                // Get image file name
                string fileName = Path.GetFileName(originalPath);

                // New safe path
                string newPath = Path.Combine(folder, fileName);

                // Copy image into app folder
                File.Copy(originalPath, newPath, true);

                // Store path for later saving in database
                selectedImagePath = newPath;

                // Show preview safely without locking the file
                using (var temp = Image.FromFile(newPath))
                {
                    pictureBoxPerfume.Image = new Bitmap(temp);
                }
            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];

            txtPerfumeName.Text = row.Cells["Name"].Value.ToString();
            txtPerfumePrice.Text = row.Cells["Price"].Value.ToString();
            textPerfumeSize.Text = row.Cells["Size"].Value.ToString();
            txtPerfumeDescription.Text = row.Cells["Description"].Value.ToString();

            selectedImagePath = row.Cells["ImagePath"].Value.ToString();

            if (File.Exists(selectedImagePath))
                pictureBoxPerfume.Image = Image.FromFile(selectedImagePath);
            selectedProductId = (int)row.Cells["Id"].Value;

        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (selectedProductId == 0)
            {
                MessageBox.Show("Please select a product first");
                return;
            }

            var confirm = MessageBox.Show(
                "Are you sure you want to delete this perfume?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                using (var db = new dbManager())
                {
                    var product = db.Products.Find(selectedProductId);

                    if (product != null)
                    {
                        // Dispose the image first if it's displayed
                        if (pictureBoxPerfume.Image != null)
                        {
                            pictureBoxPerfume.Image.Dispose();
                            pictureBoxPerfume.Image = null; // important
                        }

                        // Delete image file (optional but professional)
                        if (File.Exists(product.ImagePath))
                            File.Delete(product.ImagePath);

                        db.Products.Remove(product);
                        db.SaveChanges();
                    }
                }


                MessageBox.Show("Perfume deleted");

                LoadProducts();
                cleartextbox();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void ShippingButton_Click(object sender, EventArgs e)
        {
            ShippingPanle.Visible = true;
            InvantoryPanel.Visible = false;
            DiscountsPanel.Visible = false;
            OrdersPanel.Visible = false;
            AnalyticsPanel.Visible = false;
            UserPanel.Visible = false;
            // CHNAGING COLOR 
            InventoryButton.BackColor = Color.LightGray;
            ShippingButton.BackColor = Color.Silver;
            DiscountsButton.BackColor = Color.LightGray;
            OrdersButton.BackColor = Color.LightGray;
            AnalyticsButton.BackColor = Color.LightGray;
            UsersButton.BackColor = Color.LightGray;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void DiscountsButton_Click(object sender, EventArgs e)
        {
            DiscountsPanel.Visible = true;
            InvantoryPanel.Visible = false;
            ShippingPanle.Visible = false;

            OrdersPanel.Visible = false;
            AnalyticsPanel.Visible = false;
            UserPanel.Visible = false;
            //load the descounts 
            LoadActivePromos();
            LoadMostUsedDiscounts();
            using (var db = new dbManager())
            {
                int totalRedemption = db.Discounts.Sum(d => d.RedemptionCount);
                label37.Text = totalRedemption.ToString();
                decimal avgValue = db.Discounts.Any() ? db.Discounts.Average
                    (d => d.DiscountValue) : 0;
                label38.Text = avgValue.ToString("0.00");

            }
            // make my brand como loads brands from db 
            LoadBrands();
            //COLOR CHNAGING 
            InventoryButton.BackColor = Color.LightGray;
            ShippingButton.BackColor = Color.LightGray;
            DiscountsButton.BackColor = Color.Silver;
            OrdersButton.BackColor = Color.LightGray;
            AnalyticsButton.BackColor = Color.LightGray;
            UsersButton.BackColor = Color.LightGray;

        }

        private void LoadMostUsedDiscounts()
        {
            using (var db = new dbManager())
            {
                var topDiscounts = db.Discounts
                    .OrderByDescending(d => d.RedemptionCount)
                    .ToList();

                listView1.Items.Clear();

                foreach (var d in topDiscounts)
                {
                    var item = new ListViewItem(d.CouponName);
                    item.SubItems.Add(d.RedemptionCount.ToString());
                    listView1.Items.Add(item);
                }
            }
        }


        private void OrdersButton_Click(object sender, EventArgs e)
        {
            //  OrderPanel.Visible = true;
            OrdersPanel.Visible = true;
            InvantoryPanel.Visible = false;
            ShippingPanle.Visible = false;
            DiscountsPanel.Visible = false;
            AnalyticsPanel.Visible = false;
            UserPanel.Visible = false;
            // load inf
            LoadOrders();
            using (var db = new dbManager())
            {
                // Total orders (all time)
                int totalOrders = db.Orders.Count();
                label81.Text = totalOrders.ToString();

                // Orders in last 30 days
                DateTime lastMonth = DateTime.Now.AddMonths(-1);

                int lastMonthOrders = db.Orders
                    .Count(o => o.OrderDate >= lastMonth);

                label85.Text = lastMonthOrders.ToString();
            }
            //LOAD THE COMBOBOX 
            comboSearchType.Items.Add("Order ID");
            comboSearchType.Items.Add("Customer ID");
            comboSearchType.Items.Add("Status");
            comboSearchType.Items.Add("Phone");

            comboSearchType.SelectedIndex = 0;

            LoadOrders();
            // LoadOrderStatistics();
            // COLOR CHANGING 
            InventoryButton.BackColor = Color.LightGray;
            ShippingButton.BackColor = Color.LightGray;
            DiscountsButton.BackColor = Color.LightGray;
            OrdersButton.BackColor = Color.Silver;
            AnalyticsButton.BackColor = Color.LightGray;
            UsersButton.BackColor = Color.LightGray;
        }

        public void LoadOrders()
        {
            using (var db = new dbManager())
            {
                var orders = db.Orders
                    .Select(o => new
                    {
                        o.Id,
                        CustomerId = o.AccountId,
                        o.OrderDate,
                        o.FinalAmount,
                        o.Status
                    })
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();

                dataGridView7.DataSource = orders;

                // total orders label
                label81.Text = orders.Count.ToString();

                // last month orders
                DateTime lastMonth = DateTime.Now.AddMonths(-1);

                int lastMonthCount = orders
                    .Count(o => o.OrderDate >= lastMonth);

                label85.Text = lastMonthCount.ToString();
            }
        }
        private void label52_Click(object sender, EventArgs e)
        {

        }

        private void label61_Click(object sender, EventArgs e)
        {

        }

        private void label63_Click(object sender, EventArgs e)
        {

        }

        private void panel19_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel19_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            using (var db = new dbManager())
            {
                var query = db.Accounts.AsQueryable();

                // Search by Id
                if (!string.IsNullOrWhiteSpace(textBox7.Text))
                {
                    if (int.TryParse(textBox7.Text, out int userId))
                    {
                        query = query.Where(u => u.Id == userId);
                    }
                }

                // Search by First Name
                if (!string.IsNullOrWhiteSpace(textBox8.Text))
                {
                    query = query.Where(u => u.FirstName.Contains(textBox8.Text));
                }

                // Search by Last Name
                if (!string.IsNullOrWhiteSpace(textBox9.Text))
                {
                    query = query.Where(u => u.LastName.Contains(textBox9.Text));
                }

                var result = query
                    .Select(u => new
                    {
                        u.Id,
                        u.FirstName,
                        u.LastName,
                        u.Email,
                        u.Role,
                        u.CreatedAt
                    })
                    .ToList();

                UserTable.DataSource = result;
                label92.Text = result.Count.ToString();
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (UserTable.CurrentRow == null)
            {
                MessageBox.Show("Please select a user.");
                return;
            }

            int userId = Convert.ToInt32(UserTable.CurrentRow.Cells["Id"].Value);

            //CHECK IF ITS THE ADMIN ITSELF 
            if (UserSession.CurrentUser != null &&
                userId == UserSession.CurrentUser.Id)
            {
                MessageBox.Show("You cannot delete your own account.");
                return;
            }
            var confirm = MessageBox.Show(
                "Are you sure you want to delete this user?",
                "Confirm Delete",
                MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {


                using (var db = new dbManager())
                {
                    var user = db.Accounts.FirstOrDefault(u => u.Id == userId);

                    if (user != null)
                    {
                        db.Accounts.Remove(user);
                        db.SaveChanges();
                    }
                }

                LoadUsers(); // refresh table
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (var db = new dbManager())
            {
                var discount = new Discount
                {
                    CouponName = textBox4.Text,
                    DiscountType = comboBox4.SelectedItem.ToString(),
                    DiscountValue = numericUpDown1.Value,
                    ValidUntil = dateTimePicker1.Value,
                    ApplyToAll = radioAll.Checked
                };

                if (radioBrand.Checked)
                {
                    if (comboBox2.SelectedIndex == -1)
                    {
                        MessageBox.Show("Please choose a brand.");
                        return;
                    }

                    discount.BrandId = (int)comboBox2.SelectedValue;
                }

                if (radioCategory.Checked)
                {

                    try { discount.Category = comboBox3.SelectedItem.ToString(); }
                    catch { MessageBox.Show("choose the Category  "); return; }
                }

                db.Discounts.Add(discount);
                db.SaveChanges();
            }

            MessageBox.Show("Discount generated successfully.");
            LoadActivePromos();
        }


        private void LoadActivePromos()
        {
            using (var db = new dbManager())
            {
                var active = db.Discounts.ToList();

                dataGridView3.DataSource = active;
            }
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            using (var db = new dbManager())
            {
                var discount = db.Discounts
                    .FirstOrDefault(d => d.CouponName == textBox5.Text);

                if (discount != null)
                {
                    db.Discounts.Remove(discount);
                    db.SaveChanges();
                    MessageBox.Show("Deleted successfully.");
                }
            }

            LoadActivePromos();

        }

        private void dataGridView7_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int orderId = Convert.ToInt32(dataGridView7.Rows[e.RowIndex].Cells["Id"].Value);

            LoadOrderDetails(orderId);
        }

        private void LoadOrderDetails(int orderId)
        {
            using (var db = new dbManager())
            {
                var items = db.Orderitems
                    .Where(i => i.OrderId == orderId)
                    .Select(i => new
                    {
                        i.ProductName,
                        i.UnitPrice,
                        i.Quantity,
                        i.Size,
                        Total = i.UnitPrice * i.Quantity
                    })
                    .ToList();

                dataGridView8.DataSource = items;
                var order = db.Orders.FirstOrDefault(o => o.Id == orderId);

                if (order != null)
                {
                    labelAddress.Text = order.ShippingAddress;
                    labelPhone.Text = order.PhoneNumber;
                }
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            // 1️⃣ Make sure a row is selected
            if (dataGridView7.CurrentRow == null)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            // 2️⃣ Get Order ID from selected row
            int orderId = Convert.ToInt32(
                dataGridView7.CurrentRow.Cells["Id"].Value);

            using (var db = new dbManager())
            {
                var order = db.Orders.FirstOrDefault(o => o.Id == orderId);

                if (order == null)
                {
                    MessageBox.Show("Order not found.");
                    return;
                }

                // 3️⃣ Update status
                order.Status = "Shipped";

                db.SaveChanges();
            }

            MessageBox.Show("Order marked as Shipped.");

            // 4️⃣ Refresh grid
            LoadOrders();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            // 1️⃣ Make sure a row is selected
            if (dataGridView7.CurrentRow == null)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            // 2️⃣ Get Order ID from selected row
            int orderId = Convert.ToInt32(
                dataGridView7.CurrentRow.Cells["Id"].Value);

            using (var db = new dbManager())
            {
                var order = db.Orders.FirstOrDefault(o => o.Id == orderId);

                if (order == null)
                {
                    MessageBox.Show("Order not found.");
                    return;
                }

                // 3️⃣ Update status
                order.Status = "Cancelled";

                db.SaveChanges();
            }
            MessageBox.Show("Order cancelled ");

            // 4️⃣ Refresh grid
            LoadOrders();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string searchValue = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchValue))
            {
                LoadOrders();
                return;
            }

            using (var db = new dbManager())
            {
                var query = db.Orders.AsQueryable();

                string selectedType = comboSearchType.SelectedItem.ToString();

                if (selectedType == "Order ID")
                {
                    if (int.TryParse(searchValue, out int orderId))
                    {
                        query = query.Where(o => o.Id == orderId);
                    }
                    else
                    {
                        MessageBox.Show("Enter valid Order ID.");
                        return;
                    }
                }
                else if (selectedType == "Customer ID")
                {
                    if (int.TryParse(searchValue, out int customerId))
                    {
                        query = query.Where(o => o.AccountId == customerId);
                    }
                    else
                    {
                        MessageBox.Show("Enter valid Customer ID.");
                        return;
                    }
                }
                else if (selectedType == "Status")
                {
                    query = query.Where(o =>
                        o.Status.ToLower() == searchValue.ToLower());
                }
                else if (selectedType == "Phone")
                {
                    query = query.Where(o =>
                        o.PhoneNumber.Contains(searchValue));
                }

                var result = query
                    .Select(o => new
                    {
                        o.Id,
                        o.AccountId,
                        o.OrderDate,
                        o.FinalAmount,
                        o.Status
                    })
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();

                dataGridView7.DataSource = result;
            }
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {

        }

        private void InvantoryPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }


}

