using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace wrestlingApp
{
    public partial class frmlogin : Form
    {
        //Set default player
        public static Player Player = new Player("PlaceHolder", 16);
        ValidatePlayer NP = new ValidatePlayer();
        Player player = new Player("John",16);
        bool select = false;
        public frmlogin()
        {
            InitializeComponent();
            CenterToScreen();
            btnnext.Visible = false;
            lbname.Visible = false;
            pbcesaro.Visible = false;
            tbpass.Visible = false;
            cbage.Visible = false;
            btnlogin.Visible = false;
            lbpass.Visible = false;
            lbage.Visible = false;
            btnreveal.Visible = false;
       
        }
        //Validate account
        private bool ValidateLogin(string username, string password, string age)
        {
            string filePath = "usera.txt";

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    string[] data = line.Split('~');
                    if (data.Length == 3) 
                    {
                        string storedUsername = data[0];
                        string storedPassword = data[1];
                        string storedAge = data[2];

                        if (username == storedUsername && password == storedPassword && age == storedAge)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
        //Validate login
        private void btnlogin_Click_1(object sender, EventArgs e)
        {
            string username = tbname.Text;
            string password = tbpass.Text;
            string age = cbage.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(age))
            {
                MessageBox.Show("Please enter username, password, and age.");
                return;
            }

            if (ValidateLogin(username, password, age))
            {
                Player.Username = username;
                Player.Age = Convert.ToInt32(age);
                MessageBox.Show("Login successful!");
                lbname.Text = "Welcome back to my quiz\n" + username;
                lbname.Visible = true;
                PlLogin.Visible = false;
                btnregister.Visible = false;
                btnnext.Visible = true;
                lbreg.Visible = false;
                lbenter.Visible = false;
                pbcesaro.Location = new Point(221, 146);
                pbcesaro.Visible = true;
            }
            else
            {
                MessageBox.Show("Invalid username, password, or age.");
            }
        }
        private void btnregister_Click(object sender, EventArgs e)
        {
            Hide();
            new Frmstart().Show();
        }

        private void btnnext_Click(object sender, EventArgs e)
        {
         
            Hide();
            new Frmselect().Show();
        }

        private void tbname_TextChanged(object sender, EventArgs e)
        {
            tbpass.Visible = true;
            lbpass.Visible = false;
            btnreveal.Visible = true;
        }

        private void cbage_TextChanged(object sender, EventArgs e)
        {
            btnlogin.Visible = true; 
        }

        private void tbpass_TextChanged(object sender, EventArgs e)
        {
            cbage.Visible = true;
            lbage.Visible = true;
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
    }
}

  