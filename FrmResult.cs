using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace wrestlingApp
{
    public partial class FrmResult: Form
    {
        public FrmResult()
        {
            InitializeComponent();
            CenterToScreen();
            List<Player> players = new List<Player>();
            SavePlayerDetails();
            GetPreviousPlayers();
      
        }

        private void SavePlayerDetails()
        {
            // Path to the file that will store user details
            string fileName = "previousplayers.txt";
            FileStream DFile;
            StreamWriter sw;

            try
            {
                // Check if the file exists; create it if it doesn't
                if (!File.Exists(fileName))
                {
                    DFile = new FileStream(fileName, FileMode.Create, FileAccess.Write);
                }
                else
                {
                    // If the file already exists, open it in append mode
                    DFile = new FileStream(fileName, FileMode.Append, FileAccess.Write);
                }
                sw = new StreamWriter(DFile);
                sw.WriteLine(frmlogin.Player.Username + "~" + frmlogin.Player.Age + "~" + frmlogin.Player.Score);
                sw.Close();
                DFile.Close();

            }
            catch (Exception ex)
            {
                // Notify the user if an error occurs
                MessageBox.Show(ex.Message, "Player's details have not been saved. Please try again or contact admin");
            }
        }
        private void GetPreviousPlayers()
        {
            //Searches for file and loads score
            if (File.Exists("previousplayers.txt"))
            {
                LoadScores();
            }
            dgvresult.Sort(dgvresult.Columns[1], ListSortDirection.Descending);
        }

        private void LoadScores()
        {
            if (File.Exists("previousplayers.txt"))
            {
                //Loads the scores
                var playerScores = File.ReadAllLines("previousplayers.txt");
                if (playerScores.Length > 0)
                {

                    //Brings in the players to the grid
                    foreach (var players in playerScores)
                    {
                        var splitDetails = players.Split('~');

                        if (splitDetails.Length < 3) // Ensure we have all three expected values
                        {
                            Console.WriteLine($"Skipping invalid entry: {players}");
                            continue;
                        }

                        dgvresult.Rows.Add(splitDetails[0], Convert.ToInt32(splitDetails[1]), Convert.ToInt32(splitDetails[2]));
                    }
                }

           
            }
        }

        private void btnascend_Click(object sender, EventArgs e)
        {
            dgvresult.Sort(dgvresult.Columns[2], ListSortDirection.Ascending);
        }

        private void btndescend_Click(object sender, EventArgs e)
        {
            dgvresult.Sort(dgvresult.Columns[2], ListSortDirection.Descending);
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnagain_Click(object sender, EventArgs e)
        {
            frmlogin.Player.ResetPlayer();
            new Frmload().Show();
            Hide();
        }
    }
}
 

