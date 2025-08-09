using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;

namespace wrestlingApp
{
    class ValidatePlayer
    {
        private string username = "";
        private string password = "";
        private int age = 0;
        public ValidatePlayer() { }
        //properties
        public string Username
        {
            get { return username; }
            set
            {
                username = value;
            }
        }
        public string Password
        {
            get { return password; }

            set
            {
                password = value;

        }   }
        public int Age
        {
            get { return age; }
            set { age = value; }
        }


    }
}

