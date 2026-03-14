using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quiz1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] cnames = { "chylou", "michael", "lamar", "nick", "pacheco", "gian" };
            foreach (string c in cnames)
            {
                NAMES.Items.Add(c);
            }
        }


        }
    }



