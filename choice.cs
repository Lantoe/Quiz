namespace wrestlingApp
{
    class choice
    {

        private string _questionText;
        private string _answerone;
        private string _answertwo;
        private string _answerthree;
        private string _answerfour;
        private int _answerNum;
        private string _feedbackright;
        private string _feedbackwrong;
        public choice(string QuesText, string ans1, string ans2, string ans3, string ans4, int ansnumber, string feedright, string feedwrong)
        {
            this._questionText = QuesText;
            this._answerone = ans1;
            this._answertwo = ans2;
            this._answerthree = ans3;
            this._answerfour = ans4;
            this._answerNum = ansnumber;
            this._feedbackright = feedright;
            this._feedbackwrong = feedwrong;
        }
        public string QuestionText
        {
            get { return _questionText; }
            set { _questionText = value; }
        }
        public string feedWrong
        {
            get { return _feedbackwrong; }
            set { _feedbackwrong = value; }
        }
        public string feedRight
        {
            get { return _feedbackright; }
            set { _feedbackright = value; }
        }
        public string answerone
        {
            get { return _answerone; }
            set { _feedbackwrong = value; }
        }
        public string answertwo
        {
            get { return _answertwo; }
            set { _answertwo = value; }
        }
        public string answerthree
        {
            get { return _answerthree; }
            set { _answerthree = value; }
        }
        public string answerfour
        {
            get { return _answerfour; }
            set { _answerfour = value; }
        }
        public int answerNum
        {
            get { return _answerNum; }
            set { _answerNum = value; }
        }

    }
}
