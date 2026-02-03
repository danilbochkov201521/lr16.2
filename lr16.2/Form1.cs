using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ProductAnalyzer
{
    public partial class Form1 : Form
    {
        private List<Product> products = new List<Product>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                    Title = "Выберите файл с данными"
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    LoadProductsFromFile(openFileDialog.FileName);
                    DisplayResults();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n\nПодробности: {ex.StackTrace}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductsFromFile(string filePath)
        {
            products.Clear();

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // Удаляем возможные номера строк в начале
                string cleanLine = line.Trim();

                // Если строка начинается с цифры и пробела, удаляем это
                int firstSpaceIndex = cleanLine.IndexOf(' ');
                if (firstSpaceIndex > 0 && firstSpaceIndex < 5)
                {
                    string possibleNumber = cleanLine.Substring(0, firstSpaceIndex);
                    if (int.TryParse(possibleNumber, out _))
                    {
                        cleanLine = cleanLine.Substring(firstSpaceIndex + 1).Trim();
                    }
                }

                // Разделяем строку по %
                string[] parts = cleanLine.Split(new char[] { '%' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length >= 4)
                {
                    try
                    {
                        // Очищаем и парсим данные
                        string name = parts[0].Trim();
                        string group = parts[1].Trim();
                        string warehouse = parts[3].Trim();

                        // Обрабатываем цену - заменяем запятые на точки если нужно
                        string priceStr = parts[2].Trim();
                        priceStr = priceStr.Replace(',', '.');

                        if (decimal.TryParse(priceStr, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out decimal price))
                        {
                            Product product = new Product
                            {
                                Name = name,
                                Group = group,
                                Price = price,
                                Warehouse = warehouse
                            };

                            products.Add(product);
                        }
                        else
                        {
                            MessageBox.Show($"Не удалось распознать цену: '{parts[2].Trim()}' в строке: {line}",
                                "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка обработки строки: {line}\n{ex.Message}",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show($"Неверный формат строки (нужно 4 части через %):\n{line}",
                        "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            // Отображаем сколько товаров загружено
            lblStatus.Text = $"Загружено товаров: {products.Count}";
        }

        private void DisplayResults()
        {
            if (products.Count == 0)
            {
                MessageBox.Show("Нет данных для анализа", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 1. Средняя стоимость по группам
            var groupStats = products
                .GroupBy(p => p.Group)
                .Select(g => new
                {
                    Group = g.Key,
                    AvgPrice = g.Average(p => p.Price),
                    Count = g.Count()
                })
                .ToList();

            dgvGroupAverages.Rows.Clear();
            foreach (var stat in groupStats)
            {
                dgvGroupAverages.Rows.Add(stat.Group, stat.AvgPrice.ToString("F2"), stat.Count);
            }

            // 2. Склады и количество товаров
            var warehouseStats = products
                .GroupBy(p => p.Warehouse)
                .Select(g => new
                {
                    Warehouse = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(w => w.Count)
                .ToList();

            dgvWarehouses.Rows.Clear();
            foreach (var stat in warehouseStats)
            {
                dgvWarehouses.Rows.Add(stat.Warehouse, stat.Count);
            }

            // 3. Склад с максимальным количеством
            if (warehouseStats.Count > 0)
            {
                var maxWarehouse = warehouseStats.First();
                lblMaxWarehouse.Text = $"Склад с максимальным количеством: {maxWarehouse.Warehouse} ({maxWarehouse.Count} товаров)";
            }
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            if (products.Count == 0)
            {
                MessageBox.Show("Сначала загрузите данные!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DisplayResults();
        }

        private void btnCreateSample_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Text files (*.txt)|*.txt",
                FileName = "products_sample.txt"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] sampleData = {
                        "Кабель сетевой % Сетевое оборудование % 10.00 % Пулково 1",
                        "Коммутатор ASUS X100 % Сетевое оборудование % 15.00 % Склад №7",
                        "ПО Windows 8.1, 1.0 л % ПО % 18.00 % Склад №19",
                        "ПО Office 365 % ПО % 11.00 % Склад №19",
                        "Коннектор 234511 % Сетевое оборудование % 17.00 % Склад №7"
                    };

                    File.WriteAllLines(saveDialog.FileName, sampleData);
                    MessageBox.Show($"Образец файла создан: {saveDialog.FileName}\n\nЗагрузите его в программу.",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка создания файла: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    public class Product
    {
        public string Name { get; set; }
        public string Group { get; set; }
        public decimal Price { get; set; }
        public string Warehouse { get; set; }
    }
}