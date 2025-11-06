using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HomeWork
{
    public partial class Form1 : Form
    {
        private int seconds = 10;
        private int milliseconds = 0;
        int n = 0;
        public Form1()
        {
            InitializeComponent();
            timer1.Interval = 10;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (n == 0) { timer1.Start(); }
            if (seconds == 0)
            {
                label2.Text = $"Нажатий {n}";
            }
            else
            {
                n++;
                label2.Text = $"Нажатий {n}";
            }
        }

        private void Reset_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            label1.Text = "Время: 10";
            label2.Text = "Нажатий: 0";
            n = 0;
            seconds = 10;
            milliseconds = 0;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            milliseconds += 15;
            if (milliseconds >= 1000)
            {
                milliseconds = 0;
                seconds--;
            }
            if (seconds < 0)
            {
                seconds = 0;
            }
            label1.Text = $"Время {seconds}";
        }
    }
}
