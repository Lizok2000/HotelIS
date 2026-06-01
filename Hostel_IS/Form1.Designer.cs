namespace Hostel_IS
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.менюФайлСправочникиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.createDBToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openDBToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveDBToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteDBToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.справочникиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.roomsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.отчетыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportPDFToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBoxSearchGuest = new System.Windows.Forms.GroupBox();
            this.textBoxGuestSearch = new System.Windows.Forms.TextBox();
            this.comboBoxGuestSearchCriterion = new System.Windows.Forms.ComboBox();
            this.labelSearchCountGuests = new System.Windows.Forms.Label();
            this.labelGuestSearch = new System.Windows.Forms.Label();
            this.groupBoxAddEditGuest = new System.Windows.Forms.GroupBox();
            this.buttonDeleteGuest = new System.Windows.Forms.Button();
            this.buttonEditGuest = new System.Windows.Forms.Button();
            this.buttonAddGuest = new System.Windows.Forms.Button();
            this.textBoxGuestPassport = new System.Windows.Forms.TextBox();
            this.textBoxGuestPhone = new System.Windows.Forms.TextBox();
            this.textBoxGuestFullName = new System.Windows.Forms.TextBox();
            this.labelGuestPassport = new System.Windows.Forms.Label();
            this.labelGuestPhone = new System.Windows.Forms.Label();
            this.labelGuestFullName = new System.Windows.Forms.Label();
            this.dataGridViewGuests = new System.Windows.Forms.DataGridView();
            this.GuestFullNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhoneColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PassportColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBoxSearch = new System.Windows.Forms.GroupBox();
            this.labelSearchCount = new System.Windows.Forms.Label();
            this.labelFilter = new System.Windows.Forms.Label();
            this.labelSearch = new System.Windows.Forms.Label();
            this.textBoxFilter = new System.Windows.Forms.TextBox();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.comboBoxSearchCriterion = new System.Windows.Forms.ComboBox();
            this.groupBoxAddEdit = new System.Windows.Forms.GroupBox();
            this.comboBoxRoomNumber = new System.Windows.Forms.ComboBox();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonEdit = new System.Windows.Forms.Button();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.numericUpDownPrice = new System.Windows.Forms.NumericUpDown();
            this.dateTimePickerCheckOut = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerCheckIn = new System.Windows.Forms.DateTimePicker();
            this.textBoxGuestName = new System.Windows.Forms.TextBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.labelPrice = new System.Windows.Forms.Label();
            this.labelCheckOut = new System.Windows.Forms.Label();
            this.labelCheckIn = new System.Windows.Forms.Label();
            this.labelRoomNumber = new System.Windows.Forms.Label();
            this.labelGuestName = new System.Windows.Forms.Label();
            this.dataGridViewBookings = new System.Windows.Forms.DataGridView();
            this.GuestNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RoomNumberColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CheckInColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CheckOutColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PriceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.menuStrip1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBoxSearchGuest.SuspendLayout();
            this.groupBoxAddEditGuest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewGuests)).BeginInit();
            this.tabPage1.SuspendLayout();
            this.groupBoxSearch.SuspendLayout();
            this.groupBoxAddEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBookings)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // менюФайлСправочникиToolStripMenuItem
            // 
            this.менюФайлСправочникиToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.createDBToolStripMenuItem,
            this.openDBToolStripMenuItem,
            this.saveDBToolStripMenuItem,
            this.deleteDBToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.менюФайлСправочникиToolStripMenuItem.Name = "менюФайлСправочникиToolStripMenuItem";
            this.менюФайлСправочникиToolStripMenuItem.Size = new System.Drawing.Size(59, 24);
            this.менюФайлСправочникиToolStripMenuItem.Text = "Файл";
            // 
            // createDBToolStripMenuItem
            // 
            this.createDBToolStripMenuItem.Name = "createDBToolStripMenuItem";
            this.createDBToolStripMenuItem.Size = new System.Drawing.Size(189, 26);
            this.createDBToolStripMenuItem.Text = "Создать БД";
            this.createDBToolStripMenuItem.Click += new System.EventHandler(this.createDBToolStripMenuItem_Click_1);
            // 
            // openDBToolStripMenuItem
            // 
            this.openDBToolStripMenuItem.Name = "openDBToolStripMenuItem";
            this.openDBToolStripMenuItem.Size = new System.Drawing.Size(189, 26);
            this.openDBToolStripMenuItem.Text = "Открыть БД";
            this.openDBToolStripMenuItem.Click += new System.EventHandler(this.openDBToolStripMenuItem_Click);
            // 
            // saveDBToolStripMenuItem
            // 
            this.saveDBToolStripMenuItem.Name = "saveDBToolStripMenuItem";
            this.saveDBToolStripMenuItem.Size = new System.Drawing.Size(189, 26);
            this.saveDBToolStripMenuItem.Text = "Сохранить БД";
            this.saveDBToolStripMenuItem.Click += new System.EventHandler(this.saveDBToolStripMenuItem_Click);
            // 
            // deleteDBToolStripMenuItem
            // 
            this.deleteDBToolStripMenuItem.Name = "deleteDBToolStripMenuItem";
            this.deleteDBToolStripMenuItem.Size = new System.Drawing.Size(189, 26);
            this.deleteDBToolStripMenuItem.Text = "Удалить БД";
            this.deleteDBToolStripMenuItem.Click += new System.EventHandler(this.deleteDBToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(189, 26);
            this.exitToolStripMenuItem.Text = "Выход";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // справочникиToolStripMenuItem
            // 
            this.справочникиToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.roomsToolStripMenuItem});
            this.справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            this.справочникиToolStripMenuItem.Size = new System.Drawing.Size(117, 24);
            this.справочникиToolStripMenuItem.Text = "Справочники";
            // 
            // roomsToolStripMenuItem
            // 
            this.roomsToolStripMenuItem.Name = "roomsToolStripMenuItem";
            this.roomsToolStripMenuItem.Size = new System.Drawing.Size(148, 26);
            this.roomsToolStripMenuItem.Text = "Номера";
            this.roomsToolStripMenuItem.Click += new System.EventHandler(this.roomsToolStripMenuItem_Click);
            // 
            // отчетыToolStripMenuItem
            // 
            this.отчетыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exportPDFToolStripMenuItem});
            this.отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            this.отчетыToolStripMenuItem.Size = new System.Drawing.Size(73, 24);
            this.отчетыToolStripMenuItem.Text = "Отчеты";
            // 
            // exportPDFToolStripMenuItem
            // 
            this.exportPDFToolStripMenuItem.Name = "exportPDFToolStripMenuItem";
            this.exportPDFToolStripMenuItem.Size = new System.Drawing.Size(190, 26);
            this.exportPDFToolStripMenuItem.Text = "Экспорт в PDF";
            this.exportPDFToolStripMenuItem.Click += new System.EventHandler(this.exportPDFToolStripMenuItem_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.менюФайлСправочникиToolStripMenuItem,
            this.справочникиToolStripMenuItem,
            this.отчетыToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(942, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBoxSearchGuest);
            this.tabPage2.Controls.Add(this.groupBoxAddEditGuest);
            this.tabPage2.Controls.Add(this.dataGridViewGuests);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(910, 728);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Гости";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBoxSearchGuest
            // 
            this.groupBoxSearchGuest.Controls.Add(this.textBoxGuestSearch);
            this.groupBoxSearchGuest.Controls.Add(this.comboBoxGuestSearchCriterion);
            this.groupBoxSearchGuest.Controls.Add(this.labelSearchCountGuests);
            this.groupBoxSearchGuest.Controls.Add(this.labelGuestSearch);
            this.groupBoxSearchGuest.Location = new System.Drawing.Point(162, 559);
            this.groupBoxSearchGuest.Name = "groupBoxSearchGuest";
            this.groupBoxSearchGuest.Size = new System.Drawing.Size(557, 150);
            this.groupBoxSearchGuest.TabIndex = 2;
            this.groupBoxSearchGuest.TabStop = false;
            this.groupBoxSearchGuest.Text = "Поиск гостей";
            // 
            // textBoxGuestSearch
            // 
            this.textBoxGuestSearch.Location = new System.Drawing.Point(323, 40);
            this.textBoxGuestSearch.Name = "textBoxGuestSearch";
            this.textBoxGuestSearch.Size = new System.Drawing.Size(121, 22);
            this.textBoxGuestSearch.TabIndex = 4;
            this.textBoxGuestSearch.TextChanged += new System.EventHandler(this.textBoxGuestSearch_TextChanged);
            // 
            // comboBoxGuestSearchCriterion
            // 
            this.comboBoxGuestSearchCriterion.FormattingEnabled = true;
            this.comboBoxGuestSearchCriterion.Items.AddRange(new object[] {
            "ФИО",
            "Телефон"});
            this.comboBoxGuestSearchCriterion.Location = new System.Drawing.Point(48, 43);
            this.comboBoxGuestSearchCriterion.Name = "comboBoxGuestSearchCriterion";
            this.comboBoxGuestSearchCriterion.Size = new System.Drawing.Size(121, 24);
            this.comboBoxGuestSearchCriterion.TabIndex = 3;
            // 
            // labelSearchCountGuests
            // 
            this.labelSearchCountGuests.AutoSize = true;
            this.labelSearchCountGuests.Location = new System.Drawing.Point(24, 105);
            this.labelSearchCountGuests.Name = "labelSearchCountGuests";
            this.labelSearchCountGuests.Size = new System.Drawing.Size(81, 16);
            this.labelSearchCountGuests.TabIndex = 2;
            this.labelSearchCountGuests.Text = "Найдено : 0";
            // 
            // labelGuestSearch
            // 
            this.labelGuestSearch.AutoSize = true;
            this.labelGuestSearch.Location = new System.Drawing.Point(256, 43);
            this.labelGuestSearch.Name = "labelGuestSearch";
            this.labelGuestSearch.Size = new System.Drawing.Size(50, 16);
            this.labelGuestSearch.TabIndex = 1;
            this.labelGuestSearch.Text = "Поиск:";
            // 
            // groupBoxAddEditGuest
            // 
            this.groupBoxAddEditGuest.Controls.Add(this.buttonDeleteGuest);
            this.groupBoxAddEditGuest.Controls.Add(this.buttonEditGuest);
            this.groupBoxAddEditGuest.Controls.Add(this.buttonAddGuest);
            this.groupBoxAddEditGuest.Controls.Add(this.textBoxGuestPassport);
            this.groupBoxAddEditGuest.Controls.Add(this.textBoxGuestPhone);
            this.groupBoxAddEditGuest.Controls.Add(this.textBoxGuestFullName);
            this.groupBoxAddEditGuest.Controls.Add(this.labelGuestPassport);
            this.groupBoxAddEditGuest.Controls.Add(this.labelGuestPhone);
            this.groupBoxAddEditGuest.Controls.Add(this.labelGuestFullName);
            this.groupBoxAddEditGuest.Location = new System.Drawing.Point(70, 394);
            this.groupBoxAddEditGuest.Name = "groupBoxAddEditGuest";
            this.groupBoxAddEditGuest.Size = new System.Drawing.Size(764, 159);
            this.groupBoxAddEditGuest.TabIndex = 1;
            this.groupBoxAddEditGuest.TabStop = false;
            this.groupBoxAddEditGuest.Text = "Добавление/Редактирование гостя";
            // 
            // buttonDeleteGuest
            // 
            this.buttonDeleteGuest.Location = new System.Drawing.Point(461, 113);
            this.buttonDeleteGuest.Name = "buttonDeleteGuest";
            this.buttonDeleteGuest.Size = new System.Drawing.Size(123, 23);
            this.buttonDeleteGuest.TabIndex = 8;
            this.buttonDeleteGuest.Text = "Удалить";
            this.buttonDeleteGuest.UseVisualStyleBackColor = true;
            this.buttonDeleteGuest.Click += new System.EventHandler(this.buttonDeleteGuest_Click);
            // 
            // buttonEditGuest
            // 
            this.buttonEditGuest.Location = new System.Drawing.Point(461, 70);
            this.buttonEditGuest.Name = "buttonEditGuest";
            this.buttonEditGuest.Size = new System.Drawing.Size(123, 26);
            this.buttonEditGuest.TabIndex = 7;
            this.buttonEditGuest.Text = "Редактировать";
            this.buttonEditGuest.UseVisualStyleBackColor = true;
            this.buttonEditGuest.Click += new System.EventHandler(this.buttonEditGuest_Click);
            // 
            // buttonAddGuest
            // 
            this.buttonAddGuest.Location = new System.Drawing.Point(461, 28);
            this.buttonAddGuest.Name = "buttonAddGuest";
            this.buttonAddGuest.Size = new System.Drawing.Size(123, 23);
            this.buttonAddGuest.TabIndex = 6;
            this.buttonAddGuest.Text = "Добавить";
            this.buttonAddGuest.UseVisualStyleBackColor = true;
            this.buttonAddGuest.Click += new System.EventHandler(this.buttonAddGuest_Click);
            // 
            // textBoxGuestPassport
            // 
            this.textBoxGuestPassport.Location = new System.Drawing.Point(137, 114);
            this.textBoxGuestPassport.Name = "textBoxGuestPassport";
            this.textBoxGuestPassport.Size = new System.Drawing.Size(181, 22);
            this.textBoxGuestPassport.TabIndex = 5;
            // 
            // textBoxGuestPhone
            // 
            this.textBoxGuestPhone.Location = new System.Drawing.Point(137, 74);
            this.textBoxGuestPhone.Name = "textBoxGuestPhone";
            this.textBoxGuestPhone.Size = new System.Drawing.Size(181, 22);
            this.textBoxGuestPhone.TabIndex = 4;
            // 
            // textBoxGuestFullName
            // 
            this.textBoxGuestFullName.Location = new System.Drawing.Point(137, 30);
            this.textBoxGuestFullName.Name = "textBoxGuestFullName";
            this.textBoxGuestFullName.Size = new System.Drawing.Size(181, 22);
            this.textBoxGuestFullName.TabIndex = 3;
            // 
            // labelGuestPassport
            // 
            this.labelGuestPassport.AutoSize = true;
            this.labelGuestPassport.Location = new System.Drawing.Point(23, 120);
            this.labelGuestPassport.Name = "labelGuestPassport";
            this.labelGuestPassport.Size = new System.Drawing.Size(66, 16);
            this.labelGuestPassport.TabIndex = 2;
            this.labelGuestPassport.Text = "Паспорт:";
            // 
            // labelGuestPhone
            // 
            this.labelGuestPhone.AutoSize = true;
            this.labelGuestPhone.Location = new System.Drawing.Point(22, 77);
            this.labelGuestPhone.Name = "labelGuestPhone";
            this.labelGuestPhone.Size = new System.Drawing.Size(70, 16);
            this.labelGuestPhone.TabIndex = 1;
            this.labelGuestPhone.Text = "Телефон:";
            // 
            // labelGuestFullName
            // 
            this.labelGuestFullName.AutoSize = true;
            this.labelGuestFullName.Location = new System.Drawing.Point(23, 35);
            this.labelGuestFullName.Name = "labelGuestFullName";
            this.labelGuestFullName.Size = new System.Drawing.Size(41, 16);
            this.labelGuestFullName.TabIndex = 0;
            this.labelGuestFullName.Text = "ФИО:";
            // 
            // dataGridViewGuests
            // 
            this.dataGridViewGuests.AllowUserToAddRows = false;
            this.dataGridViewGuests.AllowUserToDeleteRows = false;
            this.dataGridViewGuests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewGuests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewGuests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.GuestFullNameColumn,
            this.PhoneColumn,
            this.PassportColumn});
            this.dataGridViewGuests.Location = new System.Drawing.Point(15, 18);
            this.dataGridViewGuests.MultiSelect = false;
            this.dataGridViewGuests.Name = "dataGridViewGuests";
            this.dataGridViewGuests.ReadOnly = true;
            this.dataGridViewGuests.RowHeadersWidth = 51;
            this.dataGridViewGuests.RowTemplate.Height = 24;
            this.dataGridViewGuests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewGuests.Size = new System.Drawing.Size(889, 370);
            this.dataGridViewGuests.TabIndex = 0;
            this.dataGridViewGuests.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewGuests_CellContentClick);
            // 
            // GuestFullNameColumn
            // 
            this.GuestFullNameColumn.HeaderText = "ФИО";
            this.GuestFullNameColumn.MinimumWidth = 6;
            this.GuestFullNameColumn.Name = "GuestFullNameColumn";
            this.GuestFullNameColumn.ReadOnly = true;
            // 
            // PhoneColumn
            // 
            this.PhoneColumn.HeaderText = "Телефон";
            this.PhoneColumn.MinimumWidth = 6;
            this.PhoneColumn.Name = "PhoneColumn";
            this.PhoneColumn.ReadOnly = true;
            // 
            // PassportColumn
            // 
            this.PassportColumn.HeaderText = "Паспорт ";
            this.PassportColumn.MinimumWidth = 6;
            this.PassportColumn.Name = "PassportColumn";
            this.PassportColumn.ReadOnly = true;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBoxSearch);
            this.tabPage1.Controls.Add(this.groupBoxAddEdit);
            this.tabPage1.Controls.Add(this.dataGridViewBookings);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(910, 728);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Бронирование";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBoxSearch
            // 
            this.groupBoxSearch.Controls.Add(this.labelSearchCount);
            this.groupBoxSearch.Controls.Add(this.labelFilter);
            this.groupBoxSearch.Controls.Add(this.labelSearch);
            this.groupBoxSearch.Controls.Add(this.textBoxFilter);
            this.groupBoxSearch.Controls.Add(this.textBoxSearch);
            this.groupBoxSearch.Controls.Add(this.comboBoxSearchCriterion);
            this.groupBoxSearch.Location = new System.Drawing.Point(59, 563);
            this.groupBoxSearch.Name = "groupBoxSearch";
            this.groupBoxSearch.Size = new System.Drawing.Size(795, 150);
            this.groupBoxSearch.TabIndex = 2;
            this.groupBoxSearch.TabStop = false;
            this.groupBoxSearch.Text = "Поиск и фильтрация";
            // 
            // labelSearchCount
            // 
            this.labelSearchCount.AutoSize = true;
            this.labelSearchCount.Location = new System.Drawing.Point(18, 110);
            this.labelSearchCount.Name = "labelSearchCount";
            this.labelSearchCount.Size = new System.Drawing.Size(81, 16);
            this.labelSearchCount.TabIndex = 8;
            this.labelSearchCount.Text = "Найдено : 0";
            // 
            // labelFilter
            // 
            this.labelFilter.AutoSize = true;
            this.labelFilter.Location = new System.Drawing.Point(18, 74);
            this.labelFilter.Name = "labelFilter";
            this.labelFilter.Size = new System.Drawing.Size(59, 16);
            this.labelFilter.TabIndex = 7;
            this.labelFilter.Text = "Фильтр:";
            // 
            // labelSearch
            // 
            this.labelSearch.AutoSize = true;
            this.labelSearch.Location = new System.Drawing.Point(292, 30);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(50, 16);
            this.labelSearch.TabIndex = 6;
            this.labelSearch.Text = "Поиск:";
            // 
            // textBoxFilter
            // 
            this.textBoxFilter.Location = new System.Drawing.Point(95, 68);
            this.textBoxFilter.Name = "textBoxFilter";
            this.textBoxFilter.Size = new System.Drawing.Size(129, 22);
            this.textBoxFilter.TabIndex = 4;
            this.textBoxFilter.TextChanged += new System.EventHandler(this.textBoxFilter_TextChanged);
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Location = new System.Drawing.Point(358, 26);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(113, 22);
            this.textBoxSearch.TabIndex = 3;
            this.textBoxSearch.TextChanged += new System.EventHandler(this.textBoxSearch_TextChanged);
            // 
            // comboBoxSearchCriterion
            // 
            this.comboBoxSearchCriterion.FormattingEnabled = true;
            this.comboBoxSearchCriterion.Items.AddRange(new object[] {
            "ФИО гостя",
            "Номер комнаты",
            "Статус"});
            this.comboBoxSearchCriterion.Location = new System.Drawing.Point(21, 24);
            this.comboBoxSearchCriterion.Name = "comboBoxSearchCriterion";
            this.comboBoxSearchCriterion.Size = new System.Drawing.Size(121, 24);
            this.comboBoxSearchCriterion.TabIndex = 2;
            // 
            // groupBoxAddEdit
            // 
            this.groupBoxAddEdit.Controls.Add(this.comboBoxRoomNumber);
            this.groupBoxAddEdit.Controls.Add(this.buttonDelete);
            this.groupBoxAddEdit.Controls.Add(this.buttonEdit);
            this.groupBoxAddEdit.Controls.Add(this.buttonAdd);
            this.groupBoxAddEdit.Controls.Add(this.comboBoxStatus);
            this.groupBoxAddEdit.Controls.Add(this.numericUpDownPrice);
            this.groupBoxAddEdit.Controls.Add(this.dateTimePickerCheckOut);
            this.groupBoxAddEdit.Controls.Add(this.dateTimePickerCheckIn);
            this.groupBoxAddEdit.Controls.Add(this.textBoxGuestName);
            this.groupBoxAddEdit.Controls.Add(this.labelStatus);
            this.groupBoxAddEdit.Controls.Add(this.labelPrice);
            this.groupBoxAddEdit.Controls.Add(this.labelCheckOut);
            this.groupBoxAddEdit.Controls.Add(this.labelCheckIn);
            this.groupBoxAddEdit.Controls.Add(this.labelRoomNumber);
            this.groupBoxAddEdit.Controls.Add(this.labelGuestName);
            this.groupBoxAddEdit.Location = new System.Drawing.Point(59, 330);
            this.groupBoxAddEdit.Name = "groupBoxAddEdit";
            this.groupBoxAddEdit.Size = new System.Drawing.Size(795, 227);
            this.groupBoxAddEdit.TabIndex = 1;
            this.groupBoxAddEdit.TabStop = false;
            this.groupBoxAddEdit.Text = "Добавление/Редактирование";
            // 
            // comboBoxRoomNumber
            // 
            this.comboBoxRoomNumber.FormattingEnabled = true;
            this.comboBoxRoomNumber.Location = new System.Drawing.Point(182, 56);
            this.comboBoxRoomNumber.Name = "comboBoxRoomNumber";
            this.comboBoxRoomNumber.Size = new System.Drawing.Size(200, 24);
            this.comboBoxRoomNumber.TabIndex = 15;
            // 
            // buttonDelete
            // 
            this.buttonDelete.Location = new System.Drawing.Point(494, 124);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(140, 36);
            this.buttonDelete.TabIndex = 14;
            this.buttonDelete.Text = "Удалить";
            this.buttonDelete.UseVisualStyleBackColor = true;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // buttonEdit
            // 
            this.buttonEdit.Location = new System.Drawing.Point(494, 73);
            this.buttonEdit.Name = "buttonEdit";
            this.buttonEdit.Size = new System.Drawing.Size(140, 36);
            this.buttonEdit.TabIndex = 13;
            this.buttonEdit.Text = "Редактировать";
            this.buttonEdit.UseVisualStyleBackColor = true;
            this.buttonEdit.Click += new System.EventHandler(this.buttonEdit_Click);
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(494, 31);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(140, 36);
            this.buttonAdd.TabIndex = 12;
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // comboBoxStatus
            // 
            this.comboBoxStatus.FormattingEnabled = true;
            this.comboBoxStatus.Items.AddRange(new object[] {
            "Активно",
            "Завершено",
            "Отменено"});
            this.comboBoxStatus.Location = new System.Drawing.Point(185, 187);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(197, 24);
            this.comboBoxStatus.TabIndex = 11;
            // 
            // numericUpDownPrice
            // 
            this.numericUpDownPrice.DecimalPlaces = 2;
            this.numericUpDownPrice.Location = new System.Drawing.Point(183, 154);
            this.numericUpDownPrice.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericUpDownPrice.Name = "numericUpDownPrice";
            this.numericUpDownPrice.Size = new System.Drawing.Size(199, 22);
            this.numericUpDownPrice.TabIndex = 10;
            this.numericUpDownPrice.ThousandsSeparator = true;
            // 
            // dateTimePickerCheckOut
            // 
            this.dateTimePickerCheckOut.Location = new System.Drawing.Point(182, 119);
            this.dateTimePickerCheckOut.Name = "dateTimePickerCheckOut";
            this.dateTimePickerCheckOut.Size = new System.Drawing.Size(200, 22);
            this.dateTimePickerCheckOut.TabIndex = 9;
            // 
            // dateTimePickerCheckIn
            // 
            this.dateTimePickerCheckIn.Location = new System.Drawing.Point(182, 89);
            this.dateTimePickerCheckIn.Name = "dateTimePickerCheckIn";
            this.dateTimePickerCheckIn.Size = new System.Drawing.Size(200, 22);
            this.dateTimePickerCheckIn.TabIndex = 8;
            // 
            // textBoxGuestName
            // 
            this.textBoxGuestName.Location = new System.Drawing.Point(182, 25);
            this.textBoxGuestName.Name = "textBoxGuestName";
            this.textBoxGuestName.Size = new System.Drawing.Size(214, 22);
            this.textBoxGuestName.TabIndex = 6;
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(19, 185);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(53, 16);
            this.labelStatus.TabIndex = 5;
            this.labelStatus.Text = "Статус";
            // 
            // labelPrice
            // 
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(18, 154);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(77, 16);
            this.labelPrice.TabIndex = 4;
            this.labelPrice.Text = "Стоимость";
            // 
            // labelCheckOut
            // 
            this.labelCheckOut.AutoSize = true;
            this.labelCheckOut.Location = new System.Drawing.Point(18, 124);
            this.labelCheckOut.Name = "labelCheckOut";
            this.labelCheckOut.Size = new System.Drawing.Size(91, 16);
            this.labelCheckOut.TabIndex = 3;
            this.labelCheckOut.Text = "Дата выезда";
            // 
            // labelCheckIn
            // 
            this.labelCheckIn.AutoSize = true;
            this.labelCheckIn.Location = new System.Drawing.Point(18, 94);
            this.labelCheckIn.Name = "labelCheckIn";
            this.labelCheckIn.Size = new System.Drawing.Size(90, 16);
            this.labelCheckIn.TabIndex = 2;
            this.labelCheckIn.Text = "Дата заезда";
            // 
            // labelRoomNumber
            // 
            this.labelRoomNumber.AutoSize = true;
            this.labelRoomNumber.Location = new System.Drawing.Point(18, 59);
            this.labelRoomNumber.Name = "labelRoomNumber";
            this.labelRoomNumber.Size = new System.Drawing.Size(112, 16);
            this.labelRoomNumber.TabIndex = 1;
            this.labelRoomNumber.Text = "Номер комнаты ";
            // 
            // labelGuestName
            // 
            this.labelGuestName.AutoSize = true;
            this.labelGuestName.Location = new System.Drawing.Point(18, 31);
            this.labelGuestName.Name = "labelGuestName";
            this.labelGuestName.Size = new System.Drawing.Size(79, 16);
            this.labelGuestName.TabIndex = 0;
            this.labelGuestName.Text = "ФИО гостя:";
            // 
            // dataGridViewBookings
            // 
            this.dataGridViewBookings.AllowUserToAddRows = false;
            this.dataGridViewBookings.AllowUserToDeleteRows = false;
            this.dataGridViewBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBookings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.GuestNameColumn,
            this.RoomNumberColumn,
            this.CheckInColumn,
            this.CheckOutColumn,
            this.PriceColumn,
            this.StatusColumn});
            this.dataGridViewBookings.Location = new System.Drawing.Point(6, 6);
            this.dataGridViewBookings.MultiSelect = false;
            this.dataGridViewBookings.Name = "dataGridViewBookings";
            this.dataGridViewBookings.ReadOnly = true;
            this.dataGridViewBookings.RowHeadersWidth = 51;
            this.dataGridViewBookings.RowTemplate.Height = 24;
            this.dataGridViewBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewBookings.Size = new System.Drawing.Size(898, 318);
            this.dataGridViewBookings.TabIndex = 0;
            this.dataGridViewBookings.SelectionChanged += new System.EventHandler(this.dataGridViewBookings_SelectionChanged);
            // 
            // GuestNameColumn
            // 
            this.GuestNameColumn.HeaderText = "ФИО гостя";
            this.GuestNameColumn.MinimumWidth = 6;
            this.GuestNameColumn.Name = "GuestNameColumn";
            this.GuestNameColumn.ReadOnly = true;
            // 
            // RoomNumberColumn
            // 
            this.RoomNumberColumn.HeaderText = "Номер комнаты";
            this.RoomNumberColumn.MinimumWidth = 6;
            this.RoomNumberColumn.Name = "RoomNumberColumn";
            this.RoomNumberColumn.ReadOnly = true;
            // 
            // CheckInColumn
            // 
            this.CheckInColumn.HeaderText = "Дата заезда";
            this.CheckInColumn.MinimumWidth = 6;
            this.CheckInColumn.Name = "CheckInColumn";
            this.CheckInColumn.ReadOnly = true;
            // 
            // CheckOutColumn
            // 
            this.CheckOutColumn.HeaderText = "Дата выезда";
            this.CheckOutColumn.MinimumWidth = 6;
            this.CheckOutColumn.Name = "CheckOutColumn";
            this.CheckOutColumn.ReadOnly = true;
            // 
            // PriceColumn
            // 
            this.PriceColumn.HeaderText = "Стоимость ";
            this.PriceColumn.MinimumWidth = 6;
            this.PriceColumn.Name = "PriceColumn";
            this.PriceColumn.ReadOnly = true;
            // 
            // StatusColumn
            // 
            this.StatusColumn.HeaderText = "Статус";
            this.StatusColumn.MinimumWidth = 6;
            this.StatusColumn.Name = "StatusColumn";
            this.StatusColumn.ReadOnly = true;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 31);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(918, 757);
            this.tabControl1.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Wheat;
            this.ClientSize = new System.Drawing.Size(942, 800);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hostel_IS";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.groupBoxSearchGuest.ResumeLayout(false);
            this.groupBoxSearchGuest.PerformLayout();
            this.groupBoxAddEditGuest.ResumeLayout(false);
            this.groupBoxAddEditGuest.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewGuests)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.groupBoxSearch.ResumeLayout(false);
            this.groupBoxSearch.PerformLayout();
            this.groupBoxAddEdit.ResumeLayout(false);
            this.groupBoxAddEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBookings)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ToolStripMenuItem менюФайлСправочникиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem createDBToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openDBToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveDBToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteDBToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem справочникиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem roomsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem отчетыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportPDFToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox groupBoxSearchGuest;
        private System.Windows.Forms.TextBox textBoxGuestSearch;
        private System.Windows.Forms.ComboBox comboBoxGuestSearchCriterion;
        private System.Windows.Forms.Label labelSearchCountGuests;
        private System.Windows.Forms.Label labelGuestSearch;
        private System.Windows.Forms.GroupBox groupBoxAddEditGuest;
        private System.Windows.Forms.Button buttonDeleteGuest;
        private System.Windows.Forms.Button buttonEditGuest;
        private System.Windows.Forms.Button buttonAddGuest;
        private System.Windows.Forms.TextBox textBoxGuestPassport;
        private System.Windows.Forms.TextBox textBoxGuestPhone;
        private System.Windows.Forms.TextBox textBoxGuestFullName;
        private System.Windows.Forms.Label labelGuestPassport;
        private System.Windows.Forms.Label labelGuestPhone;
        private System.Windows.Forms.Label labelGuestFullName;
        private System.Windows.Forms.DataGridView dataGridViewGuests;
        private System.Windows.Forms.DataGridViewTextBoxColumn GuestFullNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhoneColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PassportColumn;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.GroupBox groupBoxSearch;
        private System.Windows.Forms.Label labelSearchCount;
        private System.Windows.Forms.Label labelFilter;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.TextBox textBoxFilter;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.ComboBox comboBoxSearchCriterion;
        private System.Windows.Forms.GroupBox groupBoxAddEdit;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonEdit;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.NumericUpDown numericUpDownPrice;
        private System.Windows.Forms.DateTimePicker dateTimePickerCheckOut;
        private System.Windows.Forms.DateTimePicker dateTimePickerCheckIn;
        private System.Windows.Forms.TextBox textBoxGuestName;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.Label labelCheckOut;
        private System.Windows.Forms.Label labelCheckIn;
        private System.Windows.Forms.Label labelRoomNumber;
        private System.Windows.Forms.Label labelGuestName;
        private System.Windows.Forms.DataGridView dataGridViewBookings;
        private System.Windows.Forms.DataGridViewTextBoxColumn GuestNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RoomNumberColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn CheckInColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn CheckOutColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PriceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn StatusColumn;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.ComboBox comboBoxRoomNumber;
    }
}

