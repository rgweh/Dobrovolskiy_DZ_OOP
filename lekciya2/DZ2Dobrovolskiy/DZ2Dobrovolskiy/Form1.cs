using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DZ2Dobrovolskiy
{
    public partial class Form1 : Form
    {
        private readonly ComboBox coffeeTypeComboBox = new ComboBox();
        private readonly ComboBox coffeeSizeComboBox = new ComboBox();
        private readonly NumericUpDown cupCountInput = new NumericUpDown();
        private readonly CheckBox sugarCheckBox = new CheckBox();
        private readonly CheckBox honeyCheckBox = new CheckBox();
        private readonly CheckBox slivkiCheckBox = new CheckBox();
        private readonly Label totalPriceLabel = new Label();

        public Form1()
        {
            InitializeComponent();
            CreateElements();
        }

        private void CreateElements()
        {
            Text = "Конструктор кофе";
            ClientSize = new Size(420, 290);

            var typeLabel = new Label
            {
                Text = "Тип кофе",
                AutoSize = true,
                Location = new Point(20, 20)
            };

            coffeeTypeComboBox.Name = nameof(coffeeTypeComboBox);
            coffeeTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            coffeeTypeComboBox.Location = new Point(20, 44);
            coffeeTypeComboBox.Width = 220;
            coffeeTypeComboBox.DisplayMember = nameof(CoffeeType.Show);
            coffeeTypeComboBox.Items.AddRange(CoffeeType.GetBasicTypes());
            coffeeTypeComboBox.SelectedIndex = 0;

            var sizeLabel = new Label
            {
                Text = "Размер кофе",
                AutoSize = true,
                Location = new Point(20, 78)
            };

            coffeeSizeComboBox.Name = nameof(coffeeSizeComboBox);
            coffeeSizeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            coffeeSizeComboBox.Location = new Point(20, 102);
            coffeeSizeComboBox.Width = 220;
            coffeeSizeComboBox.DisplayMember = nameof(CoffeeSize.Show);
            coffeeSizeComboBox.Items.AddRange(CoffeeSize.GetBasicTypes());
            coffeeSizeComboBox.SelectedIndex = 0;

            var cupCountLabel = new Label
            {
                Text = "Количество чашек",
                AutoSize = true,
                Location = new Point(20, 136)
            };

            cupCountInput.Name = nameof(cupCountInput);
            cupCountInput.Location = new Point(20, 160);
            cupCountInput.Width = 80;
            cupCountInput.Minimum = 1;
            cupCountInput.Maximum = 100;
            cupCountInput.Value = 1;

            sugarCheckBox.Name = nameof(sugarCheckBox);
            sugarCheckBox.AutoSize = true;
            sugarCheckBox.Location = new Point(255, 44);
            sugarCheckBox.Tag = 5;
            sugarCheckBox.Text = $"Сахар {sugarCheckBox.Tag}р";

            honeyCheckBox.Name = nameof(honeyCheckBox);
            honeyCheckBox.AutoSize = true;
            honeyCheckBox.Location = new Point(255, 70);
            honeyCheckBox.Tag = 15;
            honeyCheckBox.Text = $"Мёд {honeyCheckBox.Tag}р";

            slivkiCheckBox.Name = nameof(slivkiCheckBox);
            slivkiCheckBox.AutoSize = true;
            slivkiCheckBox.Location = new Point(255, 96);
            slivkiCheckBox.Tag = 29;
            slivkiCheckBox.Text = $"Сливки {slivkiCheckBox.Tag}р";

            var calculateButton = new Button
            {
                Name = "calculateButton",
                Text = "Рассчитать стоимость",
                AutoSize = true,
                Location = new Point(20, 205)
            };

            calculateButton.Click += (sender, e) => UpdatePrice();

            totalPriceLabel.Name = nameof(totalPriceLabel);
            totalPriceLabel.Text = "Итого: ";
            totalPriceLabel.AutoSize = true;
            totalPriceLabel.Location = new Point(20, 250);

            Controls.AddRange(new Control[]
            {
                typeLabel,
                coffeeTypeComboBox,
                sizeLabel,
                coffeeSizeComboBox,
                cupCountLabel,
                cupCountInput,
                sugarCheckBox,
                honeyCheckBox,
                slivkiCheckBox,
                calculateButton,
                totalPriceLabel
            });
        }

        private int CalculatePrice()
        {
            int cupPrice = coffeeTypeComboBox.SelectedItem is CoffeeType type ? type.Price : 0;
            if (coffeeSizeComboBox.SelectedItem is CoffeeSize size)
            {
                cupPrice += size.Price;
            }

            foreach (Control control in Controls)
            {
                if (control is CheckBox cb && cb.Checked && cb.Tag is int price)
                {
                    cupPrice += price;
                }
            }

            return cupPrice * (int)cupCountInput.Value;
        }

        private void UpdatePrice()
        {
            int price = CalculatePrice();
            totalPriceLabel.Text = $"Итого: {price}р";
        }
    }
}
