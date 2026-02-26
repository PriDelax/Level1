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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] array = new int[15];
            Random rand = new Random();
            int evenCount = 0;
            int oddCount = 0;
            for (int i = 0; i < 15; i++)
            {
                array[i] = rand.Next(10, 51);
            }
            foreach (int num in array)
            {
                if (num % 2 == 0) evenCount++;
                else oddCount++;
            }

            label1.Text = $"Массив: {string.Join(", ", array)}\n" +
                             $"Четных: {evenCount}\nНечетных: {oddCount}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Form4().Show();
            this.Close();
        }
    }
}
