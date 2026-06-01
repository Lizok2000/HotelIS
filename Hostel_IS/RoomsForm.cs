using System;
using System.Linq;
using System.Windows.Forms;
using Hostel_IS.Models;

namespace Hostel_IS
{
    public partial class RoomsForm : Form
    {
        private DataBase _data;
        private Room _lastRoom;

        public RoomsForm(DataBase data)
        {
            InitializeComponent();
            _data = data;

            // Настройка ComboBox для типа номера
            comboBoxRoomType.Items.Clear();
            comboBoxRoomType.Items.AddRange(new string[] { "Стандарт", "Люкс", "Президентский" });
            comboBoxRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxRoomType.SelectedIndex = -1;

            // Настройка поля Номер комнаты - только цифры
            textBoxRoomNumberRoom.KeyPress += TextBoxRoomNumberRoom_KeyPress;

            UpdateTable();
            BlockEdit(true);
        }

        private void TextBoxRoomNumberRoom_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }

        private void BlockEdit(bool block)
        {
            buttonEditRoom.Enabled = !block;
            buttonDeleteRoom.Enabled = !block;
        }

        private void ClearFields()
        {
            textBoxRoomNumberRoom.Text = "";
            comboBoxRoomType.SelectedIndex = -1;
            numericUpDownCapacity.Value = 1;
            numericUpDownPricePerNight.Value = 0;
        }

        private void UpdateTable()
        {
            dataGridViewRooms.Rows.Clear();
            if (_data == null) return;

            foreach (Room room in _data.GetRooms())
            {
                dataGridViewRooms.Rows.Add(room.RoomNumber, room.RoomType, room.Capacity, room.PricePerNight);
            }
            dataGridViewRooms.ClearSelection();
            ClearFields();
            _lastRoom = null;
            BlockEdit(true);
        }

        private void buttonAddRoom_Click(object sender, EventArgs e)
        {
            if (_data == null) return;

            string roomNumber = textBoxRoomNumberRoom.Text.Trim();
            string roomType = comboBoxRoomType.Text.Trim();
            int capacity = (int)numericUpDownCapacity.Value;
            decimal price = numericUpDownPricePerNight.Value;

            if (roomNumber == "" || roomType == "")
            {
                MessageBox.Show("Заполните все поля!", "Ошибка");
                return;
            }

            if (price <= 0)
            {
                MessageBox.Show("Цена должна быть больше 0!", "Ошибка");
                return;
            }

            if (_data.GetRooms().Any(r => r.RoomNumber == roomNumber))
            {
                MessageBox.Show("Номер с таким номером уже существует!", "Ошибка");
                return;
            }

            _data.GetRooms().Add(new Room
            {
                RoomNumber = roomNumber,
                RoomType = roomType,
                Capacity = capacity,
                PricePerNight = price
            });

            UpdateTable();
            MessageBox.Show("Номер успешно добавлен!", "Информация");
        }

        private void buttonEditRoom_Click(object sender, EventArgs e)
        {
            if (_lastRoom == null)
            {
                MessageBox.Show("Сначала выберите запись в таблице!", "Ошибка");
                return;
            }

            string roomNumber = textBoxRoomNumberRoom.Text.Trim();
            string roomType = comboBoxRoomType.Text.Trim();
            int capacity = (int)numericUpDownCapacity.Value;
            decimal price = numericUpDownPricePerNight.Value;

            if (roomNumber == "" || roomType == "")
            {
                MessageBox.Show("Заполните все поля!", "Ошибка");
                return;
            }

            if (price <= 0)
            {
                MessageBox.Show("Цена должна быть больше 0!", "Ошибка");
                return;
            }

            if (_data.GetRooms().Any(r => r.RoomNumber == roomNumber && r != _lastRoom))
            {
                MessageBox.Show("Номер с таким номером уже существует!", "Ошибка");
                return;
            }

            _data.GetRooms().Remove(_lastRoom);
            _data.GetRooms().Add(new Room
            {
                RoomNumber = roomNumber,
                RoomType = roomType,
                Capacity = capacity,
                PricePerNight = price
            });

            _lastRoom = null;
            UpdateTable();
            MessageBox.Show("Запись успешно изменена!", "Информация");
        }

        private void buttonDeleteRoom_Click(object sender, EventArgs e)
        {
            if (_lastRoom == null)
            {
                MessageBox.Show("Сначала выберите запись в таблице!", "Ошибка");
                return;
            }

            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить этот номер?", "Подтверждение", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                _data.GetRooms().Remove(_lastRoom);
                UpdateTable();
                MessageBox.Show("Запись удалена!", "Информация");
            }
        }

        private void dataGridViewRooms_SelectionChanged(object sender, EventArgs e)
        {
            if (_data == null) return;

            if (dataGridViewRooms.CurrentRow == null)
            {
                ClearFields();
                BlockEdit(true);
                _lastRoom = null;
                return;
            }

            try
            {
                string roomNumber = dataGridViewRooms.CurrentRow.Cells[0].Value.ToString();
                string roomType = dataGridViewRooms.CurrentRow.Cells[1].Value.ToString();
                int capacity = Convert.ToInt32(dataGridViewRooms.CurrentRow.Cells[2].Value);
                decimal price = Convert.ToDecimal(dataGridViewRooms.CurrentRow.Cells[3].Value);

                textBoxRoomNumberRoom.Text = roomNumber;
                comboBoxRoomType.Text = roomType;
                numericUpDownCapacity.Value = capacity;
                numericUpDownPricePerNight.Value = price;

                _lastRoom = _data.GetRooms().FirstOrDefault(r => r.RoomNumber == roomNumber);

                buttonEditRoom.Enabled = true;
                buttonDeleteRoom.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}