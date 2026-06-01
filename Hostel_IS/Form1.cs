using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Hostel_IS.Models;

namespace Hostel_IS
{
    public partial class Form1 : Form
    {
        private DataBase _data;
        private Booking _lastBooking;
        private Guest _lastGuest;

        public Form1()
        {
            InitializeComponent();
            BlockAll(true);

            // Настройка диалогов
            openFileDialog1.Filter = "База данных (*" + DataBase.FileExtension + ")|*" + DataBase.FileExtension;
            openFileDialog1.DefaultExt = DataBase.FileExtension;
            saveFileDialog1.Filter = "База данных (*" + DataBase.FileExtension + ")|*" + DataBase.FileExtension;
            saveFileDialog1.DefaultExt = DataBase.FileExtension;

            // Настройка ComboBox для статуса
            comboBoxStatus.Items.Clear();
            comboBoxStatus.Items.AddRange(new string[] { "Активно", "Завершено", "Отменено" });
            comboBoxStatus.SelectedIndex = 0;

            // Настройка ComboBox для поиска
            comboBoxSearchCriterion.Items.Clear();
            comboBoxSearchCriterion.Items.AddRange(new string[] { "ФИО гостя", "Номер комнаты", "Статус" });
            comboBoxSearchCriterion.SelectedIndex = 0;

            comboBoxGuestSearchCriterion.Items.Clear();
            comboBoxGuestSearchCriterion.Items.AddRange(new string[] { "ФИО", "Телефон" });
            comboBoxGuestSearchCriterion.SelectedIndex = 0;

            // Блокировка кнопок в начале
            buttonEdit.Enabled = false;
            buttonDelete.Enabled = false;
            buttonEditGuest.Enabled = false;
            buttonDeleteGuest.Enabled = false;
        }

        private void BlockAll(bool block)
        {
            tabControl1.Enabled = !block;
            createDBToolStripMenuItem.Enabled = block;
            openDBToolStripMenuItem.Enabled = block;
            deleteDBToolStripMenuItem.Enabled = !block;
            saveDBToolStripMenuItem.Enabled = !block;
            roomsToolStripMenuItem.Enabled = !block;
        }

        private void UpdateBookingsTable()
        {
            dataGridViewBookings.Rows.Clear();
            if (_data == null) return;

            foreach (Booking booking in _data.GetBookings())
            {
                // Находим тип номера по номеру комнаты
                string roomType = "";
                Room foundRoom = _data.GetRooms().FirstOrDefault(r => r.RoomNumber == booking.RoomNumber);
                if (foundRoom != null)
                {
                    roomType = foundRoom.RoomType;
                }

                // Форматируем номер комнаты: "134 (Стандарт)"
                string roomDisplay = booking.RoomNumber;
                if (!string.IsNullOrEmpty(roomType))
                {
                    roomDisplay = booking.RoomNumber + " (" + roomType + ")";
                }

                dataGridViewBookings.Rows.Add(
                    booking.GuestName,
                    roomDisplay,  // ← Здесь теперь отображается "134 (Стандарт)"
                    booking.CheckInDate.ToShortDateString(),
                    booking.CheckOutDate.ToShortDateString(),
                    booking.TotalPrice,
                    booking.Status
                );
            }
            textBoxSearch.Text = "";
            textBoxFilter.Text = "";
            labelSearchCount.Text = "Найдено: 0";
            ClearBookingFields();
            dataGridViewBookings.ClearSelection();
        }

        private void UpdateGuestsTable()
        {
            dataGridViewGuests.Rows.Clear();
            if (_data == null) return;

            foreach (Guest guest in _data.GetGuests())
            {
                dataGridViewGuests.Rows.Add(guest.FullName, guest.Phone, guest.Passport);
            }
            textBoxGuestSearch.Text = "";
            labelSearchCountGuests.Text = "Найдено: 0";
            ClearGuestFields();
            dataGridViewGuests.ClearSelection(); // убираем выделение
        }

