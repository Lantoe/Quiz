using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Media;
using System.Threading.Tasks;

namespace wrestlingApp
{
    public partial class Frmmatch : Form
    {
        public int time = 100;
        public int ans = 0;
        int score = 0;
        match[] drag = new match[8];
        Random rnd = new Random();
        int[] RArray = new int[8];
        int qnum = 0;
        int anum = 0;
        string[] Matches;
        SoundPlayer YES = new SoundPlayer(new MemoryStream(Properties.Resources.Yes));
        SoundPlayer No = new SoundPlayer(new MemoryStream(Properties.Resources.NO));
        public Frmmatch()
        {
            InitializeComponent();
            CenterToScreen();
            AllowDropping();
            SetupTimer();
            randomNumber();
       
        }
        private void SetupQuestion()
        {
            FileStream s;
            //Reading from a text file  
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DragDropquiz.txt");
            if (File.Exists(filePath))
            {               
                Random rnd = new Random();
                string[] droppy = File.ReadAllLines(filePath).ToArray();

                for (int i = 0; i < droppy.Length; i++)
                {
                    string[] questionparts = droppy[RArray[i]].Split('~');
                    drag[i] = new match(questionparts[0], questionparts[1], questionparts[2], questionparts[3], questionparts[4], questionparts[5], questionparts[6], questionparts[7], questionparts[8]);
                }
                NextQuestion();
            }
            else
            {
                MessageBox.Show(" File could not be found ", " No File");
                s = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                s.Close();
            }
        }
        private void randomNumber()
        {
            //random number generator
            int check = 0;
            int count = 0;
            while (count < RArray.Length - 1)
            {
                check = rnd.Next(0, 8);
                if (!(RArray.Contains(check)))
                {
                    RArray[count] = check;
                    count++;
                }
            }
        }
        private void SetupTimer()
        {
            tm1.Interval = 1000;
            tm1.Start();
        }
        //Allow drag and drop
        private void AllowDropping()
        {
            Pb4.AllowDrop = true;
        }
        private void IncreaseScore()
        {
            frmlogin.Player.IncreaseScore();
            score++;
            lbscore.Text = "Score: " + score;
        }
        private void LoadFilePaths()
        {
            {
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string filePath = Path.Combine(baseDirectory, "Matchimages.txt");
                if (File.Exists(filePath))
                {
                    Matches = File.ReadAllLines(filePath).Select(p => Path.Combine(baseDirectory, p.Trim())).ToArray();
                }
                else
                {
                    MessageBox.Show("File paths not found.");
                }
            }
        } 
        private void NextQuestion()
        {
            //setup next question when used 
            if (qnum < 8)
            {
                lbqnum.Text = "Question " + anum + "/8";
                lbques.Text = drag[RArray[qnum]].Ques;
                Pb1.ImageLocation = drag[RArray[qnum]].Pbox1;
                Pb2.ImageLocation = drag[RArray[qnum]].Pbox2;
                Pb3.ImageLocation = drag[RArray[qnum]].Pbox3;
                Pb4.ImageLocation = drag[RArray[qnum]].Pbox4;
                Pb1.Enabled = true;
                Pb2.Enabled = true;
                Pb3.Enabled = true;
                anum++;

            }
            else
            {
                btnhelp.Visible = false;
                lbqnum.Visible = false;
                tm1.Stop();
                MessageBox.Show("Your score is: " + score);
                Pb4.Visible = false;
                btnnext.Visible = true;
                lbques.Visible = false;
                Pb1.Visible = false;
                Pb2.Visible = false;
                Pb3.Visible = false;
            }
        }
        private async void Pb4DragDrop(object sender, DragEventArgs e)
        {
            //Correct
            if (e.Data.GetData(typeof(string)).ToString() == drag[RArray[qnum]].Ans)
            {
                Pb4.ImageLocation = drag[RArray[qnum]].Shownanswer;       
                lbques.Text = drag[RArray[qnum]].Feedright;
                Pb1.Enabled = false;
                Pb2.Enabled = false;
                Pb3.Enabled = false;
                lbques.BackColor = Color.Green;
                YES.Play();
                IncreaseScore();
                await Task.Delay(2000);
                lbques.BackColor = Color.Transparent;
            }
            else
            {
                //Incorrect
                No.Play();
                lbques.Text = drag[RArray[qnum]].Feedwrong;
                lbques.BackColor = Color.Red;
                Pb4.ImageLocation = drag[RArray[qnum]].Shownanswer;
                Pb1.Enabled = false;
                Pb2.Enabled = false;
                Pb3.Enabled = false;
                await Task.Delay(2000);
                lbques.BackColor = Color.Transparent;
            }
            if (qnum < RArray.Length)
            {
                qnum++;
                NextQuestion();
            }
        }
        private void Frmmatch_Load(object sender, EventArgs e)
        {
            btnnext.Visible = false;
            LoadFilePaths();
            SetupQuestion();
            NextQuestion();
        }
        private void AllowDragDropCopy(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }
        private void ImageGrabbed(object sender, MouseEventArgs e)
        {
            //Grabbing pictureboxes
            PictureBox selectedPictureBox = (PictureBox)sender;
            selectedPictureBox.DoDragDrop(selectedPictureBox.Name.ToString(), DragDropEffects.Copy);
        }
        private void btnnext_Click(object sender, EventArgs e)
        {
            Hide();
            new Frmselect().Show();
            frmlogin.Player.Match = true;
        }
        private void tm1_Tick(object sender, EventArgs e)
        {
            time--;
            lbtime.Text = "Time: " + time;

            if (time < 1)
                //when time runs out
            {
                tm1.Stop();
                MessageBox.Show("You have ran out of time");
                lbques.Text = drag[RArray[qnum]].Feedwrong; 
                Pb4.ImageLocation = drag[RArray[qnum]].Shownanswer;
                lbques.BackColor = Color.Red; 
                Task.Delay(2000).Wait();
                lbques.Visible = false;
                Pb4.Visible = false;
                btnnext.Visible = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Guess by dragging the wrestler to the image.");
        }
    }
}