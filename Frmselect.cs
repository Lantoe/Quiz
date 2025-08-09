using System;
using System.Net.Mail;
using System.Windows.Forms;
using wrestlingApp.Properties;
using System.Drawing;

namespace wrestlingApp
{
    public partial class Frmselect : Form
    { 
        public Frmselect()
        {
            InitializeComponent();
            CenterToScreen();
            btntitle.Enabled = true;
            btnchoice.Enabled = true;
            lbscore.Text = "Total Score: " + frmlogin.Player.Score;
            btnrumble.Visible = false ;
            label4.Visible = false;
            btnrumble.Location = new Point(256, 133);
            label4.Location = new Point(287, 88);
        }

        private void btntitle_Click(object sender, EventArgs e)
        { 
            frmlogin.Player.Title = true;
            Hide();
            new Frmtitle().Show();
        }

        private void btnmusic_Click(object sender, EventArgs e)
        {
            frmlogin.Player.Music = true;
            Hide();
            new Frmmusic().Show();
        }

        private void btnchoice_Click(object sender, EventArgs e)
        {
            frmlogin.Player.Choice = true;
            Hide();
            new Frmchoice().Show();
           
        }
 

        private void Frmselect_Load(object sender, EventArgs e)
        {
            //Player cant return if they completed game
            if (frmlogin.Player.Title == true) 
            { btntitle.Enabled = false; btntitle.BackgroundImage = Resources.Complete; }
            if (frmlogin.Player.Choice == true) 
            { btnchoice.Enabled = false; btnchoice.BackgroundImage = Resources.Complete; } 
            if (frmlogin.Player.Music == true) 
            { btnmusic.Enabled = false; btnmusic.BackgroundImage = Resources.Complete; }
            if (frmlogin.Player.Match == true) 
            { btnmatch.Enabled = false; btnmatch.BackgroundImage = Resources.Complete; }
            if (frmlogin.Player.Guess == true) 
            { btnguesswho.Enabled = false; btnguesswho.BackgroundImage = Resources.Complete; }
         
            if(frmlogin.Player.Title == true && frmlogin.Player.Choice == true && frmlogin.Player.Music == true && frmlogin.Player.Match == true && frmlogin.Player.Guess == true)
            {
                label2.Visible = false;
                label3.Visible = false;
                label5.Visible = false;
                label6.Visible = false;
                label7.Visible = false;
                btnmatch.Visible = false;
                btnguesswho.Visible = false;
                btnmusic.Visible = false;
                btnchoice.Visible = false;
                btntitle.Visible = false;
                btnrumble.Visible = true;
                label4.Visible = true;
            }
        }

        private void btnmatch_Click(object sender, EventArgs e)
        {
            frmlogin.Player.Match = true;
            Hide();
            new Frmmatch().Show();
        }

        private void btnguesswho_Click(object sender, EventArgs e)
        {
            frmlogin.Player.Guess = true;
            Hide();
            new Frmguesswho().Show();
        }

        private void btnrumble_Click(object sender, EventArgs e)
        {
            frmlogin.Player.Rumble = true;
            Hide();
            new Frmrumble().Show();
        }
    }
}
