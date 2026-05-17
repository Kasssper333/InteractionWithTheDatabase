using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace laba4
{
    public partial class Form1 : Form
    {
        MySqlConnection conn;
        MySqlDataAdapter adapter;
        DataTable tableData;
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            conn = new MySqlConnection("server=localhost;user=root;database=database4;password=root;");

            comboBox1.Items.Add("workers");
            comboBox1.Items.Add("shows");
            comboBox1.Items.Add("tour_schedule");
            comboBox1.Items.Add("troupes");
            comboBox1.Items.Add("programs");

            dataGridView1.AllowUserToAddRows = true;
            dataGridView1.AllowUserToDeleteRows = true;
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string table = comboBox1.SelectedItem.ToString();
                string query = "SELECT * FROM " + table;

                adapter = new MySqlDataAdapter(query, conn);
                tableData = new DataTable();
                adapter.Fill(tableData);

                dataGridView1.DataSource = tableData;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);
                adapter.Update(tableData);

                MessageBox.Show("Сохранено!");

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
