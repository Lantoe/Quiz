using System;

namespace wrestlingApp
{
    [Serializable]
    public class Player
    {
        private string username;
        private string password;
        private int score;
        private int age;
        bool title;
        bool choice;
        bool music;
        bool match;
        bool guess;
        bool rumble; 

     
        public Player()
        {
            username = "";
            password = "";
            score = 0;
            age = 0;
            title = false;
            choice = false;
            music = false;
            match = false;
            guess = false;
            rumble = false;
        }
        public Player(string name, int Age)
        {
            username = name;
            score = 0;
            age = Age;
        }
        public string Username
        {
            get { return username; }
            set { username = value; }
        }
        public string Pass
        {
            get { return password; }
            set { password = value; }
        }
        public int Score
        {
            get { return score; }
            set { score = value; }
        }
        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public bool Title
        {
            get { return title; }
            set { title = value; }
        }
        public bool Choice
        {
            get { return choice; }
            set { choice = value; }
        }
        public bool Music
        {
            get { return music; }
            set { music = value; }
        }
        public bool Match
        {
            get { return match; }
            set { match = value; }
        }
        public bool Guess
        {
            get { return guess; }
            set { guess = value; }
        }
        public bool Rumble
        {
            get { return rumble; }
            set { rumble = value; }
        }

        public void ResetPlayer()
        {
            username = "";
            score = 0;
            age = 0;
            title = false;
            choice = false;
            music = false;
            rumble = false;
            guess = false;
            match = false;
        }
        public void IncreaseScore()
        {
            score++;
        }

    }
}
