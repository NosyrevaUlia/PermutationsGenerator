using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Text;

namespace PermutationsGenerator
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            SetupInterface();
            this.MinimumSize = new Size(800, 600);
        }

        private void SetupInterface()
        {
            // Настройка основной формы
            this.Text = "Генератор перестановок - Антилексикографический порядок";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Заголовок
            var titleLabel = new Label
            {
                Text = "ГЕНЕРАТОР ПЕРЕСТАНОВОК",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.DarkGray,
                Location = new Point(20, 20),
                Size = new Size(400, 30)
            };

            // Группа ввода
            var inputGroup = new GroupBox
            {
                Text = "Ввод данных",
                Location = new Point(20, 70),
                Size = new Size(740, 100),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            var inputLabel = new Label
            {
                Text = "Элементы множества (через запятую):",
                Location = new Point(15, 25),
                AutoSize = true
            };

            var textBoxInput = new TextBox
            {
                Location = new Point(15, 50),
                Size = new Size(500, 25),
                Name = "textBoxInput",
                Text = "1,3,5,8"
            };

            var btnGenerate = new Button
            {
                Text = "Сгенерировать перестановки",
                Location = new Point(530, 48),
                Size = new Size(180, 30),
                Name = "btnGenerate",
                BackColor = Color.LightGray
            };

            inputGroup.Controls.AddRange(new Control[] { inputLabel, textBoxInput, btnGenerate });

            // Группа вывода
            var outputGroup = new GroupBox
            {
                Text = "Результаты - Перестановки в антилексикографическом порядке",
                Location = new Point(20, 190),
                Size = new Size(740, 350),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            var textBoxOutput = new TextBox
            {
                Location = new Point(15, 25),
                Size = new Size(710, 310),
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                ReadOnly = true,
                Font = new Font("Consolas", 9),
                Name = "textBoxOutput"
            };

            outputGroup.Controls.Add(textBoxOutput);

            // Добавляем все элементы на форму
            this.Controls.AddRange(new Control[] { titleLabel, inputGroup, outputGroup });

            // Подключаем обработчики событий
            btnGenerate.Click += BtnGenerate_Click;
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            var textBoxInput = this.Controls.Find("textBoxInput", true).FirstOrDefault() as TextBox;
            var textBoxOutput = this.Controls.Find("textBoxOutput", true).FirstOrDefault() as TextBox;

            if (textBoxInput == null || textBoxOutput == null) return;

            string input = textBoxInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Ошибка: пустой ввод. Введите элементы через запятую.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var elements = input.Split(',').Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s)).ToList();
            int n = elements.Count;

            if (n == 0)
            {
                textBoxOutput.Text = "Множество пустое — перестановок нет.";
                return;
            }

            if (n > 8)
            {
                var result = MessageBox.Show(
                    $"Количество перестановок для {n} элементов равно {Factorial(n):N0}. Продолжить?",
                    "Предупреждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes) return;
            }

            textBoxOutput.Clear();

            textBoxOutput.AppendText($"Лабораторная работа №2 - Перестановки в антилексикографическом порядке\r\n");
            textBoxOutput.AppendText(new string('=', 80) + "\r\n");
            textBoxOutput.AppendText($"Введено {n} элементов: [{string.Join(", ", elements)}]\r\n");
            textBoxOutput.AppendText($"Сопоставление индексов: {string.Join(", ", Enumerable.Range(1, n).Select(i => $"{i}→{elements[i - 1]}"))}\r\n");
            textBoxOutput.AppendText(new string('─', 80) + "\r\n\r\n");

            try
            {
                var results = new List<string>();
                var indices = Enumerable.Range(1, n).ToList();

                // Генерируем перестановки в правильном антилексикографическом порядке
                GenerateAntiLexPermutations(indices, elements, results);

                // Выводим результаты
                for (int i = 0; i < results.Count; i++)
                {
                    textBoxOutput.AppendText($"P{i + 1,2}: {results[i]}\r\n");
                }

                textBoxOutput.AppendText(new string('─', 80) + "\r\n");
                textBoxOutput.AppendText($"Генерация завершена. Сгенерировано {results.Count} перестановок.\r\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при генерации перестановок: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateAntiLexPermutations(List<int> indices, List<string> elements, List<string> results)
        {
            // Генерируем перестановки индексов в антилексикографическом порядке
            var indexPermutations = new List<List<int>>();
            GenerateAntiLexRecursive(indices, new List<int>(), indexPermutations);

            // Преобразуем в конечный результат
            foreach (var perm in indexPermutations)
            {
                var indexStr = string.Join(" ", perm);
                var valueStr = string.Join(" ", perm.Select(i => elements[i - 1]));
                results.Add($"{indexStr} -> {valueStr}");
            }
        }

        private void GenerateAntiLexRecursive(List<int> remaining, List<int> current, List<List<int>> result)
        {
            if (remaining.Count == 0)
            {
                result.Add(new List<int>(current));
                return;
            }

            // В антилексикографическом порядке выбираем элементы для КОНЦА перестановки
            // в порядке УБЫВАНИЯ (согласно методичке)
            var choices = remaining.OrderByDescending(x => x).ToList();

            foreach (var element in choices)
            {
                var newRemaining = new List<int>(remaining);
                var newCurrent = new List<int>(current);

                // В антилексикографическом порядке элемент добавляется в НАЧАЛО текущей последовательности
                // Это обеспечивает правильный порядок при рекурсивном построении
                newCurrent.Insert(0, element);
                newRemaining.Remove(element);

                // Рекурсивно генерируем перестановки для оставшихся элементов
                GenerateAntiLexRecursive(newRemaining, newCurrent, result);
            }
        }

        

        private void Swap(int[] array, int i, int j)
        {
            int temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }

        private long Factorial(int n)
        {
            long result = 1;
            for (int i = 2; i <= n; i++)
                result *= i;
            return result;
        }
    }
}