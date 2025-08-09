using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing.Imaging;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.Diagnostics;
using System.Media;


namespace wrestlingApp
{
    public partial class Frmrumble : Form
    {
        float f =  0.01F;
        Random rnd = new Random();
        int[] RArray = new int[6];
        int[] NormRArray = new int[10];
        int[] HardRanArray = new int[16];
        Rumble[] Easy = new Rumble[6];
        Normal[] NormalMode = new Normal[10];
        Hard[] HardMode = new Hard[16];
        SoundPlayer YES = new SoundPlayer(new MemoryStream(Properties.Resources.Yes));
        SoundPlayer No = new SoundPlayer(new MemoryStream(Properties.Resources.NO));
        int score = 0;
        int qnum = 0;
        int correctGuesses = 0;
        int time = 10;
        int Ntime = 15;
        int Htime = 80;
        char difficulty = ';';
        int consecutiveCorrect = 0;
        string[] REasy;
        string[] RNorm;
        string[] RHard;
        string[] contents;
        int nnum = 0;
        int correct = 0;
        List<string> userGuesses = new List<string>();
        System.Windows.Forms.Timer Tm1 = new System.Windows.Forms.Timer();

        private static CancellationTokenSource _cts;
        public Frmrumble()
        {
            InitializeComponent();
            CenterToScreen();
            ChangeCoords();

            // Initialize the timer
            Tm1.Interval = 1000; // Tick every second
            Tm1.Tick += tm1_Tick; // Link the tick event


            PbFade.Visible = false;
            Tbeasy.Visible = false;
            lbqnum.Visible = false;
            Pbeasy.Visible = false;
            btnstarteasy.Visible = false;
            btnguesseasy.Visible = false;
            lbtime.Visible = false;
            lbscore.Visible = false;
            btnhelpeasy.Visible = false;
            //pbspeech.Visible = false;
            lbspeech.Visible = false;
            pbNormal.Visible = false;
            lbfeed.Visible = false;
            btnhelpnormal.Visible = false;
            lbmove1.Visible = false;
            lbmove2.Visible = false;
            lbmove3.Visible = false;
            lbmove4.Visible = false;
            btnstartnormal.Visible = false;
            btnstarthard.Visible = false;
            btnfinish.Visible = false;
            btnhelphard.Visible = false;
            Rb1.Visible = false;
            Rb2.Visible = false;
            lbques.Visible = false;
            btnconfirm.Visible = false;
        }
        private void Frmrumble_Load(object sender, EventArgs e)
        {
            userGuesses.Add(" ");
        }
        private void tm1_Tick(object sender, EventArgs e)
        {
            time--;

            // Update UI
            lbtime.Text = "Time: " + time;

            if (time <= 0)
            {
                tm1.Stop();
                MessageBox.Show("Time's up! Moving to the next question.");
                NextQuestion();
             
            }
        }
        private void ChangeCoords()
        {
            //Change coords of variables
            Pb1.Location = new Point(72, 80);
            Pb2.Location = new Point(325, 80);
            Pb3.Location = new Point(578, 80);
            PbFade.Location = new Point(-12, 9);
            btneasy.Location = new Point(92, 262);
            btnnormal.Location = new Point(342, 262);
            btnhard.Location = new Point(604, 262);
            Pbeasy.Location = new Point(333, 37);
            Tbeasy.Location = new Point(333, 288);
            btnstarteasy.Location = new Point(481, 314);
            btnguesseasy.Location = new Point(481, 314); 
            btnstartnormal.Location = new Point(481, 314); 
            pbNormal.Location = new Point(333, 37);
            lbspeech.Location = new Point(241, 68);
            lbmove1.Location = new Point(348, 300);
            lbmove2.Location = new Point(454, 300);
            lbmove3.Location = new Point(560, 300);
            lbmove4.Location = new Point(666, 300);
            lbfeed.Location = new Point(384, 367);
            btnfinish.Location = new Point(548, 149);
            btnstarthard.Location = new Point(481, 314);
            Rb1.Location = new Point(328,247);
            Rb2.Location = new Point(656,247);
            lbques.Location = new Point(360,138);
            btnconfirm.Location = new Point(527, 31);

        }
        public static Task typewritin(string txt, Label lb7, int delay)
        {
            //Slow text
            _cts?.Cancel();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            return Task.Run(() =>
            {
                try
                {
                    for (int i = 0; i <= txt.Length; i++)
                    {
                        token.ThrowIfCancellationRequested();
                        lb7.Invoke((MethodInvoker)delegate
                        {
                            lb7.Text = txt.Substring(0, i);
                        });
                        token.ThrowIfCancellationRequested();
                       
                        Task.Delay(delay).Wait();
                    }
                }
                catch (OperationCanceledException)
                {
                    lb7.Invoke((MethodInvoker)delegate
                    {
                        lb7.Text = string.Empty;
                    });
                   
                }
            }, token);
        }
        public static Task typewritin(string txt, Label lb7,  int delay, Action onComplete)
        {
            return Task.Run(() =>
            {
                for (int i = 0; i <= txt.Length; i++)
                {
                    lb7.Invoke((MethodInvoker)delegate
                    {
                        lb7.Text = txt.Substring(0, i);
                    });
                    
                    System.Threading.Thread.Sleep(delay); ;
                }
                onComplete?.Invoke();
            });
        }
        private Bitmap Fade(Image img, float opacityvalue)
        {
            Bitmap bmp = new Bitmap(img.Width, img.Height);
            Graphics graphics = Graphics.FromImage(bmp);
            ColorMatrix colormatrix = new ColorMatrix { Matrix33 = opacityvalue };
            ImageAttributes imgAttribute = new ImageAttributes();
            imgAttribute.SetColorMatrix(colormatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
            graphics.DrawImage(img, new Rectangle(MousePosition.X, MousePosition.Y, bmp.Width, bmp.Height), 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, imgAttribute);
            graphics.Dispose();   // Releasing all resource used by graphics 
            return bmp;
        }
        private Bitmap Fade(string filepath, float opacityvalue)
        {
            //Fade image
            Bitmap file = new Bitmap(filepath);
            Bitmap bmp = new Bitmap(file.Width, file.Height);
            Graphics graphics = Graphics.FromImage(bmp);
            ColorMatrix colormatrix = new ColorMatrix { Matrix33 = opacityvalue };
            ImageAttributes imgAttribute = new ImageAttributes();
            imgAttribute.SetColorMatrix(colormatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
            graphics.DrawImage(file, new Rectangle(0, 0, bmp.Width, bmp.Height), 0, 0, file.Width, file.Height, GraphicsUnit.Pixel, imgAttribute);
            graphics.Dispose();   // Releasing all resource used by graphics 
            return bmp;
        }
        private void tmfade_Tick(object sender, EventArgs e)
        {
            if (f > 1F) { tmfade.Stop(); this.Invalidate(); }
            if (difficulty == 'N'){
                 PbFade.Image = Fade("Resources\\Rumblequiz\\Carmelo.png", f);
                 f += 0.01F; 
            }
            if (difficulty == 'H')
            {
                PbFade.Image = Fade("Resources\\Rumblequiz\\Roman.png", f);
                f += 0.05F;
            }
            if (difficulty == 'E')
            {
                PbFade.Image = Fade("Resources\\Rumblequiz\\Tozawa.png", f);
                f += 0.01F;
            }

        }
        private void HideBoxes()
        {
            //Hide variables
            Pb1.Visible = false;
            Pb2.Visible = false;
            Pb3.Visible = false;
            btneasy.Visible = false;
            btnnormal.Visible = false;
            btnhard.Visible = false;
            lb4.Visible = false;
            lb5.Visible = false;
            lb6.Visible = false;
            lb7.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
         
        }
        private async void Showboxes()
        {
            //Show variables
            lbscore.Visible = true;
            lbtime.Visible = true;
            lbscore.Text = "Score: " + score;
            BackColor = Color.Black;
            lb7.Visible = true;
            lb7.ForeColor = Color.White;
            PbFade.Visible = true;
            string textToDisplay = "A new foe appears";
            int delay = 100; // Delay in milliseconds between each character

            // Typewriting effect
            await typewritin(textToDisplay, lb7, delay, () =>
            {
                // Optional: Action after the typewriting effect completes
                Console.WriteLine("Typewriting complete!");
            });
        }
        private void ShowEasy()
        {
            //Show easy components
            BackColor = Color.Black;
            btnstarteasy.Visible = true;
            btnguesseasy.Visible = true;
            btnhelpeasy.Visible = true;
            lbspeech.Visible = true;
            tmfade.Start();
      
        }
        private void randomNumber()
        {

            //random number generator
            int check = 0;
            int count = 0;
            while (count < RArray.Length - 1)
            {
                check = rnd.Next(0, 6);
                if (!RArray.Contains(check))
                {
                    RArray[count] = check;
                    count++;
                }
            }
        }
        private void btneasy_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you would like to select easy mode?", "Easy", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {

                typewritin("h", lb7, 4, () =>
                {
                    lbspeech.Invoke(new MethodInvoker(delegate { typewritin("I challenge you to name these \n wrestlers in their groups", lbspeech, 4); }
                    ));
                });
                difficulty = 'E';
                tmfade.Start();
                HideBoxes();
                Showboxes();
                ShowEasy();
                LoadEasyFile();
                randomNumber();
                SetupEasy();
            } 
        }
        private void LoadEasyFile()
        {
            {
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string filePath = Path.Combine(baseDirectory, "RumbleEasyImages.txt");
                if (File.Exists(filePath))
                {
                    REasy = File.ReadAllLines(filePath).Select(p => Path.Combine(baseDirectory, p.Trim())).ToArray();
                }
                else
                {
                    MessageBox.Show("File paths not found.");
                }
            }
        }
        private void btnstarteasy_Click(object sender, EventArgs e)
        {
            //pbspeech.Visible = false;
            lbspeech.Visible = false;
            tm1.Start();
            NextQuestion();
            Tbeasy.Visible = true;
            btnstarteasy.Visible = false;
            lbqnum.Visible = true;
            Pbeasy.Visible = true;
            
        }
        private void SetupEasy()
        {
            FileStream s;
            //Reading from a text file  
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RumbleEasy.txt");
            if (File.Exists(filePath))
            {
                Random rnd = new Random();
                string[] taz = File.ReadAllLines(filePath).ToArray();

                for (int i = 0; i < taz.Length; i++)
                {
                    string[] questionparts = taz[RArray[i]].Split('~');
                    Easy[i] = new Rumble(questionparts[0], questionparts[1], questionparts[2], questionparts[3], questionparts[4], questionparts[5], questionparts[6]);
                }
             
            }
            else
            {
                MessageBox.Show(" File could not be found ", " No File");
                s = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                s.Close();
            }
        }
        private int HelpPlayer(string source, string target)
        {
            //Help player if one letter off
            int[,] dp = new int[source.Length + 1, target.Length + 1];

            for (int i = 0; i <= source.Length; i++)
            {
                for (int j = 0; j <= target.Length; j++)
                {
                    if (i == 0)
                        dp[i, j] = j;
                    else if (j == 0)
                        dp[i, j] = i; 
                    else if (source[i - 1] == target[j - 1])
                        dp[i, j] = dp[i - 1, j - 1]; 
                    else
                        dp[i, j] = 1 + Math.Min(dp[i - 1, j - 1], 
                                      Math.Min(dp[i, j - 1],   
                                               dp[i - 1, j])); 
                }
            }

            return dp[source.Length, target.Length];
        }
        private void btnguesseasy_Click(object sender, EventArgs e)
        {
            // Define acceptable distance threshold for a match
            int maxDistance = 1;

            // Check against all possible correct answers
            string[] correctAnswers = { Easy[RArray[qnum]].Lab1, Easy[RArray[qnum]].Lab2, Easy[RArray[qnum]].Lab3, Easy[RArray[qnum]].Lab4 };
            bool isCorrect = true;

            string userGuess = Tbeasy.Text.ToUpper();


            if (string.IsNullOrEmpty(userGuess))
            {
                MessageBox.Show("Please make your guess by typing in the text box");
                return;
            }

            foreach (string previousGuess in userGuesses)
            {
                if (HelpPlayer(userGuess, previousGuess) <= maxDistance)
                {
                    MessageBox.Show("You've already guessed this name (or a similar one).");
                    Tbeasy.Clear();
                    return;
                }
            }
            userGuesses.Add(userGuess);

            if (isCorrect)
            {
                foreach (string correctAnswer in correctAnswers)
                {
                    if (HelpPlayer(userGuess, correctAnswer.ToUpper()) <= maxDistance)
                    {

                        MessageBox.Show($"{correctAnswer} is correct.");
                        score++;
                        correctGuesses++;
                        lbscore.Text = "score: " + score;
                        break;
                    }
                }
            }

            if (!isCorrect)
            {
                MessageBox.Show("Incorrect! Try again.");
            }
            if (correctGuesses >= 4)
            {
                tm1.Stop(); // Stop the timer for the current question
                YES.Play();
                MessageBox.Show("You've guessed all the answers! Moving to the next question.");
                NextQuestion();
            }
            // Add the guess to the userGuesses list to prevent duplicates

            Tbeasy.Text = string.Empty; // Clear the input for the next guess
        }
        private void NextQuestion()
        {
            if (qnum < 5)
            {
                nnum++;
                qnum++;
                lbqnum.Text = "Question " + nnum + "/5"; // Display correct question count
                correctGuesses = 0;
                time = 45;
                tm1.Start();

                Pbeasy.ImageLocation = Easy[RArray[qnum]].Pb1;
            }
            else
            {
                MessageBox.Show($"Quiz complete! Final Score: {score}");
                Tbeasy.Visible = false;
                btnfinish.Visible = true;
                Pbeasy.Visible = false;
                btnguesseasy.Visible = false;
                btnhelpeasy.Visible = false;
                
            }
        }

