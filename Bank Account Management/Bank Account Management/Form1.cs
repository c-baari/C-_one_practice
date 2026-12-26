using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Account_Management
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        static string stringConn = "data source=DESKTOP-VL4NNCD\\SQLEXPRESS;initial catalog=BankManagement;integrated security=true ";

        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                //insertion 
                SqlConnection conn = new SqlConnection(stringConn);
                conn.Open();

                string query;
                if (txtdate.Text == "")
                {
                   
                    query = "insert into BankAccount(Accname, deposite, dateCreated) " +
                            "values(@Accname, @deposite, GETDATE())";
                }
                else
                {
                   
                    query = "insert into BankAccount(Accname, deposite, dateCreated) " +
                            "values(@Accname, @deposite, @dateCreated)";
                }

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@Accname", txtname.Text);
                command.Parameters.AddWithValue("@deposite", txtdeposite.Text);

                if (txtdate.Text != "")
                {
                    command.Parameters.AddWithValue("@dateCreated", txtdate.Text);
                }

                command.ExecuteNonQuery();
                MessageBox.Show("data is been inserted successfully");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnread_Click(object sender, EventArgs e)
        {
            try
            {
                //reading data
                SqlConnection conn = new SqlConnection(stringConn);
                string query = "select * from BankAccount";
                SqlDataAdapter data = new SqlDataAdapter(query, conn);
                DataSet ds = new DataSet();
                data.Fill(ds);
                dataGridView1.DataSource=ds.Tables[0];
            }catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                //update
                SqlConnection conn = new SqlConnection(stringConn);
                conn.Open();
                string query = "update BankAccount " +
                                "set Accname = @Accname, " +
                                "deposite=@deposite, dateCreated=@dateCreated " +
                                "where Accid = @Accid";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Accid", txtid.Text);
                cmd.Parameters.AddWithValue("@Accname", txtname.Text);
                cmd.Parameters.AddWithValue("@deposite", txtdeposite.Text);
                cmd.Parameters.AddWithValue("@dateCreated", txtdate.Text);

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("data is updated");
                }
                else
                {
                    MessageBox.Show("data was not found");
                }
                conn.Close();
            }catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                //delete
                SqlConnection conn = new SqlConnection(stringConn);
                SqlCommand cmd = new SqlCommand(
                    "delete from BankAccount where Accid = @Accid", conn
                    );
                cmd.Parameters.AddWithValue("@Accid", txtid.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("data was deleted");
                txtid.Clear();
                txtname.Clear();
                txtdeposite.Clear();
                txtdate.Clear();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtid.Clear();
            txtname.Clear();
            txtdeposite.Clear();
            txtdate.Clear();
            

        }

        private void btntotal_Click(object sender, EventArgs e)
        {
            try
            {
                //count
                SqlConnection connection = new SqlConnection(stringConn);
                SqlCommand cmd = new SqlCommand("select count(*) from BankAccount", connection);
                connection.Open();
                int count = (int)cmd.ExecuteScalar();
                lblcount.Text = "total accounts: " + count.ToString();
                connection.Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
