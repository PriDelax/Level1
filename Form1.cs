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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string[] parts = textBox1.Text.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 10)
                {
                    MessageBox.Show("Пожалуйста, введите ровно 10 чисел.");
                    return;
                }

                int[] array = new int[10];
                int sum = 0;

                for (int i = 0; i < 10; i++)
                {
                    array[i] = int.Parse(parts[i]);
                    sum += array[i];
                }

                label2.Text = $"Сумма элементов: {sum}";
            }
            catch
            {
                MessageBox.Show("Ошибка ввода. Проверьте числа.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Form2().Show();
            this.Hide();
        }
    }
}
