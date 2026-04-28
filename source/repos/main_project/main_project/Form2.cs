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
    public partial class Form2 : Form
    {
        public NpgsqlConnection con;
        int id;
        public Form2(NpgsqlConnection con, int id)
        {
            this.con = con;
            InitializeComponent();
            this.id = id;

        }
       public Form2(NpgsqlConnection con, int id,string nameP,string ed)
        {
            InitializeComponent();
            textBox1.Text = nameP;
            textBox2.Text = ed;
            this.con = con;
            this.id = id;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (id == -1)
            {

                try
                {
                    NpgsqlCommand command = new NpgsqlCommand("INSERT INTO product(name,ed) VALUES (:name,:ed)", con);
                    command.Parameters.AddWithValue("name", textBox1.Text);
                    command.Parameters.AddWithValue("ed", textBox2.Text);
                    command.ExecuteNonQuery();
                    Close();
                }
                catch { }
                }
            else
            {
                try
                {
                    NpgsqlCommand command = new NpgsqlCommand("UPDATE Product SET name=:name,ed=:ed WHERE ID=:id", con);
                    command.Parameters.AddWithValue("id", id);
                    command.Parameters.AddWithValue("name", textBox1.Text);
                    command.Parameters.AddWithValue("ed", textBox2.Text);
                    command.ExecuteNonQuery();
                    Close();
                }
                catch { }
            }
            }
        public void AddToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }
        private void DeleteToolStripMenuItem_Click(object sender,EventArgs e)
        {
           
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
