using System;
using System.Collections.Generic;

namespace csharpptest
{
    // Question class - but missing some proper implementation
    public class Question
    {
        public string Text;
        public string CorrectAnswer;
        public string[] Options; // using array instead of List
        
        // Constructor - but doesn't validate input
        public Question(string text, string correct, string wrong1, string wrong2, string wrong3)
        {
            Text = text;
            CorrectAnswer = correct;
            Options = new string[4];
            Options[0] = correct;
            Options[1] = wrong1;
            Options[2] = wrong2;
            Options[3] = wrong3;
        }
    }
}

