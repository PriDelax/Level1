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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string[] parts = textBox1.Text.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 5) { MessageBox.Show("Нужно 5 чисел!"); return; }
                int[] original = new int[5];
                for (int i = 0; i < 5; i++) original[i] = int.Parse(parts[i]);
                int[] reversed = new int[5];
                for (int i = 0; i < 5; i++)
                {
                    reversed[i] = original[4 - i];
                }

                label2.Text = $"Исходный: {string.Join(", ", original)}\n" +
                                 $"Обратный: {string.Join(", ", reversed)}";
            }
            catch { MessageBox.Show("Ошибка ввода"); }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Form5().Show();
            this.Close();
        }
    }
}
