using System;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Media;


namespace wrestlingApp
{
    public partial class Frmtitle : Form
    {
        int score = 0;
        int time = 80;
        Random rnd = new Random();
        string[] filecontents = File.ReadAllLines(@"Titlequestions1.txt").ToArray();
        string[] filecontents2 = File.ReadAllLines(@"Titlequestions2.txt").ToArray();
        string[] filecontents3 = File.ReadAllLines(@"Titlequestions3.txt").ToArray();
        string[] wrestlers;
        public string[] leftC;
        public string[] centerC;
        public string[] rightC;
        SoundPlayer YES = new SoundPlayer(new MemoryStream(Properties.Resources.Yes));
        SoundPlayer No = new SoundPlayer(new MemoryStream(Properties.Resources.NO));

        public Frmtitle()
        {
            InitializeComponent();
            CenterToScreen();
            SetupQuestion();
            setuptimer();
            btnnext.Visible = false;
        }
        Random rand = new Random();
        private void SetupQuestion()
        {
            ListBox[] listboxes = { lboxcenter , lboxleft, lboxright};
            //Clear the items and add the inital values 
            lboxleft.Items.Clear();
            lboxright.Items.Clear();
            lboxcenter.Items.Clear();
      
            Random hi = new Random();
            bool repeated = false;
            int count = 0;
            int random = hi.Next(0, 3);
            if (random == 0)
            {
             wrestlers = filecontents[0].Split('~') ;
             leftC = filecontents[1].Split(';');
             centerC = filecontents[2].Split('|');
             rightC = filecontents[3].Split('/');
             lb1.Text = "Intercontinental \nChampions";
             lb2.Text = "WWE \nChampions";
             lb3.Text = "Both"; 
             pb1.Image = Properties.Resources.IC_Champion;
             pb2.Image = Properties.Resources.wwe_title;
             
             pb1.BackgroundImageLayout = ImageLayout.Stretch;
             pb2.BackgroundImageLayout = ImageLayout.Stretch;
             
             
            }
            if (random == 1)
            {
              wrestlers = filecontents2[0].Split('~');
              leftC = filecontents2[1].Split(';');
              centerC = filecontents2[2].Split('|');
              rightC = filecontents2[3].Split('/');
              lb1.Text = "Royal Rumble \nWinners";
              lb2.Text = "Money In The \nBank Winners";
              lb3.Text = "Both";
              pb1.Image = Properties.Resources.rumble;
              pb2.Image = Properties.Resources.beefcase;
              pb1.BackgroundImageLayout = ImageLayout.Stretch;
              pb2.BackgroundImageLayout = ImageLayout.Stretch;
            }
            if (random == 2)
            {
             wrestlers = filecontents3[0].Split('~');
             leftC = filecontents3[1].Split(';');
             centerC = filecontents3[2].Split('|');
             rightC = filecontents3[3].Split('/');
             lb1.Text = "Fought Undertaker \nat Wrestlemania";
             lb2.Text = "Main Evented \nWrestlemania";
             lb3.Text = "Both";
             pb1.Image = Properties.Resources.steak;
             pb2.Image = Properties.Resources.wrestlemana;   
            }

            int[] randomnum = new int[wrestlers.Length];

            for (int i = 0; i < wrestlers.Length-1;)
            {
                int hi2 = hi.Next(0, wrestlers.Length);
                for (int f = 0; f < (wrestlers.Length - 1); f++)
                {
                    if (randomnum[f] == hi2)
                    {
                        repeated = true;
                    }
                }
                if (repeated == true)
                {
                    hi2 = hi.Next(0, wrestlers.Length - 1);
                    repeated = false;
                }
                else
                {
                    randomnum[i] = hi2;
                    i++;
                }
                count++;
                if (count > 100)
                {
                    break;
                }
            }
            for (int i = 0; i <12; i++)
            {
                listboxes[hi.Next(0, listboxes.Length)].Items.Add(wrestlers[randomnum[i]]);
            }
        }


