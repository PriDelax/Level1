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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text;
            int n;
            if (!int.TryParse(input, out n))
            {
                MessageBox.Show("Пожалуйста, введите целое число!");
                return;
            }
            if (n <= 0)
            {
                MessageBox.Show("Размер массива должен быть больше 0!");
                return;
            }
            int[] array = new int[n];
            Random rand = new Random();
            int maxVal = int.MinValue; 
            int minVal = int.MaxValue; 
            int maxIdx = 0;
            int minIdx = 0;
            for (int i = 0; i < n; i++)
            {
                array[i] = rand.Next(1, 101);
                if (array[i] > maxVal)
                {
                    maxVal = array[i];
                    maxIdx = i;
                }
                if (array[i] < minVal)
                {
                    minVal = array[i];
                    minIdx = i;
                }
            }
            label2.Text = $"Массив: {string.Join(", ", array)}\n" +
                             $"Макс: {maxVal} (индекс {maxIdx})\n" +
                             $"Мин: {minVal} (индекс {minIdx})";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Form3().Show();
            this.Close();
        }
    }
}
