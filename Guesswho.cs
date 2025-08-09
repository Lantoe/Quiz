using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wrestlingApp
{
    class Guesswho
    {
    
        private string label1;
        private string label2;
        private string label3;
        private string label4;
        private string label5;
        private string label6;
        private string answer;
        private string feedcorrect;
        private string feedincorrect; 


        public Guesswho(string Lb1, string Lb2, string Lb3, string Lb4, string Lb5, string Lb6, string Ans, string Correct, string Incorrect)
        {
           
            this.label1 = Lb1;
            this.label2 = Lb2;
            this.label3 = Lb3;
            this.label4 = Lb4;
            this.label5 = Lb5;
            this.label6 = Lb6;
            this.answer = Ans;
            this.feedcorrect = Correct;
            this.feedincorrect = Incorrect;
        } 

        public string Lb1
        {
            get { return label1; }
            set { label1 = value; }
        }
        public string Lb2
        {
            get { return label2; }
            set { label2 = value; }
        }
        public string Lb3
        {
            get { return label3; }
            set { label3 = value; }
        }
        public string Lb4
        {
            get { return label4; }
            set { label4 = value; }
        }
        public string Lb5
        {
            get { return label5; }
            set { label5 = value; }
        }
        public string Lb6
        {
            get { return label6; }
            set { label6 = value; }
        } 
        public string Ans
        {
            get { return answer; }
            set { answer = value; }
        } 
        public string Correct
        {
            get { return feedcorrect; }
            set { feedcorrect = value; }
        }
        public string Incorrect
        {
            get { return feedincorrect; }
            set { feedincorrect = value; }
        }
    } 

}
