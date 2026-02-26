using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Level1
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string[] parts = textBox1.Text.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2) { MessageBox.Show("Нужно минимум 2 числа!"); return; }
                int[] array = new int[parts.Length];
                for (int i = 0; i < parts.Length; i++) array[i] = int.Parse(parts[i]);
                int lastElement = array[array.Length - 1];
                for (int i = array.Length - 1; i > 0; i--)
                {
                    array[i] = array[i - 1];
                }
                array[0] = lastElement;

                label2.Text = $"Результат: {string.Join(", ", array)}";
            }
            catch { MessageBox.Show("Ошибка ввода"); }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Form6().Show();
            this.Close();
        }
    }
}
