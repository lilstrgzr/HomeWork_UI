using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExtendUI
{
    public partial class Form1 : Form
    {
        List<UserInput> userInputs;
        int x;
        int y;
        int x2;
        int y2;
        int xMR;
        int yMR;
        Rectangle area;
        AddUIForm dialogForm;

        // Для навигации
        private DataTable elementsTable;
        private int currentIndex = 0;

        public Form1()
        {
            InitializeComponent();
            userInputs = null;
            x = 90;
            y = 90;
            this.Text = "Uxtended User Interface";
            dialogForm = new AddUIForm();
            dialogForm.Hide();
            userInputs = new List<UserInput>();

            // Инициализация БД
            DatabaseManager.InitializeDatabase();
            LoadElementsFromDB();
        }

        private void LoadElementsFromDB()
        {
            elementsTable = DatabaseManager.GetAllElements();
            UpdateNavigationLabel();
        }

        private void UpdateNavigationLabel()
        {
            if (elementsTable.Rows.Count > 0 && currentIndex >= 0 && currentIndex < elementsTable.Rows.Count)
            {
                lblNavigation.Text = $"{currentIndex + 1}/{elementsTable.Rows.Count}";
            }
            else
            {
                lblNavigation.Text = "0/0";
            }
        }

        private Point ChoicePosition()
        {
            string tmp = this.Text;
            this.Text = "Выберите место добавления";
            Cursor.Position = new Point(this.Location.X + 80, this.Location.Y + 80); ;
            Point result = new Point(xMR, yMR);
            this.Text = tmp;
            return result;
        }

        private void btnAddUI_Click(object sender, EventArgs e)
        {
            dialogForm.ResetForm();
            dialogForm.Show();
            dialogForm.Focus();
            Point point = ChoicePosition();

            if (!dialogForm.IsUserInput())
            {
                return;
            }

            // Проверяем доступность позиции
            Rectangle testArea = new Rectangle(point, new Size(200, 80));
            if (!UserInput.IsPositionAvailable(testArea))
            {
                MessageBox.Show("Элементы пересекаются! Выберите другое место.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UserInput userInput = new UserInput($"Test_{userInputs.Count}", point);

            // Сохраняем в БД
            DatabaseManager.SaveElement(userInput);

            // Добавляем на форму
            userInput.addToForm(this);
            userInputs.Add(userInput);

            // Обновляем навигацию
            LoadElementsFromDB();

            this.Text = "Uxtended User Interface";
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                x = e.X;
                y = e.Y;
            }
            if (e.Button == MouseButtons.Right)
            {
                xMR = e.X;
                yMR = e.Y;
                this.Text = $"Добавить элемент управления в {xMR}:{yMR} ?";
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            List<UserInput> deleteUI = new List<UserInput>();
            x2 = e.X;
            y2 = e.Y;
            int xLeft, yUp;
            int width = Math.Abs(x - x2);
            int height = Math.Abs(y - y2);

            xLeft = x < x2 ? x : x2;
            yUp = y < y2 ? y : y2;
            area = new Rectangle(xLeft, yUp, width, height);
            string foundElements = string.Empty;

            foreach (UserInput item in userInputs)
            {
                if (area.IntersectsWith(item.Area))
                {
                    foundElements += item.NameElement + "\n";
                    deleteUI.Add(item);
                }
            }

            if (!string.IsNullOrEmpty(foundElements))
            {
                if (MessageBox.Show($"Удалить следующие элементы?\n{foundElements}",
                    "Удалить элементы",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question)
                    == DialogResult.Yes)
                {
                    for (int i = 0; i < deleteUI.Count; i++)
                    {
                        userInputs.Remove(deleteUI[i]);
                        deleteUI[i].RemoveFromForm(this);
                    }

                    // Перезагружаем навигацию
                    LoadElementsFromDB();
                }
            }
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            // Оставляем пустым или добавьте свою логику
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (elementsTable.Rows.Count == 0) return;

            currentIndex--;
            if (currentIndex < 0) currentIndex = elementsTable.Rows.Count - 1;

            ShowCurrentElement();
            UpdateNavigationLabel();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (elementsTable.Rows.Count == 0) return;

            currentIndex++;
            if (currentIndex >= elementsTable.Rows.Count) currentIndex = 0;

            ShowCurrentElement();
            UpdateNavigationLabel();
        }

        private void ShowCurrentElement()
        {
            if (elementsTable.Rows.Count == 0 || currentIndex < 0 || currentIndex >= elementsTable.Rows.Count)
                return;

            var row = elementsTable.Rows[currentIndex];

            // Очищаем текущие элементы
            foreach (UserInput ui in userInputs)
            {
                ui.RemoveFromForm(this);
            }
            userInputs.Clear();
            UserInput.ClearAll();

            // Создаем и показываем выбранный элемент
            Point point = new Point(Convert.ToInt32(row["PositionX"]),
                                  Convert.ToInt32(row["PositionY"]));

            // Создаем элементы управления
            Label lab = new Label();
            TextBox tb = new TextBox();
            lab.Text = row["Name"].ToString();
            tb.Text = row["Content"].ToString();

            UserInput userInput = new UserInput($"Element_{currentIndex}", lab, tb);
            userInput.addToForm(this);
            userInputs.Add(userInput);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}