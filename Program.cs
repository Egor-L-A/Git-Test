using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleClicker
{
    class Program
    {
        [STAThread]
        static void Main()
        {
            Application.Run(new MainForm());
        }
    }

    class MainForm : Form
    {
        private Label _counterLabel;     
        private Button _clickButton;        
        private CheckBox _colorfulCheckBox;     
        private Label _surpriseLabel;       

        private int _clickCount = 0;
        private Random _random = new Random();
        private Button _resetButton;
        public MainForm()
        {
           
            Text = "Счётчик";
            Size = new Size(350, 250);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            _counterLabel = new Label
            {
                Text = "Кликов: 0",
                Location = new Point(100, 30),
                Size = new Size(150, 30),
                Font = new Font("Arial", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.DarkBlue
            };

            _colorfulCheckBox = new CheckBox
            {
                Text = "Разноцветный режим",
                Location = new Point(90, 70),
                Size = new Size(150, 25),
                Checked = true
            };
            _clickButton = new Button
            {
                Text = "Нажми меня!",
                Location = new Point(100, 110),
                Size = new Size(120, 30),
                BackColor = Color.LightGreen
            };
            _surpriseLabel = new Label
            {
                Text = "ПОЗДРАВЛЯЮ! Ты нажал 10 раз!",
                Location = new Point(50, 160),
                Size = new Size(250, 30),
                Font = new Font("Arial", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Red,
                Visible = false
            };
            _resetButton = new Button
            {
                Text = "Сброс",
                Location = new Point(230, 110),
                Size = new Size(60, 30),
                BackColor = Color.LightCoral
            };
            Controls.Add(_counterLabel);
            Controls.Add(_colorfulCheckBox);
            Controls.Add(_clickButton);
            Controls.Add(_surpriseLabel);
            Controls.Add(_resetButton);
            _clickButton.Click += (sender, e) =>
            {

                _clickCount++;
                _counterLabel.Text = $"Кликов: {_clickCount}";

                if (_colorfulCheckBox.Checked)
                {
                    _counterLabel.ForeColor = Color.FromArgb(
                        _random.Next(256),     
                        _random.Next(256),     
                        _random.Next(256));    
                }

                if (_clickCount >= 10 && !_surpriseLabel.Visible)
                {
                    _surpriseLabel.Visible = true;

                }
            };
            _resetButton.Click += (sender, e) =>
            {
                _clickCount = 0;
                _counterLabel.Text = "Кликов: 0";
                _counterLabel.ForeColor = Color.DarkBlue;
            };
        }
    }
}