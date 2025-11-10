using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laba11_Lobodina_ISRPO_HW
{
    public partial class Form1 : Form
    {
        private List<string> words = new List<string>
        {
            "программирование", "компьютер", "алгоритм", "интерфейс",
            "база данных", "фреймворк", "приложение", "технология",
            "разработка", "среда", "библиотека", "функция",
            "переменная", "объект", "класс", "метод"
        };

        private Random random = new Random();
        private string currentWord;
        private int correctCount = 0;
        private int incorrectCount = 0;

        public Form1()
        {
            InitializeComponent();
            SetupGame();
        }

        private void SetupGame()
        {
            GetNewWord();
            txtInput.KeyDown += TxtInput_KeyDown;
            txtInput.Focus();
        }

        private void TxtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CheckWord();
                e.SuppressKeyPress = true;
            }
        }

        private void CheckWord()
        {
            string userInput = txtInput.Text.Trim();

            if (string.IsNullOrEmpty(userInput))
            {
                return;
            }

            if (userInput.Equals(currentWord, StringComparison.OrdinalIgnoreCase))
            {
                correctCount++;
                lblCorrect.Text = $"Правильных слов: {correctCount}";
                ShowMessage("Правильно! ✅", Color.Green);
            }
            else
            {
                // Неправильный ответ
                incorrectCount++;
                lblIncorrect.Text = $"Неправильных слов: {incorrectCount}";
                ShowMessage($"Неправильно! \nПравильное слово: {currentWord}", Color.Red);
            }

            txtInput.Clear();
            GetNewWord();
        }

        private void GetNewWord()
        {
            if (words.Count > 0)
            {
                currentWord = words[random.Next(words.Count)];
                lblWord.Text = currentWord;
            }
            else
            {
                lblWord.Text = "Слова закончились!";
                txtInput.Enabled = false;
            }
        }

        private void ShowMessage(string message, Color color)
        {
            lblInstruction.Text = message;
            lblInstruction.ForeColor = color;
            Timer timer = new Timer();
            timer.Interval = 2000;
            timer.Tick += (s, e) =>
            {
                lblInstruction.Text = "Нажмите Enter чтобы ввести слово";
                lblInstruction.ForeColor = Color.Gray;
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }
        private void btnRestart_Click(object sender, EventArgs e)
        {
            correctCount = 0;
            incorrectCount = 0;
            txtInput.Clear();
            txtInput.Enabled = true;

            lblCorrect.Text = "Правильных слов: 0";
            lblIncorrect.Text = "Неправильных слов: 0";
            lblInstruction.Text = "Нажмите Enter чтобы ввести слово";
            lblInstruction.ForeColor = Color.Gray;

            GetNewWord();
            txtInput.Focus();
        }
    }
}
