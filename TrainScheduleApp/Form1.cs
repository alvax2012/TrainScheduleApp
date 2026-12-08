using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace TrainScheduleApp
{
    public partial class Form1 : Form
    {
        private List<Train> trains;  // Список поездов
        private const string FileName = "trains.xml";

        public Form1()
        {
            InitializeComponent();
            trains = new List<Train>();
            UpdateListBox();
        }

        // ========== ДОБАВЛЕНИЕ ПОЕЗДА ==========
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string destination = textBoxDestination.Text.Trim();
                int trainNumber = Convert.ToInt32(textBoxTrainNumber.Text);
                string departureTime = textBoxDepartureTime.Text.Trim();

                if (string.IsNullOrEmpty(destination) || string.IsNullOrEmpty(departureTime))
                {
                    MessageBox.Show("Заполните все поля!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Train newTrain = new Train(destination, trainNumber, departureTime);
                trains.Add(newTrain);

                // Очистка полей ввода
                textBoxDestination.Clear();
                textBoxTrainNumber.Clear();
                textBoxDepartureTime.Clear();

                UpdateListBox();
                labelStatus.Text = $"Поезд №{trainNumber} добавлен";
            }
            catch (FormatException)
            {
                MessageBox.Show("Номер поезда должен быть числом!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ========== СОРТИРОВКА ПО НОМЕРУ ПОЕЗДА ==========
        private void btnSortByNumber_Click(object sender, EventArgs e)
        {
            trains = trains.OrderBy(t => t.TrainNumber).ToList();
            UpdateListBox();
            labelStatus.Text = "Список отсортирован по номерам поездов";
        }

        // ========== СОРТИРОВКА ПО ПУНКТУ НАЗНАЧЕНИЯ ==========
        private void btnSortByDestination_Click(object sender, EventArgs e)
        {
            trains = trains.OrderBy(t => t.Destination).ToList();
            UpdateListBox();
            labelStatus.Text = "Список отсортирован по пунктам назначения";
        }

        // ========== ПОИСК ПОЕЗДА ПО НОМЕРУ ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                int searchNumber = Convert.ToInt32(textBoxSearchNumber.Text);
                Train foundTrain = trains.FirstOrDefault(t => t.TrainNumber == searchNumber);

                if (foundTrain != null)
                {
                    MessageBox.Show($"Найден поезд:\n\n{foundTrain}",
                        "Результат поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    labelStatus.Text = $"Поезд №{searchNumber} найден";
                }
                else
                {
                    MessageBox.Show($"Поезд с номером {searchNumber} не найден",
                        "Результат поиска", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    labelStatus.Text = "Поезд не найден";
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректный номер поезда!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ========== СОХРАНЕНИЕ В ФАЙЛ ==========
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Train>));
                using (FileStream fs = new FileStream(FileName, FileMode.Create))
                {
                    serializer.Serialize(fs, trains);
                }
                labelStatus.Text = $"Данные сохранены в файл {FileName}";
                MessageBox.Show($"Данные успешно сохранены в файл:\n{Path.GetFullPath(FileName)}",
                    "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== ЗАГРУЗКА ИЗ ФАЙЛА ==========
        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(FileName))
                {
                    MessageBox.Show("Файл не найден!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                XmlSerializer serializer = new XmlSerializer(typeof(List<Train>));
                using (FileStream fs = new FileStream(FileName, FileMode.Open))
                {
                    List<Train> loadedTrains = (List<Train>)serializer.Deserialize(fs);

                    // Добавляем загруженные данные к существующему списку
                    trains.AddRange(loadedTrains);

                    UpdateListBox();
                    labelStatus.Text = $"Загружено {loadedTrains.Count} записей из файла";
                    MessageBox.Show($"Успешно загружено {loadedTrains.Count} записей",
                        "Загрузка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== ОЧИСТКА СПИСКА ==========
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите очистить весь список?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                trains.Clear();
                UpdateListBox();
                labelStatus.Text = "Список очищен";
            }
        }

        // ========== ОБНОВЛЕНИЕ СПИСКА В ListBox ==========
        private void UpdateListBox()
        {
            listBoxTrains.Items.Clear();
            foreach (Train train in trains)
            {
                listBoxTrains.Items.Add(train.ToString());
            }
        }
    }
}