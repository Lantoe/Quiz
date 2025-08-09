using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace wrestlingApp
{
    public partial class Frmchoice : Form
    {
        //set variables
        private int time = 90;
        int score = 0;
        choice[] multiple = new choice[25];
        Random rnd = new Random();
        int[] RArray = new int[25];
        int qNum = 0;
        int correct = 0;
        SoundPlayer end = new SoundPlayer(Properties.Resources.converted_audio);
        SoundPlayer YES = new SoundPlayer(new MemoryStream(Properties.Resources.Yes));
        SoundPlayer No = new SoundPlayer(new MemoryStream(Properties.Resources.NO));
  
        int anum = 0;



        public Frmchoice()
        {   
            InitializeComponent();
            CenterToScreen();
            IncreaseQuestionnum();
            lbscore.Text = "Score: 0";
            SetupTimer();
            btnnext.Visible = false;
            Pbtick.Visible = false;
            Pbcross.Visible = false;

        }
        private void Frmchoice_Shown(object sender, EventArgs e)
        {
            randomNumber();
            setUpQuestion();
            NextQuestion();
        }
        private void setUpQuestion()
        {
            FileStream s;
            //Reading from a text file 
            if (File.Exists(@"questionschoice.txt"))
            {
                //readquestion file
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "questionschoice.txt");
                Random rnd = new Random();
                string[] any = File.ReadLines(filePath).ToArray();

                for (int i = 0; i < multiple.Length; i++)
                {
                    string[] questionparts = any[RArray[i]].Split('~');
                    multiple[i] = new choice(
                    questionparts[0], questionparts[1], questionparts[2],questionparts[3], questionparts[4],Convert.ToInt32(questionparts[5]), questionparts[6], questionparts[7]);
                }
                NextQuestion();
            }
            else
            {
                MessageBox.Show(" File could not be found ", " No File");
                s = new FileStream(@"questionschoice.txt", FileMode.Create, FileAccess.Write);
                s.Close();
            }
        }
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
            while (count < RArray.Length - 1)
            {
                check = rnd.Next(0, 25);
                if (!(RArray.Contains(check)))
                {
                    RArray[count] = check;
                    count++;
                }
            }
        }
        private void NextQuestion()
        {
            //setup next question when used
            Rb1.Checked = false;
            Rb2.Checked = false;
            Rb3.Checked = false;
            Rb4.Checked = false;
            lbques.Text = multiple[RArray[qNum]].QuestionText.ToString();
            Rb1.Text = multiple[RArray[qNum]].answerone;
            Rb2.Text = multiple[RArray[qNum]].answertwo;
            Rb3.Text = multiple[RArray[qNum]].answerthree;
            Rb4.Text = multiple[RArray[qNum]].answerfour;
            lbans.Visible = false;
            int veryQNum = qNum + 1;
        
        }
        private void tm1_Tick(object sender, EventArgs e)
        {
            time--;
            lbtime.Text = "Time: " + time;
            if (time == 10)
            {
                end.Play();
            }
            if (time < 1)
            {
                //when the time has run out stop the timer and output an apropriate message 
                tm1.Stop();
                MessageBox.Show("You have ran out of time.");
                MessageBox.Show("Your score is: " + score);
                btncheck.Enabled = false;
                Rb1.Enabled = false;
                Rb2.Enabled = false;
                Rb3.Enabled = false;
                Rb4.Enabled = false;
                tm1.Stop();
                btnnext.Visible = true;
                btnnext.Enabled = true;
                btnhelp.Enabled = false;
                lbans.Visible = false;
            }
        }
        private void IncreaseScore()
        {
            frmlogin.Player.IncreaseScore();
            score++;
            lbscore.Text = "Score: " + frmlogin.Player.Score;
            lbscore.Text = "Score: " + score;
        } 
        private void IncreaseQuestionnum()
        {
            anum++;
            lbqnum.Text = "Question " + anum + "/10";
        }

        private void btncheck_Click(object sender, EventArgs e)
        {
            {     //check for an answer
                if (Rb1.Checked == false && Rb2.Checked == false && Rb3.Checked == false && Rb4.Checked == false)
                {
                    MessageBox.Show("Please select an answer.");
                }
                else
                {   //check for correct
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
                    else if (Rb4.Checked == true)
                    {
                        correct = 3;
                    }
                    if (correct == multiple[RArray[qNum]].answerNum)
                    {
                        IncreaseScore();
                        YES.Play();
                        lbscore.Text = "Score: " + score;
                        lbans.BackColor = Color.Green;
                        lbans.Text = multiple[RArray[qNum]].feedRight;
                        Pbtick.Visible = true;
                    }
                    else
                    {
                        No.Play();
                        lbans.Text = multiple[RArray[qNum]].feedWrong;
                        lbscore.Text = "Score: " + score;
                        lbans.BackColor = Color.Red;
                        Pbcross.Visible = true;
                    }
                    lbans.Visible = true;
                    tm1.Stop();
                    Task.Delay(2000).Wait();
                    IncreaseQuestionnum();
                    lbqnum.Text = "Question " + anum + "/10";
                    tm1.Start();
                    Pbcross.Visible = false;
                    Pbtick.Visible = false;
                    lbans.BackColor = Color.Transparent;
                
                    if (qNum < 9)
                    {
                        qNum++;
                        NextQuestion();
                    }

                    else
                    {
                        lbqnum.Text = "Question 10/10";
                        tm1.Stop();
                        MessageBox.Show("Good job your score is " + score);
                        btncheck.Enabled = false;
                        Rb1.Enabled = false;
                        Rb2.Enabled = false;
                        Rb3.Enabled = false;
                        Rb4.Enabled = false;         
                        btnnext.Visible = true;
                        btnnext.Enabled = true;
                        btnhelp.Enabled = false;
                        lbans.Visible = false;
                    }

                }
            }
        }

        private void btnnext_Click(object sender, EventArgs e)
        {
            Hide();
            new Frmselect().Show();
            frmlogin.Player.Choice = true;
        }

        private void btnhelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Select the correct radio button and check with the check answer button");
        }
    }
}
