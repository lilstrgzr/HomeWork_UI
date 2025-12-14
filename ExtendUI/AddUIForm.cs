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
    public partial class AddUIForm : Form
    {
        private bool choice;
        public static string NameItem { get; private set; }

        public AddUIForm()
        {
            InitializeComponent();
            rbUserInput.Checked = true;
            choice = true;
            tbNameItem.Text = "Новый элемент";
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbNameItem.Text))
            {
                MessageBox.Show("Введите имя элемента!", "Ошибка!!!!",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NameItem = tbNameItem.Text.Trim();
            this.Hide();
        }

        public void ResetForm()
        {
            tbNameItem.Text = "Новый элемент";
            rbUserInput.Checked = true;
        }

        public bool IsUserInput()
        {
            if (rbAddFile.Checked)
            {
                choice = false;
            }
            else
            {
                choice = true;
            }
            return choice;
        }
    }
}