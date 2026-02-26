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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string[] parts = textBox1.Text.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 10) { MessageBox.Show("Нужно 10 чисел!"); return; }
                int[] array = new int[10];
                for (int i = 0; i < 10; i++) array[i] = int.Parse(parts[i]);
                bool[] counted = new bool[10];
                string output = "";
                for (int i = 0; i < 10; i++)
                {
                    if (counted[i]) continue;
                    int count = 0;
                    for (int j = 0; j < 10; j++)
                    {
                        if (array[i] == array[j])
                        {
                            count++;
                            counted[j] = true; 
                        }
                    }
                    output += $"Число {array[i]} встречается {count} раз(а)\n";
                }

                label2.Text = output;
            }
            catch { MessageBox.Show("Ошибка ввода"); }
        }
    }
}