        private void UpdateRoomComboBox()
        {
            comboBoxRoomNumber.Items.Clear();
            if (_data == null) return;

            foreach (Room room in _data.GetRooms())
            {
                // Формат: "134 (Стандарт)"
                string displayText = room.RoomNumber + " (" + room.RoomType + ")";
                comboBoxRoomNumber.Items.Add(displayText);
            }
            comboBoxRoomNumber.SelectedIndex = -1;
        }

        private void UpdateAllTables()
        {
            UpdateBookingsTable();
            UpdateGuestsTable();
            UpdateRoomComboBox();
        }

        private void ClearBookingFields()
        {
            textBoxGuestName.Text = "";
            comboBoxRoomNumber.SelectedIndex = -1;
            dateTimePickerCheckIn.Value = DateTime.Now;
            dateTimePickerCheckOut.Value = DateTime.Now.AddDays(1);
            numericUpDownPrice.Value = 0;
            comboBoxStatus.SelectedIndex = 0;
            _lastBooking = null;
            buttonEdit.Enabled = false;
            buttonDelete.Enabled = false;
        }

        private void ClearGuestFields()
        {
            textBoxGuestFullName.Text = "";
            textBoxGuestPhone.Text = "";
            textBoxGuestPassport.Text = "";
            _lastGuest = null;
            buttonEditGuest.Enabled = false;
            buttonDeleteGuest.Enabled = false;
        }

        // ==================== МЕНЮ ====================
        private void createDBToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _data = new DataBase();
            BlockAll(false);
            UpdateAllTables();
            MessageBox.Show("Новая база данных создана", "Информация");
        }

