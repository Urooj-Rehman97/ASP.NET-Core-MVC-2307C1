using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Send_student_Details
{
    public partial class Form1 : Form

    {
        public static string name;
        public static string batch;
        public static string semester;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
         

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != ""){
                name = textBox1.Text;
                batch = textBox2.Text;
                semester = textBox3.Text;
                Form2 f2 = new Form2();
                f2.Show();
            }
            else
            {
                MessageBox.Show("Please fill all the fields...");
            }
            
        }
    }
}

