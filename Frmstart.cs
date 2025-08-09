using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace wrestlingApp
{
    public partial class Frmstart : Form
    {
        
        FileStream a;
        StreamWriter b;
        string filename = @"usera.txt";

        public Frmstart()
        {
            InitializeComponent();
            CenterToScreen();

            
           

            // Register the event handler for password textbox
            tbpass.TextChanged += tbpass_TextChanged;

            // Hide other controls
            cbage.Visible = false;
            lbname.Visible = false;
            btnnext.Visible = false;
            btnconfirm.Visible = false;
            tbpass.Visible = false;
            btnreveal.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            PbShame.Visible = false;
            pgstrength.Visible = false;
            label5.Visible = false;
            btnstrength.Visible = false;
            pgstrength.Location = new Point(581, 175);
            PbShame.Location = new Point(314, 159);
        }


        // go to next form
        private void btnnext_Click(object sender, EventArgs e)
        {
            Hide();
            new frmlogin().Show();
        }
        // Enter name 
        private void btnconfirm_Click(object sender, EventArgs e)
        {
            //Make sure data is entered
            if (tbname.Text == string.Empty)
            {
                MessageBox.Show("Please enter username");
            } 
      
            else if (tbname.Text != null)
            {
                try
                {
                    if (!File.Exists(filename))
                    {
                        a = new FileStream(filename, FileMode.Create, FileAccess.Write); a.Close(); MessageBox.Show("new file creation");
                    }
                    else
                    {
                        a = new FileStream(filename, FileMode.Append, FileAccess.Write);
                    }
                    
                    b = new StreamWriter(a); b.WriteLine(tbname.Text + "~" + tbpass.Text + "~" + cbage.Text);
                    b.Close(); a.Close();
                    MessageBox.Show("User successfully added");
                    string UserName = tbname.Text;
                    string password = tbpass.Text;
                    string age = cbage.Text;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "error");
                }
                panel1.Visible = false;
                btnnext.Visible = true;
                lbname.Visible = true;
                lbenter.Visible = false;
                label1.Visible = false;
                btnlogin.Visible = false;
                string name = tbname.Text;
                PbShame.Visible = true;
                label5.Visible = false;
                btnstrength.Visible = false;
                pgstrength.Visible = false;
                lbname.Text = "Welcome to my quiz \n" + name + "!";
            }
        }

        private void cbage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbage != null)
            {
                btnconfirm.Visible = true;
            }
        }

        private void tbname_TextChanged(object sender, EventArgs e)
        {
            if (tbname != null)
            {
                tbpass.Visible = true;
                btnreveal.Visible = true;
                label3.Visible = true;
                pgstrength.Visible = true;
                label5.Visible = true;
                btnstrength.Visible = true;
            }
        }

        private void tbpass_TextChanged(object sender, EventArgs e)
        {
            cbage.Visible = true;
            label4.Visible = true;
            UpdateProgressBar(tbpass.Text);
        }



            private int CalculatePasswordStrength(string password)
            //Password strength check
        {
            int strength = 0;

            if (password.Length >= 8) strength += 25;
            if (password.Any(char.IsUpper) && password.Any(char.IsLower)) strength += 25;
            if (password.Any(char.IsDigit)) strength += 25;
            if (password.Any(ch => "!£$%^&*()-_=+[]{];:'@#~,./?><|".Contains(ch))) strength += 25;
            return strength;
        }

        private void UpdateProgressBar(string password)
        {
            int strength = CalculatePasswordStrength(password);
            pgstrength.Value = strength;

            // Change the progress bar color based on strength
            if (pgstrength.Value <= 40)
            {
                pgstrength.ForeColor = Color.Red; // Weak
            }
            else if (pgstrength.Value <= 50)
            {
                pgstrength.ForeColor = Color.Orange; // Medium
            }
            else if (pgstrength.Value <= 75)
            {
                pgstrength.ForeColor = Color.Yellow; // Medium
            }
            else
            {
                pgstrength.ForeColor = Color.Green; // Strong
            }
        }


        bool toggele = true;
        private void btnreveal_Click(object sender, EventArgs e)
        {

            if (toggele == true)
            {
                tbpass.UseSystemPasswordChar = false;
                toggele = false;
            }
            else
            {
                tbpass.UseSystemPasswordChar = true;
                toggele = true;
            }

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            Hide();
            new frmlogin().Show();
        }

        private void btnstrength_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Password Strength is calculated using 4 variabels\n 1. The password is longer than 8 characters.\n 2. The password contains upper and lower case characters.\n 3. The password contains a number.\n 4. The password contains a special character.\n");
        }
    }
}
