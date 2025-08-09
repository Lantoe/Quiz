using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System.IO;

namespace wrestlingApp
{
    public partial class Frmguesswho : Form
    {
        int time = 30;
        int score = 0;
        Guesswho[] hint = new Guesswho[6];
        Random rnd = new Random();
        int[] RArray = new int[6];
        int qnum = 0;
        int guesses = 0;
        SoundPlayer YES = new SoundPlayer(new MemoryStream(Properties.Resources.Yes));
        SoundPlayer No = new SoundPlayer(new MemoryStream(Properties.Resources.NO));

        public Frmguesswho()
        {
            InitializeComponent();
            CenterToScreen();
            SetupTimer();
            lb1.Visible = false;
            lb2.Visible = false;
            lb3.Visible = false;
            lb4.Visible = false;
            lb5.Visible = false;
            lb6.Visible = false;
            btnnext.Visible = false;
        }

        private void Frmguesswho_Load(object sender, EventArgs e)
        {
            randomNumber();
            setupQuestion();
            NextQuestion();
        }
        private void randomNumber()
        {

            //random number generator
            int check = 0;
            int count = 0;
            while (count < RArray.Length - 1)
            {
                check = rnd.Next(0, 6);
                if (!(RArray.Contains(check)))
                {
                    RArray[count] = check;
                    count++;
                }
            }
        }
        private void setupQuestion()
        {
            FileStream s;
            //Reading from a text file 
            if (File.Exists(@"Guesswho.txt"))
            {
                {
                    //readquestion file
                    string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Guesswho.txt");
                    Random rnd = new Random();

                    string[] any = File.ReadLines(filePath).ToArray();

                    for (int i = 0; i < hint.Length; i++)
                    {
                        string[] questionparts = any[RArray[i]].Split('~');
                        hint[i] = new Guesswho(questionparts[0], questionparts[1], questionparts[2],questionparts[3], questionparts[4], questionparts[5], questionparts[6], questionparts[7], questionparts[8]);
                    }
                    NextQuestion();
                }
            }
            else
            {
                MessageBox.Show(" File could not be found ", " No File");
                s = new FileStream(@"Guesswho.txt", FileMode.Create, FileAccess.Write);
                s.Close();
            }
        }
        private void SetupTimer()
        {
            //Start the timer
            tmtime.Interval = 1000;
            tmtime.Start();
        }
        private void NextQuestion()
        {
            //setup next question when used 
            lb1.Visible = true;
            time = 30; 
            tmtime.Start(); 
            btnguess.Enabled = true;
            lbfeed.Visible = false;
            lb1.Text = hint[RArray[qnum]].Lb1;
            lb2.Text = hint[RArray[qnum]].Lb2;
            lb3.Text = hint[RArray[qnum]].Lb3;
            lb4.Text = hint[RArray[qnum]].Lb4;
            lb5.Text = hint[RArray[qnum]].Lb5;
            lb6.Text = hint[RArray[qnum]].Lb6;
            guesses = guesses + 1;
            Console.WriteLine(guesses);
            int veryQNum = qnum + 1; 
            if(guesses == 3)
            {
                lb2.Visible = true;
            } 
            if (guesses == 4)
            {
                lb3.Visible = true;
            } 
            if(guesses == 5)
            {
                lb4.Visible = true;
            } 
            if(guesses == 6)
            {
                lb5.Visible = true;
            } 
            if(guesses == 7)
            {
                lbfeed.Text = "Incorrect, here is your final hint";
                lb6.Visible = true;
            } 
            if(guesses == 8)
            {
                btnguess.Visible = false; 
                tmtime.Stop();
            }
        }

