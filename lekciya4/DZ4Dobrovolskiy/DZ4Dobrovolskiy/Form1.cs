using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DZ4Dobrovolskiy
{
    public partial class Form1 : Form
    {
        private readonly TextBox passwordTextBox = new TextBox();
        private readonly ComboBox requiredStrengthComboBox = new ComboBox();
        private readonly Label strengthLabel = new Label();
        private readonly Label requirementResultLabel = new Label();

        public Form1()
        {
            InitializeComponent();
            CreateElements();
        }

        private void CreateElements()
        {
            Text = "Проверка надёжности пароля";
            ClientSize = new Size(360, 240);

            var passwordLabel = new Label
            {
                Text = "Пароль",
                AutoSize = true,
                Location = new Point(20, 20)
            };

            passwordTextBox.Location = new Point(20, 40);
            passwordTextBox.Width = 320;
            passwordTextBox.UseSystemPasswordChar = true;
            passwordTextBox.KeyUp += (sender, e) => UpdateStrength();

            var showPasswordCheckBox = new CheckBox
            {
                Text = "Показать пароль",
                AutoSize = true,
                Location = new Point(20, 75)
            };
            showPasswordCheckBox.CheckedChanged += (sender, e) => passwordTextBox.UseSystemPasswordChar = !showPasswordCheckBox.Checked;

            var requiredStrengthLabel = new Label
            {
                Text = "Минимальная сложность",
                AutoSize = true,
                Location = new Point(20, 110)
            };
            requiredStrengthComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            requiredStrengthComboBox.Location = new Point(20, 135);
            requiredStrengthComboBox.Width = 200;
            requiredStrengthComboBox.Items.AddRange(new[] { "Слабый", "Средний", "Сильный" });
            requiredStrengthComboBox.SelectedIndex = 0;
            requiredStrengthComboBox.SelectedIndexChanged += (sender, e) => UpdateStrength();

            strengthLabel.AutoSize = true;
            strengthLabel.Location = new Point(20, 180);
            requirementResultLabel.AutoSize = true;
            requirementResultLabel.Location = new Point(20, 200);

            Controls.AddRange(new Control[]
            {
                passwordLabel,
                passwordTextBox,
                showPasswordCheckBox,
                requiredStrengthLabel,
                requiredStrengthComboBox,
                strengthLabel,
                requirementResultLabel
            });
            
            UpdateStrength();
        }

        private void UpdateStrength()
        {
            string password = passwordTextBox.Text;
            if (password.Length == 0)
            {
                strengthLabel.Text = "Введите пароль";
                strengthLabel.BackColor = Color.White;
                requirementResultLabel.Text = "";
                return;
            }

            int score = 0;
            if (password.Length > 8)
            {
                score++;
            }
            if (password.Any(char.IsUpper) && password.Any(char.IsLower))
            {
                score++;
            }
            if (password.Any(char.IsLetter) && password.Any(c => !char.IsLetter(c)))
            {
                score++;
            }

            string strength;
            switch (score)
            {
                case 3:
                    strength = "сильный";
                    strengthLabel.BackColor = Color.Green;
                    break;
                case 2:
                    strength = "средний";
                    strengthLabel.BackColor = Color.LightGreen;
                    break;
                case 1:
                    strength = "слабый";
                    strengthLabel.BackColor = Color.Yellow;
                    break;
                default:
                    strength = "очень слабый";
                    strengthLabel.BackColor = Color.Red;
                    break;
            }

            strengthLabel.Text = $"Пароль {strength}";
            int requiredScore = requiredStrengthComboBox.SelectedIndex + 1;
            requirementResultLabel.Text = score >= requiredScore ? "Пароль подходит" : "Пароль не подходит";
        }
    }
}
