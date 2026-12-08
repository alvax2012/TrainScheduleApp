namespace TrainScheduleApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            textBoxDestination = new TextBox();
            label2 = new Label();
            textBoxTrainNumber = new TextBox();
            label3 = new Label();
            textBoxDepartureTime = new TextBox();
            btnAdd = new Button();
            btnSortByNumber = new Button();
            btnSortByDestination = new Button();
            btnSearch = new Button();
            btnSave = new Button();
            btnLoad = new Button();
            btnClear = new Button();
            label4 = new Label();
            textBoxSearchNumber = new TextBox();
            listBoxTrains = new ListBox();
            labelStatus = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(119, 40);
            label1.Name = "label1";
            label1.Size = new Size(110, 15);
            label1.TabIndex = 0;
            label1.Text = "Пункт назначения:";
            // 
            // textBoxDestination
            // 
            textBoxDestination.Location = new Point(119, 75);
            textBoxDestination.Name = "textBoxDestination";
            textBoxDestination.Size = new Size(110, 23);
            textBoxDestination.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(411, 45);
            label2.Name = "label2";
            label2.Size = new Size(85, 15);
            label2.TabIndex = 2;
            label2.Text = "Номер поезда";
            // 
            // textBoxTrainNumber
            // 
            textBoxTrainNumber.Location = new Point(396, 75);
            textBoxTrainNumber.Name = "textBoxTrainNumber";
            textBoxTrainNumber.Size = new Size(100, 23);
            textBoxTrainNumber.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(640, 155);
            label3.Name = "label3";
            label3.Size = new Size(116, 15);
            label3.TabIndex = 4;
            label3.Text = "Время отправления";
            // 
            // textBoxDepartureTime
            // 
            textBoxDepartureTime.Location = new Point(640, 182);
            textBoxDepartureTime.Name = "textBoxDepartureTime";
            textBoxDepartureTime.Size = new Size(100, 23);
            textBoxDepartureTime.TabIndex = 5;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(573, 249);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(191, 23);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Добавить поезд";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSortByNumber
            // 
            btnSortByNumber.Location = new Point(573, 297);
            btnSortByNumber.Name = "btnSortByNumber";
            btnSortByNumber.Size = new Size(191, 23);
            btnSortByNumber.TabIndex = 7;
            btnSortByNumber.Text = "Сортировать по номер";
            btnSortByNumber.UseVisualStyleBackColor = true;
            btnSortByNumber.Click += btnSortByNumber_Click;
            // 
            // btnSortByDestination
            // 
            btnSortByDestination.Location = new Point(573, 326);
            btnSortByDestination.Name = "btnSortByDestination";
            btnSortByDestination.Size = new Size(191, 23);
            btnSortByDestination.TabIndex = 8;
            btnSortByDestination.Text = "Сортировать по направлению";
            btnSortByDestination.UseVisualStyleBackColor = true;
            btnSortByDestination.Click += btnSortByDestination_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(2, 129);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(147, 23);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Найти по номеру";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(2, 169);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(147, 23);
            btnSave.TabIndex = 10;
            btnSave.Text = "Сохранить в файл";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(2, 217);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(147, 23);
            btnLoad.TabIndex = 11;
            btnLoad.Text = "Загрузить из файла";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(2, 257);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(147, 23);
            btnClear.TabIndex = 12;
            btnClear.Text = "Очистить список";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(621, 36);
            label4.Name = "label4";
            label4.Size = new Size(149, 15);
            label4.TabIndex = 13;
            label4.Text = "Номер поезда для поиска";
            // 
            // textBoxSearchNumber
            // 
            textBoxSearchNumber.Location = new Point(621, 63);
            textBoxSearchNumber.Name = "textBoxSearchNumber";
            textBoxSearchNumber.Size = new Size(100, 23);
            textBoxSearchNumber.TabIndex = 14;
            // 
            // listBoxTrains
            // 
            listBoxTrains.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            listBoxTrains.FormattingEnabled = true;
            listBoxTrains.Location = new Point(194, 155);
            listBoxTrains.Name = "listBoxTrains";
            listBoxTrains.Size = new Size(326, 229);
            listBoxTrains.TabIndex = 15;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(301, 13);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(45, 15);
            labelStatus.TabIndex = 16;
            labelStatus.Text = "Готово";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelStatus);
            Controls.Add(listBoxTrains);
            Controls.Add(textBoxSearchNumber);
            Controls.Add(label4);
            Controls.Add(btnClear);
            Controls.Add(btnLoad);
            Controls.Add(btnSave);
            Controls.Add(btnSearch);
            Controls.Add(btnSortByDestination);
            Controls.Add(btnSortByNumber);
            Controls.Add(btnAdd);
            Controls.Add(textBoxDepartureTime);
            Controls.Add(label3);
            Controls.Add(textBoxTrainNumber);
            Controls.Add(label2);
            Controls.Add(textBoxDestination);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxDestination;
        private Label label2;
        private TextBox textBoxTrainNumber;
        private Label label3;
        private TextBox textBoxDepartureTime;
        private Button btnAdd;
        private Button btnSortByNumber;
        private Button btnSortByDestination;
        private Button btnSearch;
        private Button btnSave;
        private Button btnLoad;
        private Button btnClear;
        private Label label4;
        private TextBox textBoxSearchNumber;
        private ListBox listBoxTrains;
        private Label labelStatus;
    }
}