        private void btnguess_Click(object sender, EventArgs e)
        {
            if (tbenter.Text == "")
            {
                MessageBox.Show("Please make your guess by typing in the text box");
            }
            else if (tbenter.Text.ToUpper() == hint[RArray[qnum]].Ans)
            {
                lbfeed.Text = hint[RArray[qnum]].Correct;
                lbfeed.Visible = true;
                lbfeed.BackColor = Color.Green;
                btnguess.Visible = false;
                YES.Play();
                btnnext.Visible = true;
                tmtime.Stop();
                tbenter.Enabled = false;
                //Score at each guess
                if (guesses == 2)
                {
                    score = score + 10;
                    lbscore.Text = "Score: " + score;
                }
                if (guesses == 3)
                {
                    score = score + 7;
                    lbscore.Text = "Score: " + score;
                }
                if (guesses == 4)
                {
                    score = score + 5;
                    lbscore.Text = "Score: " + score;
                }
                if (guesses == 5)
                {
                    score = score + 3;
                    lbscore.Text = "Score: " + score;
                }
                if (guesses == 6)
                {
                    score = score + 2;
                    lbscore.Text = "Score: " + score;
                }
                if (guesses == 7)
                {
                    score = score + 1;
                    lbscore.Text = "Score: " + score;
                }
                MessageBox.Show("Your score is: " + score);
                frmlogin.Player.Score = frmlogin.Player.Score + score;
            }
            else if (tbenter.Text.ToUpper() != hint[RArray[qnum]].Ans) 
            {    //Incorrect guesses
                if (guesses == 7) 
                {
                    MessageBox.Show("You have ran out of guesses");
                    lbfeed.Visible = true;
                    No.Play();
                    lbfeed.Text = hint[RArray[qnum]].Correct;
                    lbfeed.BackColor = Color.Red;
                    tbenter.Enabled = false;
                    Task.Delay(1500).Wait();
                    lbfeed.Visible = false;
                    btnguess.Enabled = false;
                    tmtime.Stop();
                    MessageBox.Show("Your score is " + score);
                    btnguess.Visible = false;
                    btnnext.Visible = true;
                }
                if ((guesses > 1) && (guesses < 7))
                {
                    btnguess.Enabled = false;
                    lbfeed.Visible = true;
                    lbfeed.Text = hint[RArray[qnum]].Incorrect;
                    lbfeed.BackColor = Color.Red;
                    tmtime.Stop();
                    No.Play();
                    Task.Delay(1500).Wait();
                    lbfeed.Visible = false;
                    tbenter.Clear();
                    NextQuestion();
                }
               
            } 
        }
        private void tmtime_Tick(object sender, EventArgs e)
        {
            time--;
            lbtime.Text = "Time: " + time; 

            if(time<1) 
            { //when timer runs out
                if (guesses == 6)
                {
                    tmtime.Stop();
                    No.Play();
                    MessageBox.Show("You have ran out of time");
                    lbfeed.Visible = true;
                    lbfeed.Text = ("Here is your final hint");
                    lbfeed.BackColor = Color.Red;
                    Task.Delay(1500).Wait();
                    lbfeed.Visible = false;
                    NextQuestion();
                }
                else if (guesses == 7)
                {
                    tmtime.Stop();
                    No.Play();
                    MessageBox.Show("You have ran out of time");
                    lbfeed.Visible = true;
                    lbfeed.Text = hint[RArray[qnum]].Correct;
                    lbfeed.BackColor = Color.Red;
                    Task.Delay(1500).Wait();
                    lbfeed.Visible = false;
                    btnguess.Enabled = false;
                    tmtime.Stop();
                    MessageBox.Show("Your score is " + score);
                    btnguess.Visible = false;
                    btnnext.Visible = true;
                }
                else
                {
                    tmtime.Stop();
                    No.Play();
                    MessageBox.Show("You have ran out of time");
                    lbfeed.Visible = true;
                    lbfeed.Text = ("Here is your next hint");
                    lbfeed.BackColor = Color.Red;
                    Task.Delay(1500).Wait();
                    lbfeed.Visible = false;
                    NextQuestion();
                }
              
            }   

        }
        private void btnnext_Click(object sender, EventArgs e)
        {
            Hide();
            new Frmselect().Show();
            frmlogin.Player.Guess = true;
        }

        private void btnhelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Type the wrestler into the text box and hit the confirm guess button \nE.G. don't write AJStyles, write AJ Styles");
        }
    }
}