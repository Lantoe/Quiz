using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wrestlingApp
{
    class Rumble
    {
        private string pb1;
        private string lab1;
        private string lab2;
        private string lab3;
        private string lab4;
        private string feedcorrect;
        private string feedincorrect;

        public Rumble(string Pb1, string Lab1, string Lab2, string Lab3, string Lab4, string Feedcorrect, string FeedIncorrect)
        {
            pb1 = Pb1;
            lab1 = Lab1;
            lab2 = Lab2;
            lab3 = Lab3;
            lab4 = Lab4;
            feedcorrect = Feedcorrect;
            feedincorrect = FeedIncorrect;
        }

        public string Pb1
        {
            get { return pb1; }
            set { pb1 = value; }
        }
        public string Lab1
        {
            get { return lab1; }
            set { lab1 = value; }
        }
        public string Lab2
        {
            get { return lab2; }
            set { lab2 = value; }
        }
        public string Lab3
        {
            get { return lab3; }
            set { lab3 = value; }
        }
        public string Lab4
        {
            get { return lab4; }
            set { lab4 = value; }
        }
        public string Feedcorrect
        {
            get { return feedcorrect; }
            set { Feedcorrect = value; }
        }
        public string Feedincorrect
        {
            get { return feedincorrect; }
            set { feedincorrect = value; }
        }

    }
        class Normal
        {
            private string pNormal;
            private string lNormal1;
            private string lNormal2;
            private string lNormal3;
            private string lNormal4;
            private string normalcorrect;
            private string normalincorrect;
            private string normalans;

            public Normal(string PNormal, string LNormal1, string LNormal2, string LNormal3, string LNormal4, string Normalcorrect, string Normalincorrect, string Normans)
            {
                pNormal = PNormal;
                lNormal1 = LNormal1;
                lNormal2 = LNormal2;
                lNormal3 = LNormal3;
                lNormal4 = LNormal4;
                normalcorrect = Normalcorrect;
                normalincorrect = Normalincorrect;
                normalans = Normans;
            }
            public string PNormal
            {
                get { return pNormal; }
                set { pNormal = value; }
            }
            public string LNormal1
            {
                get { return lNormal1; }
                set { lNormal1 = value; }
            }
            public string LNormal2
            {
                get { return lNormal2; }
                set { lNormal2 = value; }
            }
            public string LNormal3
            {
                get { return lNormal3; }
                set { lNormal3 = value; }
            }
            public string LNormal4
            {
                get { return lNormal4; }
                set { lNormal4 = value; }
            }
            public string Normalcorrect
            {
                get { return normalcorrect; }
                set { normalcorrect = value; }
            }
            public string Normalincorrect
            {
                get { return normalincorrect; }
                set { normalincorrect = value; }
            } 
           public string Normans
            {
             get { return normalans; }
             set { normalans = value; }
            }

        } 
    class Hard
    {
        private string ques;
        private string opt1;
        private string opt2;
        private int ans;
        private string hfeedright;
        private string hfeedwrong; 


        public Hard(string Ques, string Opt1, string Opt2, int Ans, string Hfeedright, string Hfeedwrong)
        {
            ques = Ques;
            opt1 = Opt1;
            opt2 = Opt2;
            ans = Ans;
            hfeedright = Hfeedright;
            hfeedwrong = Hfeedwrong;
        }
        public string Ques
        {
            get { return ques; }
            set { ques = value; }
        } 
        public string Opt1
        {
            get { return opt1; }
            set { opt1 = value; }
        }
        public string Opt2
        {
            get { return opt2; }
            set { opt2 = value; }
        }
        public int Ans
        {
            get { return ans; }
            set { ans = value; }
        }
        public string Hfeedright
        {
            get { return hfeedright; }
            set { hfeedright = value; }
        }
        public string Hfeedwrong
        {
            get { return hfeedwrong; }
            set { hfeedwrong = value; }
        }
    }

}


      
  