        private void btnright_Click(object sender, EventArgs e)
        { 
            //check if the item is selected 
            if (lboxleft.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a wrestler", "wrestler not selected");
            }
            else
            {
                //Move from one list to the other 
                lboxcenter.Items.Add(lboxleft.SelectedItem);
                lboxleft.Items.Remove(lboxleft.SelectedItem);
            }
         }
        private void btnleft_Click(object sender, EventArgs e)
        {
            //Check if item is selected 
            if (lboxcenter.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a wrestler", "wrestler not selected");
            }
            else
            {
                //Move from one list to the other 
                lboxleft.Items.Add(lboxcenter.SelectedItem);
                lboxcenter.Items.Remove(lboxcenter.SelectedItem);
            }
        }
        private void btnsubmit_Click(object sender, EventArgs e)
        {
            //Set all labels
            Label[] labels = { leftlbl1, leftlbl2, leftlbl3, leftlbl4, leftlbl5, leftlbl6, centerlbl1, centerlbl2, centerlbl3, centerlbl4, centerlbl5, centerlbl6, rightlbl1, rightlbl2, rightlbl3, rightlbl4, rightlbl5, rightlbl6 };
            ListBox[] listboxes = { lboxcenter, lboxleft, lboxright };
            try
            {
                for (int i = 0; i < leftC.Length; i++)
                {
                    if (lboxleft.Items.Contains(leftC[i]))
                    {
                        labels[i].Text = leftC[i];
                        labels[i].ForeColor = System.Drawing.Color.Green;
                        score = score + 1;
                    }
                    else
                    {
                        for (int f = 0; f <= 2; f++)
                        {
                            if (listboxes[f].Items.Contains(leftC[i]))
                            {
                                labels[i].Text = leftC[i];
                            }
                        }
                        labels[i].ForeColor = System.Drawing.Color.Red;
                    }

                }
                for (int i = 0; i < centerC.Length; i++)
                {
                    if (lboxcenter.Items.Contains(centerC[i]))
                    {
                        labels[i + leftC.Length].Text = centerC[i];
                        labels[i + leftC.Length].ForeColor = System.Drawing.Color.Green;
                        score = score + 1;
                    }
                    else
                    {
                        for (int f = 0; f <= 2; f++)
                        {
                            if (listboxes[f].Items.Contains(centerC[i]))
                            { labels[i + leftC.Length].Text = centerC[i]; }
                        }
                        labels[i + leftC.Length].ForeColor = System.Drawing.Color.Red;
                    }
                }
                for (int i = 0; i < rightC.Length; i++)
                {
                    if (lboxright.Items.Contains(rightC[i]))
                    {
                        labels[i + leftC.Length + centerC.Length].Text = rightC[i];
                        labels[i + leftC.Length + centerC.Length].ForeColor = System.Drawing.Color.Green;
                        score = score + 1;
                    }
                    else
                    {
                        for (int f = 0; f <= 2; f++)
                        {
                            if (listboxes[f].Items.Contains(rightC[i]))
                            { labels[i + leftC.Length + centerC.Length].Text = rightC[i]; }
                        }
                        labels[i + leftC.Length + centerC.Length].ForeColor = System.Drawing.Color.Red;
                    }
                }
                if(score>=7)
                {
                    YES.Play();
                }
                else
                {
                    No.Play();
                }
                    frmlogin.Player.Score += score;
                lbscore.Text = "Score: " + score;
                btnright.Visible = false;
                btnleft.Visible = false;
                btnmoreleft.Visible = false;
                btnmoreright.Visible = false;
                btnnext.Visible = true;
                btnsubmit.Visible = false;
                tm1.Stop();

            }
            catch (Exception)
            { }
            frmlogin.Player.Title = true;
        }
        private void btnmoreright_Click(object sender, EventArgs e)
        {
            //check if the item is selected 
            if (lboxcenter.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a wrestler", "wrestler not selected");
            }
            else
            {
                //Move from one list to the other 
                lboxright.Items.Add(lboxcenter.SelectedItem);
                lboxcenter.Items.Remove(lboxcenter.SelectedItem);
            }
        }
        private void btnmoreleft_Click(object sender, EventArgs e)
        {
            //check if the item is selected 
            if (lboxright.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a wrestler", "wrestler not selected");
            }
            else
            {
                //Move from one list to the other 
                lboxcenter.Items.Add(lboxright.SelectedItem);
                lboxright.Items.Remove(lboxright.SelectedItem);
            }
        }
        private void btnnext_Click(object sender, EventArgs e)
        {
            Hide();
            new Frmselect().Show();
        }

        private void setuptimer()
        {
            tm1.Interval = 1000;
            tm1.Start();
        }
        private void tm1_Tick(object sender, EventArgs e)
        {
            //Timer
            time--;
            lbtime.Text = "Time: " + time;
            if (time < 1)
            {
                score = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(score) / 2)); btnsubmit.Enabled = false;
                btnsubmit_Click(tm1, e); tm1.Stop();
                MessageBox.Show("You have ran out of time without submitting.");
                MessageBox.Show("You have been detucted points for running out of time.");
                No.Play();
               
            }
        }

        private void btnhelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Use the arrows to put the correct wrestler into his box. " +
                            "Make sure to use the correct arrow connected");
        }

        private void Frmtitle_Shown(object sender, EventArgs e)
        {
         Label[] labelsd = { leftlbl1, leftlbl2, leftlbl3, leftlbl4, leftlbl5, leftlbl6, 
         centerlbl1, centerlbl2, centerlbl3, centerlbl4, centerlbl5, centerlbl6,
         rightlbl1, rightlbl2, rightlbl3, rightlbl4, rightlbl5, rightlbl6 };
         for (int i = 0; i < labelsd.Length; i++) { labelsd[i].Text = null; }
        }
    }
}


