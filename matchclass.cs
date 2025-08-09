namespace wrestlingApp
{
    class match
    {
        private string ques;
        private string feedright;
        private string feedwrong;
        private string pb1;
        private string pb2;
        private string pb3;
        private string pb4;
        public string ans;
        private string shownanswer;

        public match(string Pbox1, string Pbox2, string Pbox3, string Pbox4, string Ans, string Feedright, string Feedwrong, string Ques, string Shownanswer)
        {
            this.pb1 = Pbox1;
            this.pb2 = Pbox2;
            this.pb3 = Pbox3;
            this.pb4 = Pbox4;
            this.ques = Ques;
            this.feedright = Feedright;
            this.feedwrong = Feedwrong;
            this.ans = Ans; 
            this.shownanswer = Shownanswer;
        }
        public string Pbox1
        {
            get { return pb1; }
            set { pb1 = value; }
        }
        public string Pbox2
        {
            get { return pb2; }
            set { pb2 = value; }
        }
        public string Pbox3
        {
            get { return pb3; }
            set { pb3 = value; }
        }
        public string Pbox4
        {
            get { return pb4; }
            set { pb4 = value; }
        }
        public string Ques
        {
            get { return ques; }
            set { ques = value; }
        }
        public string Feedright
        {
            get { return feedright; }
            set { Feedright = value; }
        }
        public string Feedwrong
        {
            get { return feedwrong; }
            set { feedwrong = value; }
        }
        public string Ans
        {
            get { return ans; }
            set { ans = value; }
        }
        public string Shownanswer
        {
            get { return shownanswer; }
            set { shownanswer = value; }
        }
    }

}
