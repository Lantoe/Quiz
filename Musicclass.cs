using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wrestlingApp
{
    class Musicclass
    {
        private string themesong;
        private string radiob1;
        private string radiob2;
        private string radiob3;
        private int answer;
        private string feedcorrect;
        private string feedincorrect; 



        public Musicclass(string Rb1, string Rb2, string Rb3, int Ans, string Correct, string Incorrect, string Themesong)
        {
            this.themesong = Themesong;
            this.radiob1 = Rb1;
            this.radiob2 = Rb2;
            this.radiob3 = Rb3;
            this.answer = Ans;
            this.feedcorrect = Correct;
            this.feedincorrect = Incorrect; 
           
        }
        public string Themesong 
        {
            get { return themesong; }
            set { themesong = value; }
        }
        public string Feedincorrect
        {
            get { return feedincorrect; }
            set { feedincorrect = value; }
        }
        public string Feedcorrect
        {
            get { return feedcorrect; }
            set { feedcorrect = value; }
        }
        public string Radiob1
        {
            get { return radiob1; }
            set { radiob1 = value; }
        }
        public string Radiob2
        {
            get { return radiob2; }
            set { radiob2 = value; }
        }
        public string Radiob3
        {
            get { return radiob3; }
            set { radiob3 = value; }
        }
        public int Answer
        {
            get { return answer; }
            set { answer = value; }
        }
    }
}
