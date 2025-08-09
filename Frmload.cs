using System;
using System.Windows.Forms;

namespace wrestlingApp
{
    public partial class Frmload : Form
    {
        double waveOffset = 0.00;
        public Frmload()
        {
            //setup UI components, center screen and start timer
            InitializeComponent();
            CenterToScreen();
            tmload.Start();
            tmlogo.Start();
            btnstart.Visible = false;
            pbcrack.Visible = false;
            tmlogo.Interval = 1;
        }

        private void tmload_Tick(object sender, EventArgs e)
        {
            //Increase bar value by 5 
            Pgload.Increment(2);

            //Update label to balue of bar 
            lbload.Text = "Loading " + Pgload.Value + "%";

            if (Pgload.Value == 60)
            {
                Pgload.Increment(40);
                lbload.Text = "Loading " + Pgload.Value + "%";
            }


            //if value is greater or equal to 100, stop timer and go to login screen 
            if (Pgload.Value >= Pgload.Maximum)
            {
                tmload.Stop();
                btnstart.Visible = true;
                pbcrack.Visible = true;
            }

        }

        private void btnstart_Click(object sender, EventArgs e)
        {
            Hide();
            new frmlogin().Show();
        }
        int c = 0;
        private void tmlogo_Tick(object sender, EventArgs e)
        {
            c++;

            waveOffset = (waveOffset + 5) % 360;
            int newY = (int)
             (Math.Sin(waveOffset * Math.PI / 180) * 10);
            pblogo.Location = new System.Drawing.Point(pblogo.Location.X, 30 + newY);
        }

        private void pblogo_Click(object sender, EventArgs e)
        {
            //Hide();
            //new Frmselect().Show();
        }
    }
}
