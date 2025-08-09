using System;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Media;
using System.Drawing;
using System.Threading.Tasks;


namespace wrestlingApp
{
    public partial class Frmmusic : Form
    {
        SoundPlayer _soundPlayer = new SoundPlayer();
        SoundPlayer YES = new SoundPlayer(new MemoryStream(Properties.Resources.Yes));
        SoundPlayer No = new SoundPlayer(new MemoryStream(Properties.Resources.NO));
        Musicclass[] songs = new Musicclass[16];
        int score = 0;
        int[] RArray = new int[16];
        int time = 31;
        Random rnd = new Random();
        int correct = 0;
        int qNum = 0;
        string[] filePaths;
     


        public Frmmusic()
        {
            InitializeComponent();
            CenterToScreen();
            lbscore.Text = "Score: ";
            SetupTimer();
            LoadFilePaths();
        }
        private void Frmmusic_Shown(object sender, EventArgs e)
        {
            randomNumber();
            SetupQuestion();
            NextQuestion();
            btnnext.Visible = false;
        }

        private void SetupQuestion()
        {
            FileStream s;
            //Reading from a text file  
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Themequests.txt");
            if (File.Exists(filePath))
            {
                string[] option = File.ReadLines(filePath).ToArray();
                Random rnd = new Random();
                string[] themes = File.ReadLines(filePath).ToArray();

                for (int i = 0; i < songs.Length; i++)
                {
                    string[] questionparts = themes[RArray[i]].Split('~');
                    songs[i] = new Musicclass(questionparts[0], questionparts[1], questionparts[2],Convert.ToInt32(questionparts[3]), questionparts[4],questionparts[5], questionparts[6] );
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
        //Set timer
        private void SetupTimer()
        {
            tm1.Interval = 1000;
            tm1.Start();
        }


        private void randomNumber()
        {
            //random number with no repitiion 
            int check = 0;
            int count = 0;
            while (count < RArray.Length -1)
            {
                check = rnd.Next(0, 16);
                if (!(RArray.Contains(check)))
                {
                    RArray[count] = check;
                    count++;
                }
            }
        }
        private void LoadFilePaths()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string filePath = Path.Combine(baseDirectory, "filePaths.txt");
          

            if (File.Exists(filePath))
            {
                filePaths = File.ReadAllLines(filePath).Select(p => Path.Combine(baseDirectory, p.Trim())).ToArray();
            }
        }

        private void btnplay_Click_1(object sender, EventArgs e)
        {
           // Play the song for the current question
          _soundPlayer.Play();
        }
        private void NextQuestion()
        {
            // Setup next question
            if (qNum < RArray.Length)
            {
                time = 31;
                Rb1.Checked = false;
                Rb2.Checked = false;
                Rb3.Checked = false;
                tm1.Start();
                Rb1.Text = songs[RArray[qNum]].Radiob1;
                Rb2.Text = songs[RArray[qNum]].Radiob2;
                Rb3.Text = songs[RArray[qNum]].Radiob3;
                lbans.Visible = false;

                // Set the sound location for the current question
                _soundPlayer.SoundLocation = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, songs[RArray[qNum]].Themesong);
                _soundPlayer.Load();

                int veryQNum = qNum + 1;
            }
            else
            {
                MessageBox.Show("No more questions.");
            }
        }

        private void tm1_Tick(object sender, EventArgs e)
        {
            time--;
            lbtime.Text = "Time: " + time;
            if (time < 1)
            {
                //when the time has run out stop the timer and output an apropriate message 
                tm1.Stop();
                MessageBox.Show("You have ran out of time.");
                _soundPlayer.Stop();
                No.Play();
                lbans.Visible = true;
                lbans.Text = songs[RArray[qNum]].Feedincorrect;
                lbans.BackColor = Color.Red;
                Task.Delay(2000).Wait();
                lbans.Visible = false;
                NextQuestion();
                if (qNum < 9)
                {
                    qNum++;
                    tm1.Start();
                    NextQuestion(); 
                } 
                else
                {
                    tm1.Stop();
                    Rb1.Enabled = false;
                    Rb2.Enabled = false;
                    Rb3.Enabled = false;
                    btncheck.Enabled = false;
                    btnplay.Enabled = false;

                }
            } 
        }
        private void IncreaseScore()
        {
            frmlogin.Player.IncreaseScore();
            score++;
            lbscore.Text = "Score: " + score;
        }
        
        private void btncheck_Click(object sender, EventArgs e)
        {
            {
                //No answer selected
                if (Rb1.Checked == false && Rb2.Checked == false && Rb3.Checked == false)
                {
                    MessageBox.Show("Please select an answer.");
                }
                else
                {//Correct answer
                    if (Rb1.Checked == true)
                    {
                        correct = 0;
                    }
                    else if (Rb2.Checked == true)
                    {
                        correct = 1;
                    }
                    else if (Rb3.Checked == true)
                    {
                        correct = 2;
                    }
                    if (correct == songs[RArray[qNum]].Answer)
                    {
                        IncreaseScore();
                        YES.Play();
                        lbscore.Text = "Score: " + score;
                        lbans.BackColor = Color.Green;
                        lbans.Text = songs[RArray[qNum]].Feedcorrect;
                    }
                    else
                    //Incorrect
                    {
                        No.Play();
                        lbans.Text = songs[RArray[qNum]].Feedincorrect;
                        lbscore.Text = "Score: " + score;
                        lbans.BackColor = Color.Red;
                    }
                    lbans.Visible = true;
                    tm1.Stop();
                    Task.Delay(2000).Wait();
                    time = 31;
                    lbans.BackColor = Color.Transparent;
                    _soundPlayer.Stop(); 
                    if (qNum < 9)
                    {
                        qNum++;
                        NextQuestion();
                    }

                    else
                    {
                        MessageBox.Show("Good job your score is " + score);
                        btncheck.Enabled = false;
                        Rb1.Enabled = false;
                        Rb2.Enabled = false;
                        Rb3.Enabled = false;
                        btnplay.Visible = false;
                        btncheck.Visible = false;
                        tm1.Stop();
                        lbans.Visible = false;
                        btnnext.Visible = true;

                    }
                }
            }
        }

        private void btnnext_Click(object sender, EventArgs e)
        {
            Hide();
            new Frmselect().Show();
            frmlogin.Player.Music = true;
        }

        private void btnhelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Click on the play button and listen to the music played.\nClick the correct wrestler that matches the themesong.\nMak sure your volume is on! ");
        }
    }
}
