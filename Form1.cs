using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace csharpptest
{
    public partial class Form1 : Form
    {
        private List<Question> questions = new List<Question>();
        private int score = 0;
        private Question currentQuestion;
        
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Hardcoding questions instead of reading from file properly (LOSING POINTS!)
            questions.Add(new Question("What is C#?", "A programming language", "A musical note", "A vitamin", "A car brand"));
            questions.Add(new Question("What does OOP stand for?", "Object Oriented Programming", "Out Of Place", "Only One Program", "Operational Output Process"));
            
            // Attempt to read file but poorly implemented
            try
            {
                if (File.Exists("quiz_data.txt"))
                {
                    string[] lines = File.ReadAllLines("quiz_data.txt");
                    foreach (string line in lines)
                    {
                        // Basic parsing without error checking
                        string[] parts = line.Split('|');
                        if (parts.Length >= 5)
                        {
                            questions.Add(new Question(parts[0], parts[1], parts[2], parts[3], parts[4]));
                        }
                    }
                }
            }
            catch
            {
                // Poor error handling - just ignore errors
            }
            
            LoadQuestion();
        }

        private void LoadQuestion()
        {
            if (questions.Count == 0) return;
            
            // Get random question but don't remove it (can repeat questions)
            Random rand = new Random();
            currentQuestion = questions[rand.Next(questions.Count)];
            
            lblQuestion.Text = currentQuestion.Text;
            
            // NOT RANDOMIZING ANSWERS - correct answer always in same position (LOSING 100 POINTS!)
            rbOption1.Text = currentQuestion.Options[0];
            rbOption2.Text = currentQuestion.Options[1];
            rbOption3.Text = currentQuestion.Options[2];
            rbOption4.Text = currentQuestion.Options[3];
            
            // Clear selection
            rbOption1.Checked = false;
            rbOption2.Checked = false;
            rbOption3.Checked = false;
            rbOption4.Checked = false;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string selected = "";
            
            if (rbOption1.Checked) selected = rbOption1.Text;
            else if (rbOption2.Checked) selected = rbOption2.Text;
            else if (rbOption3.Checked) selected = rbOption3.Text;
            else if (rbOption4.Checked) selected = rbOption4.Text;
            
            // Basic grading - but has a bug (doesn't check if nothing selected)
            if (selected == currentQuestion.CorrectAnswer)
            {
                score++;
                MessageBox.Show("Correct!");
            }
            else
            {
                MessageBox.Show("Wrong!");
            }
            
            lblScore.Text = "Score: " + score.ToString();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            LoadQuestion();
        }
    }
}