        private async void tmnorm_Tick(object sender, EventArgs e)
        {
            Ntime--;

            // Update a label or display the remaining time
            lbtime.Text = "Time: " + Ntime;

            if (Ntime <= 0)
            {
                qnum++;
                tmnorm.Stop();
                Ntime = 15;
                MessageBox.Show("Time's up!");
                lbfeed.Visible = true;
                No.Play();
                lbfeed.Text = NormalMode[NormRArray[qnum]].Normalincorrect;
                lbfeed.BackColor = Color.Red;
                lbmove1.Enabled = false;
                lbmove2.Enabled = false;
                lbmove3.Enabled = false;
                lbmove4.Enabled = false;
                await Task.Delay(2000);
                lbfeed.Visible = false;
                NextNQuestion();
            }
        }
        private void ShowNormal()
        {
            BackColor = Color.Black;
            PbFade.Image = Image.FromFile("Resources\\Rumblequiz\\Carmelo.png");
            PbFade.Image = Fade("Resources\\Rumblequiz\\Carmelo.png", f);
            btnstartnormal.Visible = true;
            tmfade.Start();
            btnhelpnormal.Visible = true;
            lbspeech.Visible = true;
        }
        private void btnnormal_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you would like to select normal mode?", "Normal", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                typewritin("h", lb7, 4, () =>
                {
                    lbspeech.Invoke(new MethodInvoker(delegate { typewritin("I challenge you to guess the wrestling moves", lbspeech, 4); }
                    ));
                });
                difficulty = 'N';
                HideBoxes();
                Showboxes();
                ShowNormal();
                AllowDropping();
                LoadNormalFile();
                NormrandomNumber();
                SetupNormal();
            }
        }
        private void btnstartnormal_Click(object sender, EventArgs e)
        {
            lbspeech.Visible = false;
            tmnorm.Start();
            NextNQuestion();
            btnstartnormal.Visible = false;
            lbqnum.Visible = true;
            pbNormal.Visible = true;
            lbmove1.Visible = true;
            lbmove2.Visible = true;
            lbmove3.Visible = true;
            lbmove4.Visible = true;
        }
        private void SetupNormal()
        {
            FileStream s;
            //Reading from a text file  
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RumbleNormal.txt");
            if (File.Exists(filePath))
            {
                Random rnd = new Random();
                string[] moves = File.ReadAllLines(filePath).ToArray();

                for (int i = 0; i < moves.Length; i++)
                {
                    string[] questionparts = moves[NormRArray[i]].Split('~');
                    NormalMode[i] = new Normal(questionparts[0], questionparts[1], questionparts[2], questionparts[3], questionparts[4], questionparts[5], questionparts[6],questionparts[7]);
                }
            
            }

            else
            {
                MessageBox.Show(" File could not be found ", " No File");
                s = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                s.Close();
            }
         
        }
        private void NormrandomNumber()
        {
            // Generate unique random indices
            HashSet<int> usedIndices = new HashSet<int>();
            int count = 0;

            while (count < 10)
            {
                int randomIndex = rnd.Next(0, NormalMode.Length); // Ensure range matches NormalMode length
                if (!usedIndices.Contains(randomIndex))
                {
                    usedIndices.Add(randomIndex);
                    NormRArray[count] = randomIndex;
                    count++;
                }
            }
        
        }
        private void LoadNormalFile()
        {
            {
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string filePath = Path.Combine(baseDirectory, "RumbleNormalImages.txt");
                if (File.Exists(filePath))
                {
                    RNorm = File.ReadAllLines(filePath).Select(p => Path.Combine(baseDirectory, p.Trim())).ToArray();
                }
                else
                {
                    MessageBox.Show("File paths not found.");
                }
            }
        }
        private void AllowDropping()
        {
            pbNormal.AllowDrop = true;
        }
        private async void pbNormal_DragDrop(object sender, DragEventArgs e)
        {
            string draggedData = e.Data.GetData(typeof(string)).ToString().Trim();
            string correctAnswer = NormalMode[NormRArray[qnum]].Normans.Trim();

            //Correct answer
            if (draggedData == correctAnswer)
            {
                lbfeed.Visible = true;
                lbfeed.Text = NormalMode[NormRArray[qnum]].Normalcorrect;
                lbfeed.BackColor = Color.Green;
                YES.Play();
                score = score + 2;
                lbscore.Text = "Score: " + score;
                lbmove1.Enabled = false;
                lbmove2.Enabled = false;
                lbmove3.Enabled = false;
                lbmove4.Enabled = false;
                await Task.Delay(2000);
                lbfeed.Visible = false;
            }
            else
            //Incorrect answer
            {
                lbfeed.Visible = true;
                No.Play();
                lbfeed.Text = NormalMode[NormRArray[qnum]].Normalincorrect;
                lbfeed.BackColor = Color.Red;
                lbmove1.Enabled = false;
                lbmove2.Enabled = false;
                lbmove3.Enabled = false;
                lbmove4.Enabled = false;
                await Task.Delay(2000);
                lbfeed.Visible = false;
            }

            if (qnum < NormRArray.Length) // Ensure bounds are correct
            {
                qnum++;
                Ntime = 15;
                NextNQuestion();
            }
           
        }
        private void pbNormal_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }
        private void TextGrabbed(object sender, MouseEventArgs e)
        {
            Label selectedLabel = (Label)sender;
            selectedLabel.DoDragDrop(selectedLabel.Text, DragDropEffects.Copy);
        }
        private void NextNQuestion()
        {
            if (qnum < 10) // Valid index check
            {
               
                nnum++;
                Ntime = 15; // Reset timer
                lbmove1.Enabled = true;
                lbmove2.Enabled = true;
                lbmove3.Enabled = true;
                lbmove4.Enabled = true;
                var currentQuestion = NormalMode[NormRArray[qnum]];
                tmnorm.Start();
                lbqnum.Text = "Question " + nnum + "/10";

                if (File.Exists(currentQuestion.PNormal))
                {
                    pbNormal.ImageLocation = currentQuestion.PNormal;
                }
                else
                {
                    MessageBox.Show($"Image file missing: {currentQuestion.PNormal}");
                }

                lbmove1.Text = currentQuestion.LNormal1;
                lbmove2.Text = currentQuestion.LNormal2;
                lbmove3.Text = currentQuestion.LNormal3;
                lbmove4.Text = currentQuestion.LNormal4;
            }
            else
            {
                if (score > 11)
                {
                    score = score + 10;
                    lbspeech.Visible = true;
                    lbspeech.Text = "You did good kid, here's an extra 10 points";
                    lbscore.Text = "Score " + score;
                    tmnorm.Stop();
                }
              
                tmnorm.Stop();
                lbmove1.Visible = false;
                btnhelpnormal.Visible = false;
                lbmove2.Visible = false;
                lbmove3.Visible = false;
                lbmove4.Visible = false;
                pbNormal.Visible = false;
                btnfinish.Visible = true;
            }
        }
        private void btnhard_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you would like to select hard mode?", "Hard", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                typewritin("h", lb7, 4, () =>
                {
                    lbspeech.Invoke(new MethodInvoker(delegate { typewritin("You must choose which is more, then i will acknowledge you", lbspeech, 4); }
                    ));
                });
                difficulty = 'H';
                HideBoxes();
                Showboxes();
                ShowHard();
                RandomHNumber();
                SetupHard();
            }
        }
        private void ShowHard()
        {
            BackColor = Color.Black;
            PbFade.Image = Image.FromFile("Resources\\Rumblequiz\\Roman.png");
            PbFade.Image = Fade("Resources\\Rumblequiz\\Roman.png", f);
            btnstarthard.Visible = true;
            tmfade.Start();
            btnhelphard.Visible = true;
            lbspeech.Visible = true;
        }
        private void btnstarthard_Click(object sender, EventArgs e)
        {
            nnum = 1;
            lbqnum.Text = "Question " + nnum + "/15";
            tmhard.Start();
            Rb1.Visible = true;
            Rb2.Visible = true;
            lbqnum.Visible = true;
            lbques.Visible = true;
            btnconfirm.Visible = true;
            btnstarthard.Visible = false;
            lbspeech.Visible = false;
            
            Rb1.Text = HardMode[HardRanArray[qnum]].Opt1;
            Rb2.Text = HardMode[HardRanArray[qnum]].Opt2;
            lbques.Text = HardMode[HardRanArray[qnum]].Ques;
        }
        private void RandomHNumber()
        {
            //Random number generator

            int check = 0;
            int count = 0;
            while (count < HardRanArray.Length - 1)
            {
                check = rnd.Next(0, 16);
                if (!HardRanArray.Contains(check))
                {
                    HardRanArray[count] = check;
                    count++;
                }
            }
        }
        private void SetupHard()
        {
            FileStream s;
            //Reading from a text file  
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RumbleHard.txt");
            if (File.Exists(filePath))
            {
                Random rnd = new Random();
                string[] moves = File.ReadAllLines(filePath).ToArray();

                for (int i = 0; i < moves.Length; i++)
                {
                    string[] questionparts = moves[HardRanArray[i]].Split('~');
                    HardMode[i] = new Hard(questionparts[0], questionparts[1], questionparts[2], Convert.ToInt32(questionparts[3]), questionparts[4], questionparts[5]);
                }
             
            }
            else
            {
                MessageBox.Show(" File could not be found ", " No File");
                s = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                s.Close();
            }
        }
        private async void btnconfirm_Click(object sender, EventArgs e)
        {
            if (Rb1.Checked == false && Rb2.Checked == false)
            {
                MessageBox.Show("Please select an answer.");
                return;
            }

            correct = Rb1.Checked ? 0 : 1;

            if (correct == HardMode[HardRanArray[qnum]].Ans)
            {
                consecutiveCorrect++;
                if (consecutiveCorrect == 3)
                {
                 
                    score += 10; // Award points after 3 consecutive correct answers.
                    lbscore.Text = "Score: " + score;
                    consecutiveCorrect = 0;
                    YES.Play();
                }

                lbfeed.Text = HardMode[HardRanArray[qnum]].Hfeedright;
                lbfeed.BackColor = Color.Green;
                lbfeed.Visible = true;

                await Task.Delay(2000); 
                lbfeed.Visible = false;

            }
            else
            {
                consecutiveCorrect = 0;
                No.Play();
                lbfeed.Text = HardMode[HardRanArray[qnum]].Hfeedwrong;
                lbfeed.BackColor = Color.Red;
                lbfeed.Visible = true;

                await Task.Delay(2000);
                lbfeed.Visible = false;

            }
            NextHQuestion();
        }

        private void NextHQuestion()
        {
            qnum++; 
            //next
            if (qnum < 15)
            {
                nnum++;
                Rb1.Checked = false;
                Rb2.Checked = false;
                lbqnum.Text = "Question " + nnum + "/15";
                Rb1.Text = HardMode[HardRanArray[qnum]].Opt1;
                Rb2.Text = HardMode[HardRanArray[qnum]].Opt2;
                lbques.Text = HardMode[HardRanArray[qnum]].Ques;
            }
            else
            {
                MessageBox.Show("You have completed hard mode.");
                btnconfirm.Visible = false;
                tmhard.Stop();
                Rb1.Visible = false;
                Rb2.Visible = false;
                lbques.Visible = false;
                btnfinish.Visible = true;
            }
        }
        private void btnfinish_Click(object sender, EventArgs e)
        {
            frmlogin.Player.Score = frmlogin.Player.Score + score;
            Hide();
            new FrmResult().Show();
        }

        private void tmhard_Tick(object sender, EventArgs e)
        {
            Htime--;
            // Update a label or display the remaining time
            lbtime.Text = "Time: " + Htime;
            if(Htime<1)
            {
                tmhard.Stop();
                MessageBox.Show("You have ran out of time");
                Rb1.Visible = false;
                Rb2.Visible = false;
                lbques.Visible = false;
                lbqnum.Visible = false;
                lbfeed.Visible = false;
                btnfinish.Visible = true;      
            }

        }

        private void btnhelpeasy_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You must type the names of each wrestler in the text box\nand hit the guess button to confirm your guess");
        }

        private void btnhelpnormal_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You must drag the text of the wrestling move you wish to guess onto the picture box in the centre");
        }

        private void btnhelphard_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You will be presented with 2 options.\nIn order to earn the points you must get 3 correct answers in a row.");
        }

    }
}