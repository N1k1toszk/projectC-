using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace main_project
{
    public partial class Form3 : Form
    {
        public NpgsqlConnection con;
        int id;
        public Form3(NpgsqlConnection con, int id)
        {
            this.con = con;
            InitializeComponent();
            this.id = id;

        }
        public Form3(NpgsqlConnection con, int id, string nameC, string adress, string number)
        {
            InitializeComponent();
            textBox1.Text = nameC;
            textBox2.Text = adress;
            textBox3.Text = number;
            this.con = con;
            this.id = id;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (id == -1)
            {

                try
                {
                    NpgsqlCommand command = new NpgsqlCommand("INSERT INTO product(name,adress,number) VALUES (:name,:adress,:number)", con);
                    command.Parameters.AddWithValue("name", textBox1.Text);
                    command.Parameters.AddWithValue("adress", textBox2.Text);
                    command.Parameters.AddWithValue("number", textBox3.Text);
                    command.ExecuteNonQuery();
                    Close();
                }
                catch { }
            }
            else
            {
                try
                {
                    NpgsqlCommand command = new NpgsqlCommand("UPDATE Product SET name=:name,adress=:adress,number=:number WHERE ID=:id", con);
                    command.Parameters.AddWithValue("id", id);
                    command.Parameters.AddWithValue("name", textBox1.Text);
                    command.Parameters.AddWithValue("adress", textBox2.Text);
                    command.Parameters.AddWithValue("number", textBox3.Text);
                    command.ExecuteNonQuery();
                    Close();
                }
                catch { }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