        private void createDBToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            _data = new DataBase();
            BlockAll(false);
            UpdateAllTables();
            MessageBox.Show("Новая база данных создана", "Информация");
        }

        private void openDBToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
            _data = new DataBase();
            try
            {
                _data.Load(openFileDialog1.FileName);
            }
            catch
            {
                MessageBox.Show("Не удалось открыть файл", "Ошибка");
                return;
            }
            BlockAll(false);
            UpdateAllTables();
        }

        private void saveDBToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_data == null)
            {
                MessageBox.Show("Нет данных для сохранения", "Ошибка");
                return;
            }
            if (saveFileDialog1.ShowDialog() != DialogResult.OK) return;
            _data.Save(saveFileDialog1.FileName);
            MessageBox.Show("База данных сохранена", "Информация");
        }

        private void deleteDBToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_data == null) return;
            _data = null;
            dataGridViewBookings.Rows.Clear();
            dataGridViewGuests.Rows.Clear();
            BlockAll(true);
            MessageBox.Show("База данных удалена из памяти", "Информация");
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void roomsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_data == null)
            {
                MessageBox.Show("Сначала создайте или откройте базу данных", "Ошибка");
                return;
            }
            RoomsForm roomsForm = new RoomsForm(_data);
            roomsForm.ShowDialog();
            UpdateRoomComboBox(); // обновить список номеров после закрытия формы
        }

        private void exportPDFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_data == null || _data.GetBookings().Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Ошибка");
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "PDF файлы (*.pdf)|*.pdf",
                FileName = "Отчёт_Гостиница_" + DateTime.Now.ToString("dd.MM.yyyy") + ".pdf"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (FileStream fs = new FileStream(saveDialog.FileName, FileMode.Create))
                {
                    iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 10, 10, 20, 20);
                    iTextSharp.text.pdf.PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    string fontPath = @"C:\Windows\Fonts\Arial.ttf";
                    iTextSharp.text.pdf.BaseFont baseFont = iTextSharp.text.pdf.BaseFont.CreateFont(
                        fontPath, iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);

                    iTextSharp.text.Font titleFont = new iTextSharp.text.Font(baseFont, 16, iTextSharp.text.Font.BOLD);
                    iTextSharp.text.Paragraph title = new iTextSharp.text.Paragraph("Отчёт по бронированиям гостиницы", titleFont);
                    title.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                    doc.Add(title);

                    iTextSharp.text.Font dateFont = new iTextSharp.text.Font(baseFont, 11);
                    iTextSharp.text.Paragraph datePara = new iTextSharp.text.Paragraph(
                        "Дата формирования: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"), dateFont);
                    datePara.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                    doc.Add(datePara);

                    doc.Add(new iTextSharp.text.Paragraph(" "));

                    iTextSharp.text.pdf.PdfPTable table = new iTextSharp.text.pdf.PdfPTable(6);
                    table.WidthPercentage = 100;
                    table.SetWidths(new float[] { 2f, 1.5f, 1.5f, 1.5f, 1.5f, 1.5f });

                    iTextSharp.text.Font headerFont = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.BOLD);
                    string[] headers = { "ФИО гостя", "Номер комнаты", "Дата заезда", "Дата выезда", "Стоимость", "Статус" };
                    foreach (string header in headers)
                    {
                        iTextSharp.text.pdf.PdfPCell cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(header, headerFont));
                        cell.BackgroundColor = new iTextSharp.text.BaseColor(200, 200, 200);
                        cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        table.AddCell(cell);
                    }

                    iTextSharp.text.Font cellFont = new iTextSharp.text.Font(baseFont, 9);
                    foreach (Booking booking in _data.GetBookings())
                    {
                        table.AddCell(new iTextSharp.text.Phrase(booking.GuestName, cellFont));
                        table.AddCell(new iTextSharp.text.Phrase(booking.RoomNumber, cellFont));
                        table.AddCell(new iTextSharp.text.Phrase(booking.CheckInDate.ToShortDateString(), cellFont));
                        table.AddCell(new iTextSharp.text.Phrase(booking.CheckOutDate.ToShortDateString(), cellFont));
                        table.AddCell(new iTextSharp.text.Phrase(booking.TotalPrice.ToString("F2") + " ₽", cellFont));
                        table.AddCell(new iTextSharp.text.Phrase(booking.Status, cellFont));
                    }

                    doc.Add(table);
                    doc.Close();
                }
                MessageBox.Show("PDF-отчёт сохранён!\n" + saveDialog.FileName, "Готово");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании PDF:\n" + ex.Message, "Ошибка");
            }
        }

        // ==================== БРОНИРОВАНИЯ ====================
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (_data == null) return;

            string guestName = textBoxGuestName.Text.Trim();

            // Проверка, что номер комнаты выбран (не пустой и не -1)
            if (comboBoxRoomNumber.SelectedIndex == -1 || comboBoxRoomNumber.Text.Trim() == "")
            {
                MessageBox.Show("Выберите номер комнаты из списка!", "Ошибка");
                return;
            }

            string selectedRoom = comboBoxRoomNumber.Text.Trim();
            string roomNumber = selectedRoom.Split('(')[0].Trim();
            DateTime checkIn = dateTimePickerCheckIn.Value;
            DateTime checkOut = dateTimePickerCheckOut.Value;
            decimal price = numericUpDownPrice.Value;
            string status = comboBoxStatus.Text;

            if (guestName == "")
            {
                MessageBox.Show("Заполните ФИО гостя!", "Ошибка");
                return;
            }

            if (checkIn >= checkOut)
            {
                MessageBox.Show("Дата выезда должна быть позже даты заезда!", "Ошибка");
                return;
            }

            if (price <= 0)
            {
                MessageBox.Show("Стоимость должна быть больше 0!", "Ошибка");
                return;
            }

            _data.GetBookings().Add(new Booking
            {
                GuestName = guestName,
                RoomNumber = roomNumber,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                TotalPrice = price,
                Status = status
            });

            UpdateBookingsTable();
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (_lastBooking == null)
            {
                MessageBox.Show("Сначала выберите запись в таблице!", "Ошибка");
                return;
            }

            string guestName = textBoxGuestName.Text.Trim();

            // Проверка, что номер комнаты выбран
            if (comboBoxRoomNumber.SelectedIndex == -1 || comboBoxRoomNumber.Text.Trim() == "")
            {
                MessageBox.Show("Выберите номер комнаты из списка!", "Ошибка");
                return;
            }

            string selectedRoom = comboBoxRoomNumber.Text.Trim();
            string roomNumber = selectedRoom.Split('(')[0].Trim();
            DateTime checkIn = dateTimePickerCheckIn.Value;
            DateTime checkOut = dateTimePickerCheckOut.Value;
            decimal price = numericUpDownPrice.Value;
            string status = comboBoxStatus.Text;

            if (guestName == "")
            {
                MessageBox.Show("Заполните ФИО гостя!", "Ошибка");
                return;
            }

            if (checkIn >= checkOut)
            {
                MessageBox.Show("Дата выезда должна быть позже даты заезда!", "Ошибка");
                return;
            }

            if (price <= 0)
            {
                MessageBox.Show("Стоимость должна быть больше 0!", "Ошибка");
                return;
            }

            _data.GetBookings().Remove(_lastBooking);
            _data.GetBookings().Add(new Booking
            {
                GuestName = guestName,
                RoomNumber = roomNumber,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                TotalPrice = price,
                Status = status
            });

            UpdateBookingsTable();
            MessageBox.Show("Запись успешно изменена!", "Информация");
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (_lastBooking == null)
            {
                MessageBox.Show("Сначала выберите запись в таблице!", "Ошибка");
                return;
            }

            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить эту запись?", "Подтверждение", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                _data.GetBookings().Remove(_lastBooking);
                UpdateBookingsTable();
                MessageBox.Show("Запись удалена!", "Информация");
            }
        }

        // ВЫБОР СТРОКИ В ТАБЛИЦЕ БРОНИРОВАНИЙ
        private void dataGridViewBookings_SelectionChanged(object sender, EventArgs e)
        {
            if (_data == null) return;

            if (dataGridViewBookings.CurrentRow == null)
            {
                ClearBookingFields();
                return;
            }

            try
            {
                string guestName = dataGridViewBookings.CurrentRow.Cells[0].Value.ToString();
                string roomDisplay = dataGridViewBookings.CurrentRow.Cells[1].Value.ToString();

                // Извлекаем чистый номер комнаты (до скобки)
                string roomNumber = roomDisplay.Split('(')[0].Trim();

                DateTime checkIn = DateTime.Parse(dataGridViewBookings.CurrentRow.Cells[2].Value.ToString());
                DateTime checkOut = DateTime.Parse(dataGridViewBookings.CurrentRow.Cells[3].Value.ToString());
                decimal price = Convert.ToDecimal(dataGridViewBookings.CurrentRow.Cells[4].Value);
                string status = dataGridViewBookings.CurrentRow.Cells[5].Value.ToString();

                textBoxGuestName.Text = guestName;

                // Поиск в ComboBox
                bool found = false;
                foreach (var item in comboBoxRoomNumber.Items)
                {
                    if (item.ToString().StartsWith(roomNumber))
                    {
                        comboBoxRoomNumber.Text = item.ToString();
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    comboBoxRoomNumber.Text = roomNumber;
                }

                dateTimePickerCheckIn.Value = checkIn;
                dateTimePickerCheckOut.Value = checkOut;
                numericUpDownPrice.Value = price;
                comboBoxStatus.Text = status;

                // Сохраняем выбранную запись (используем чистый номер комнаты)
                _lastBooking = _data.GetBookings().FirstOrDefault(b =>
                    b.GuestName == guestName &&
                    b.RoomNumber == roomNumber &&
                    b.CheckInDate.Date == checkIn.Date &&
                    b.CheckOutDate.Date == checkOut.Date);

                buttonEdit.Enabled = true;
                buttonDelete.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выборе строки: " + ex.Message);
            }
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (_data == null) return;
            string searchText = textBoxSearch.Text.ToLower();
            string criterion = comboBoxSearchCriterion.Text;

            foreach (DataGridViewRow row in dataGridViewBookings.Rows)
                row.DefaultCellStyle.BackColor = System.Drawing.Color.White;

            if (string.IsNullOrEmpty(searchText))
            {
                labelSearchCount.Text = "Найдено: 0";
                return;
            }

            int count = 0;
            foreach (DataGridViewRow row in dataGridViewBookings.Rows)
            {
                bool match = false;
                string cellValue = "";
                switch (criterion)
                {
                    case "ФИО гостя": cellValue = row.Cells[0].Value?.ToString().ToLower() ?? ""; break;
                    case "Номер комнаты":
                        cellValue = row.Cells[1].Value?.ToString().ToLower() ?? "";
                        break;
                    case "Статус": cellValue = row.Cells[5].Value?.ToString().ToLower() ?? ""; break;
                }
                match = cellValue.Contains(searchText);
                if (match)
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.Yellow;
                    count++;
                }
            }
            labelSearchCount.Text = "Найдено: " + count;
        }

        private void textBoxFilter_TextChanged(object sender, EventArgs e)
        {
            if (_data == null) return;
            string filterText = textBoxFilter.Text.ToLower();
            string criterion = comboBoxSearchCriterion.Text;

            dataGridViewBookings.Rows.Clear();

            if (string.IsNullOrEmpty(filterText))
            {
                UpdateBookingsTable();
                labelSearchCount.Text = "Найдено: 0";
                return;
            }

            int count = 0;
            foreach (Booking booking in _data.GetBookings())
            {
                bool match = false;

                // Находим тип номера для текущего бронирования
                string roomType = "";
                Room foundRoom = _data.GetRooms().FirstOrDefault(r => r.RoomNumber == booking.RoomNumber);
                if (foundRoom != null)
                {
                    roomType = foundRoom.RoomType;
                }
                string roomDisplay = booking.RoomNumber + " (" + roomType + ")";

                switch (criterion)
                {
                    case "ФИО гостя":
                        match = booking.GuestName.ToLower().Contains(filterText);
                        break;
                    case "Номер комнаты":
                        // Ищем по отформатированному отображению
                        match = roomDisplay.ToLower().Contains(filterText);
                        break;
                    case "Статус":
                        match = booking.Status.ToLower().Contains(filterText);
                        break;
                }

                if (match)
                {
                    // Добавляем в таблицу с отформатированным номером комнаты
                    dataGridViewBookings.Rows.Add(
                        booking.GuestName,
                        roomDisplay,  // ← Здесь "3 (Люкс)", а не просто "3"
                        booking.CheckInDate.ToShortDateString(),
                        booking.CheckOutDate.ToShortDateString(),
                        booking.TotalPrice,
                        booking.Status);
                    count++;
                }
            }
            labelSearchCount.Text = "Отфильтровано: " + count + " из " + _data.GetBookings().Count;
            ClearBookingFields();
        }

        // ==================== ГОСТИ ====================
        private void buttonAddGuest_Click(object sender, EventArgs e)
        {
            if (_data == null) return;

            string name = textBoxGuestFullName.Text.Trim();
            string phone = textBoxGuestPhone.Text.Trim();
            string passport = textBoxGuestPassport.Text.Trim();

            if (name == "" || phone == "" || passport == "")
            {
                MessageBox.Show("Заполните все поля!", "Ошибка");
                return;
            }

            // Проверка формата телефона (только цифры, + и -, 10-12 символов)
            string phoneDigits = phone.Replace("+", "").Replace("-", "").Replace(" ", "");
            if (!System.Text.RegularExpressions.Regex.IsMatch(phoneDigits, @"^\d{10,12}$"))
            {
                MessageBox.Show("Телефон должен содержать 10-12 цифр. Допустимы + и -", "Ошибка");
                return;
            }

            // Проверка формата паспорта (XXXX XXXXXX)
            if (!System.Text.RegularExpressions.Regex.IsMatch(passport, @"^\d{4}\s?\d{6}$"))
            {
                MessageBox.Show("Паспорт должен быть в формате: 1234 567890 (4 цифры, пробел, 6 цифр)", "Ошибка");
                return;
            }

            _data.GetGuests().Add(new Guest { FullName = name, Phone = phone, Passport = passport });
            UpdateGuestsTable();
            MessageBox.Show("Гость успешно добавлен!", "Информация");
        }

        private void buttonEditGuest_Click(object sender, EventArgs e)
        {
            if (_lastGuest == null)
            {
                MessageBox.Show("Сначала выберите запись в таблице!", "Ошибка");
                return;
            }

            string name = textBoxGuestFullName.Text.Trim();
            string phone = textBoxGuestPhone.Text.Trim();
            string passport = textBoxGuestPassport.Text.Trim();

            if (name == "" || phone == "" || passport == "")
            {
                MessageBox.Show("Заполните все поля!", "Ошибка");
                return;
            }

            // Проверка формата телефона
            string phoneDigits = phone.Replace("+", "").Replace("-", "").Replace(" ", "");
            if (!System.Text.RegularExpressions.Regex.IsMatch(phoneDigits, @"^\d{10,12}$"))
            {
                MessageBox.Show("Телефон должен содержать 10-12 цифр. Допустимы + и -", "Ошибка");
                return;
            }

            // Проверка формата паспорта
            if (!System.Text.RegularExpressions.Regex.IsMatch(passport, @"^\d{4}\s?\d{6}$"))
            {
                MessageBox.Show("Паспорт должен быть в формате: 1234 567890 (4 цифры, пробел, 6 цифр)", "Ошибка");
                return;
            }

            _data.GetGuests().Remove(_lastGuest);
            _data.GetGuests().Add(new Guest { FullName = name, Phone = phone, Passport = passport });
            _lastGuest = null;
            UpdateGuestsTable();
            MessageBox.Show("Запись успешно изменена!", "Информация");
        }

        private void buttonDeleteGuest_Click(object sender, EventArgs e)
        {
            if (_lastGuest == null)
            {
                MessageBox.Show("Сначала выберите запись в таблице!", "Ошибка");
                return;
            }

            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить этого гостя?", "Подтверждение", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                _data.GetGuests().Remove(_lastGuest);
                UpdateGuestsTable();
                MessageBox.Show("Запись удалена!", "Информация");
            }
        }

        // ВЫБОР СТРОКИ В ТАБЛИЦЕ ГОСТЕЙ
  

        private void textBoxGuestSearch_TextChanged(object sender, EventArgs e)
        {
            if (_data == null) return;
            string searchText = textBoxGuestSearch.Text.ToLower();
            string criterion = comboBoxGuestSearchCriterion.Text;

            foreach (DataGridViewRow row in dataGridViewGuests.Rows)
                row.DefaultCellStyle.BackColor = System.Drawing.Color.White;

            if (string.IsNullOrEmpty(searchText))
            {
                labelSearchCountGuests.Text = "Найдено: 0";
                return;
            }

            int count = 0;
            foreach (DataGridViewRow row in dataGridViewGuests.Rows)
            {
                bool match = false;
                string cellValue = "";
                switch (criterion)
                {
                    case "ФИО": cellValue = row.Cells[0].Value?.ToString().ToLower() ?? ""; break;
                    case "Телефон": cellValue = row.Cells[1].Value?.ToString().ToLower() ?? ""; break;
                }
                match = cellValue.Contains(searchText);
                if (match)
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.Yellow;
                    count++;
                }
            }
            labelSearchCountGuests.Text = "Найдено: " + count;
        }

        private void dataGridViewGuests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_data == null) return;

            if (dataGridViewGuests.CurrentRow == null)
            {
                ClearGuestFields();
                return;
            }

            try
            {
                string name = dataGridViewGuests.CurrentRow.Cells[0].Value.ToString();
                string phone = dataGridViewGuests.CurrentRow.Cells[1].Value.ToString();
                string passport = dataGridViewGuests.CurrentRow.Cells[2].Value.ToString();

                textBoxGuestFullName.Text = name;
                textBoxGuestPhone.Text = phone;
                textBoxGuestPassport.Text = passport;

                _lastGuest = _data.GetGuests().FirstOrDefault(g => g.FullName == name && g.Phone == phone);

                buttonEditGuest.Enabled = true;
                buttonDeleteGuest.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        
    }
}