using System;
using System.Drawing;
using System.IO; // Добавлено!
using System.Windows.Forms;

namespace ПО_Музсервис
{
    public partial class Form2 : Form
    {
        private ListView documentList;
        private RichTextBox documentViewer;

        public Form2()
        {

            //НИКОГДА НЕ ДЕЛАТЬ ДОСТУП ТОЛЬКО ДЛЯ ЧТЕНИЯ!!
            //УБЕДИТЕЛЬНАЯ ПРОСЬБА НЕ ТРОГАТЬ СТИЛИЗАЦИЮ, ПО ПРИЧИНЕ ОФИЦИАЛЬНОГО ОДОБРЕНИЯ СО СТОРОНЫ КОМПАНИИ!!
            //ЕСЛИ ПРОИСХОДЯТ КАКИЕ-ТО РЕДАКТИРОВАНИЯ ПРОСЬБА СОХРАНЯТЬ КОПИЮ ОРИГИНАЛА!!

            InitializeComponent();

            // стилизация формы
            this.BackColor = Color.FromArgb(38, 50, 56); // темно-серый фон
            this.WindowState = FormWindowState.Maximized; // развернуть на весь экран
            this.FormBorderStyle = FormBorderStyle.FixedSingle;   // границы окна
            this.StartPosition = FormStartPosition.CenterScreen; //расположение по центру

            // Верхняя панель с логотипом
            var topPanel = new Panel
            {
                BackColor = Color.FromArgb(66, 75, 82),     // цвет верхней панели
                Dock = DockStyle.Top,                       // расположение сверху
                Height = 150                                // высота панели
            };
            this.Controls.Add(topPanel);

            // Логотип
            var logoPicture = new PictureBox
            {
                ImageLocation = @"C:\Users\Требушний Алексей\OneDrive\Desktop\Музсервис ПО\logo2.png", // путь к лого
                SizeMode = PictureBoxSizeMode.Zoom,
                Width = 100,
                Height = 100,
                Location = new Point(200, 10)
            };
            this.Controls.Add(logoPicture);

            // Панель для кнопок меню справа
            var menuPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Padding = new Padding(10),
                BackColor = Color.Transparent,
                Width = 200
            };
            this.Controls.Add(menuPanel);

            // Кнопка открытия списка документов
            var openListButton = new Button
            {
                Text = "Открыть список",
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Margin = new Padding(0, 0, 0, 10)
            };
            openListButton.Click += OpenListButton_Click;
            menuPanel.Controls.Add(openListButton);

            // Кнопка экспорта файлов
            var exportButton = new Button
            {
                Text = "Экспорт",
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Margin = new Padding(0, 0, 0, 10)
            };
            exportButton.Click += ExportButton_Click;
            menuPanel.Controls.Add(exportButton);

            // Кнопка импорта файлов
            var importButton = new Button
            {
                Text = "Импорт",
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Margin = new Padding(0, 0, 0, 10)
            };
            importButton.Click += ImportButton_Click;
            menuPanel.Controls.Add(importButton);

            // Список документов слева
            this.documentList = new ListView
            {
                View = View.List,
                Dock = DockStyle.Left,
                Width = 200,
                BackColor = Color.FromArgb(48, 57, 66),
                ForeColor = Color.White
            };

            //В поле "Документ1.2.3." необходимо поменять на путь документа который будет на сервере!!!
            documentList.Items.AddRange(new ListViewItem[] { new ListViewItem("Документ 1"), new ListViewItem("Документ 2"), new ListViewItem("Документ 3") });
            documentList.SelectedIndexChanged += DocumentList_SelectedIndexChanged;
            this.Controls.Add(this.documentList);

            // Область просмотра документа занимает всё оставшееся пространство
            this.documentViewer = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.FromArgb(48, 57, 66),
                ForeColor = Color.White,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            this.Controls.Add(this.documentViewer);
        }

        private void OpenListButton_Click(object sender, EventArgs e)
        {
            // Дополнительная логика открытия списка документов здесь
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            // Экспорт текущего документа
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog.FileName, documentViewer.Text);
            }
        }

        private void ImportButton_Click(object sender, EventArgs e)
        {
            // Импорт документа
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                documentViewer.Text = File.ReadAllText(openFileDialog.FileName);
            }
        }

        private void DocumentList_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Отобразить выбранный документ
            if (documentList.SelectedItems.Count > 0)
            {
                string selectedDocument = documentList.SelectedItems[0].Text;
                LoadDocument(selectedDocument);
            }
        }

        private void LoadDocument(string documentName)
        {
            // Пример загрузки содержимого документа
            switch (documentName)
            {
                case "Документ 1":
                    documentViewer.Text = "Содержание Документа 1.";
                    break;
                case "Документ 2":
                    documentViewer.Text = "Содержание Документа 2.";
                    break;
                case "Документ 3":
                    documentViewer.Text = "Содержание Документа 3.";
                    break;
            }
        }
    }
}