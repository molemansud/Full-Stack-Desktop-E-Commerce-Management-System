using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using BCrypt.Net;
using System.Security.Policy;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using Microsoft.EntityFrameworkCore.Migrations;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth;


namespace Perfume_shop
{
    public partial class loginForm : Form
    {
        //// height increase animation 
        private System.Windows.Forms.Timer timer;
        private int targetHeight;

        // back timer  hight increas Animation  for panel 3
        private System.Windows.Forms.Timer timer2;



        public loginForm()
        {
            InitializeComponent();

            //for height increasing animation 
            panel2.Height = 0;        // Start hidden (collapsed)
            panel2.Visible = true;    // Keep it visible to animate height
            panel4.Visible = false;
            panel5.Visible = false;

            targetHeight = 420;       // Set desired height for the panel popup

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 10;      // Animation speed
            timer.Tick += Timer_Tick;

            timer2 = new System.Windows.Forms.Timer();
            timer2.Interval = 10;
            timer2.Tick += Backtimer_Tick;

            if (panel4.Visible ==true || panel5.Visible==true)
            {
                pictureBox16 .Visible =true;
            }
            else
            {
                pictureBox16 .Visible =false;
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {

            if (panel2.Height < targetHeight)
            {
                panel2.Height += 5;  // Increase height gradually
            }
            else
            {
                timer.Stop();
            }
        }


        private void Backtimer_Tick(object sender, EventArgs e)
        {
            panel3.Visible = true;
            if (panel3.Height < targetHeight)
            {
                panel3.Height += 5;
            }
            else
            {
                timer2.Stop();

            }

            panel2.Visible = false;
            panel2.Height = 0;
        }

        public bool IsLoggedIn
        {
            get
            {
                // check if the login info is correct
                return txtLoginemail.Text == "username" && txtLoginpassword.Text == "password";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //back button 
            //for height animation 
            timer.Start();

            // Initially set panelLogin.Visible = false;  and hide the behind items 
            panel3.Height = 0;
            panel3.Visible = false;
            panel2.Visible = true;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        { label7.ForeColor = Color.Gray;
            label7.Enabled = false;
            Mainform form2 = new Mainform();
            form2.Show();
            this.Hide();
            // MARK THAT ITS A GUEST 
            UserSession.CurrentUser = null;
            UserSession.IsGuest = true;
           

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string inputEmail = txtLoginemail.Text;
            string inputPassword = txtLoginpassword.Text;

            using (var db = new dbManager())
            {
                // Step 1: Get account from database
                var account = db.Accounts.FirstOrDefault(a => a.Email == inputEmail);

                if (account == null)
                {
                    MessageBox.Show("Account not found!");
                    return;
                }

                // Step 2: Verify password
                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(inputPassword, account.PasswordHash);

                if (!isPasswordValid)
                {
                    MessageBox.Show("Incorrect password!");
                    return;
                }

                // Step 3: Check if email is verified
                if (!account.IsEmailVerified)
                {
                    MessageBox.Show("Please verify your email first!");

                    // Show verification panel
                    panel5.Visible = true;
                    panel5.Tag = txtLoginemail.Text;

                    // Optional: prefill email in verification panel
                    // txtVerifyEmail.Text = account.Email;

                    // Generate new verification code and resend
                    string newCode = Guid.NewGuid().ToString("N").Substring(0, 6);
                    account.EmailVerificationCode = newCode;
                    db.SaveChanges();

                    Account.SendVerificationEmail(account.Email, newCode);

                    return;
                }

                // Step 4: Email is verified, check role
                if (account.Role == "Admin")
                {
                    AdminForm form = new AdminForm();
                    form.Show();
                }
                else
                {
                    //MARK AS ITS A USER 
                    UserSession.CurrentUser = account;
                    UserSession.IsGuest = false;

                    Mainform form2 = new Mainform();
                    form2.Show();
                }

                // Optional: hide the login form
                this.Hide();
            }

        }

        private void label7_Click(object sender, EventArgs e)
        {
            label7.ForeColor = Color.Gray;
            label7.Enabled = false;
            Mainform form2 = new Mainform();
            form2.Show();
            this.Hide();
            // MARK THAT ITS A GUEST
            UserSession.CurrentUser = null;
            UserSession.IsGuest = true;
            

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            timer2.Start();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            panel2.Visible = false;
            panel3.Visible = false;
            pictureBox1.Visible = false;
            panel4.Visible = true;
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // show the sending message 

            txtSending.Visible = true;
            // cant join if email is invalid
            if (txtEmailError.Text != "ok" || txtWrongPhone.Text != "ok" || txtShortpassword.Text != "ok" || txtFirstname.Text == "" || txtLastname.Text == "")
            {
                MessageBox.Show("Please enter all the information required ");
                return;
            }
            string hash;
            if (txtPassword.Text == txtCPassword.Text)
            {
                // HASH PASSWORD USING BCRYPT 
                hash = BCrypt.Net.BCrypt.HashPassword(txtPassword.Text);
            }
            else
            {
                MessageBox.Show(" password doesn't match  ");
                return;
            }

            using (var db = new dbManager())
            {
                //crete a random verification 
                string verificationCode = Guid.NewGuid().ToString("N").Substring(0, 6);
                //CRETING AN OBJECT FROM ACCOUNT (ROW IN TABLE)
                Account acc = new Account
                {
                    FirstName = txtFirstname.Text,
                    LastName = txtLastname.Text,
                    Email = txtEmail.Text,
                    PhoneNumber = txtPhone.Text,
                    PasswordHash = hash,
                    EmailVerificationCode = verificationCode
                };
                //CHECK IF EMAIL EXIST IN DB 
                bool exists = db.Accounts.Any(a => a.Email == txtEmail.Text);

                if (exists)
                {
                    txtEmailError.Text = "Email already exists";
                    return;
                }

                //check the email ()
                if (Account.SendVerificationEmail(acc.Email, verificationCode))
                {
                    db.Accounts.Add(acc);
                    db.SaveChanges();
                    panel4.Visible = false;
                    panel5.Visible = true;
                    panel3.Visible = false;
                    panel2.Visible = false;
                    panel5.Tag = txtEmail.Text;
                }


            }



        }

        //helper function to generate a code 
        private string GenerateVerificationCode(int length = 6)
        {
            Random random = new Random();
            string code = "";
            for (int i = 0; i < length; i++)
            {
                code += random.Next(0, 10); // numeric code 0–9
            }
            return code;
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            if (Account.IsValidEmail(txtEmail.Text))
            {
                txtEmailError.Visible = true;
                txtEmailError.Text = "ok";
                txtEmailError.ForeColor = Color.Green;
            }
            else
            {
                txtEmailError.Visible = true;
                txtEmailError.Text = "Email is invalid";
                txtEmailError.ForeColor = Color.Red;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            using (var db = new dbManager())
            {

                ////maybe the user enter verification form by login not sign up so we have (txtLoginEmal and txtEmail) so we used the tag to 
                ///save info 
                // Get email from panel5.Tag
                string email = panel5.Tag?.ToString();
                if (string.IsNullOrEmpty(email))
                {
                    MessageBox.Show("Email not found!");
                    return;
                }

                // Get account from DB
                var account = db.Accounts.FirstOrDefault(a => a.Email == email);

                if (account != null && account.EmailVerificationCode == txtCode.Text.Trim())
                {
                    account.IsEmailVerified = true;
                    account.EmailVerificationCode = null;
                    db.SaveChanges();

                    MessageBox.Show("Email verified!");

                    // Open the correct form
                    if (account.Role == "Admin")
                        new AdminForm().Show();
                    else
                    {
                        new Mainform().Show();
                        UserSession.CurrentUser = account;
                        UserSession.IsGuest = false;

                    }


                    this.Hide(); // hide the login/signup form
                }
                else
                {
                    MessageBox.Show("Invalid verification code ");
                }


            }

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            pictureBox7.Visible = false;
            txtLoginpassword.PasswordChar = '\0';
            pictureBox6.Visible = true;
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            pictureBox6.Visible = false;
            pictureBox7.Visible = true;
            txtLoginpassword.PasswordChar = '*';
        }

        private void label20_Click(object sender, EventArgs e)
        {
            txtSending.Text = "Resending...";
            using (var db = new dbManager())
            {   // Step 1: Get the email from the panel tag
                string email = panel5.Tag?.ToString();
                if (string.IsNullOrEmpty(email))
                {
                    MessageBox.Show("Email not found!");
                    return;
                }

                // Step 2: Find the account in the database
                var account = db.Accounts.FirstOrDefault(a => a.Email == email);
                if (account == null)
                {
                    MessageBox.Show("Account not found!");
                    return;
                }

                // Step 3: Generate a new verification code
                string newCode = GenerateVerificationCode(); // you can create a small helper function

                // Step 4: Update the DB
                account.EmailVerificationCode = newCode;
                db.SaveChanges();

                // Step 5: Send the email
                try
                {
                    Account.SendVerificationEmail(email, newCode);
                    MessageBox.Show("A new verification code has been sent to your email!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to send email: {ex.Message}");
                }
            }

            txtSending.Text = "Code Sent!";

        }

        private void loginForm_Load(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void txtSending_Click(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            if (txtPhone.Text.Length < 8)
            {
                txtWrongPhone.Visible = true;
                txtWrongPhone.Text = "invalid number";
                txtWrongPhone.ForeColor = Color.Red;
            }
            else
            {
                txtWrongPhone.Visible = true;
                txtWrongPhone.Text = "ok";
                txtWrongPhone.ForeColor = Color.Green;
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            if (txtPassword.Text.Length < 8)
            {
                txtShortpassword.Visible = true;
                txtShortpassword.Text = "Password must be more than 8 Characters";
                txtShortpassword.ForeColor = Color.Red;
            }
            else
            {
                txtShortpassword.Visible = true;
                txtShortpassword.Text = "ok";
                txtShortpassword.ForeColor = Color.Green;
            }
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            pictureBox12.Visible = false;
            pictureBox11.Visible = true;
            txtCPassword.PasswordChar = '*';
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            pictureBox11.Visible = false;
            txtCPassword.PasswordChar = '\0';
            pictureBox12.Visible = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private async void button4_Click_1(object sender, EventArgs e)
        {
            //try
            //{
            //    // 1️ Set up Google OAuth client
            //    var clientId = "457069251643-t3j086e5jg4a5grs3r3v2nsihdqcq9ih.apps.googleusercontent.com"; // replace with your Client ID

            //    var secrets = new Google.Apis.Auth.OAuth2.ClientSecrets
            //    {
            //        ClientId = clientId,
            //        ClientSecret = "" // leave empty for desktop apps
            //    };

            //    var flow = new Google.Apis.Auth.OAuth2.Flows.GoogleAuthorizationCodeFlow(
            //        new Google.Apis.Auth.OAuth2.Flows.GoogleAuthorizationCodeFlow.Initializer
            //        {
            //            ClientSecrets = secrets,
            //            Scopes = new[] { "email", "profile" }
            //        }
            //    );

            //    var codeReceiver = new Google.Apis.Auth.OAuth2.LocalServerCodeReceiver();

            //    // 2️ Authorize user
            //    var credential = await new Google.Apis.Auth.OAuth2.AuthorizationCodeInstalledApp(flow, codeReceiver)
            //                                .AuthorizeAsync("user", CancellationToken.None);

            //    // 3️ Get user info from token
            //    var payload = await Google.Apis.Auth.GoogleJsonWebSignature.ValidateAsync(credential.Token.IdToken);

            //    string googleId = payload.Subject;
            //    string email = payload.Email;
            //    string firstName = payload.GivenName;
            //    string lastName = payload.FamilyName;

            //    // 4️ Check DB for existing account
            //    using (var db = new dbManager()) {
            //        var account = db.Accounts.FirstOrDefault(a => a.GoogleId == googleId);

            //        if (account == null)
            //        {
            //            // New Google user → create account
            //            account = new Account
            //            {
            //                GoogleId = googleId,
            //                IsGoogleAccount = true,
            //                Email = email,
            //                FirstName = firstName,
            //                LastName = lastName,
            //                IsEmailVerified = true,
            //                Role = "User",
            //                CreatedAt = DateTime.Now
            //            };

            //            db.Accounts.Add(account);
            //            db.SaveChanges();
            //        }

            //        // 5️ Open correct form based on role
            //        if (account.Role == "Admin")
            //            new AdminForm().Show();
            //        else
            //            new Mainform().Show();

            //        this.Hide(); // hide login/signup form
            //    } }
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Google login failed: " + ex.Message);
            //}

            MessageBox.Show("Google login will be available soon.");
            // Not necessary to maintain a modern thing in the C# form when turned out to web version we can added the Google login  
        }

        private void button6_Click(object sender, EventArgs e)
        {
            new AdminForm().Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            panel4.Visible = false;
            panel2.Visible = true;
            panel3.Visible = false;
            pictureBox1.Visible = true;
            panel5.Visible = false;

            if (panel4.Visible == true || panel5.Visible == true)
            {
                pictureBox16.Visible = true;
            }
            else
            {
                pictureBox16.Visible = false;
            }
        }
    }
    }



