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

namespace Employeeinfo
{
    public partial class Form1 : Form
    {
        string connstring = "data source=DESKTOP-VL4NNCD\\SQLEXPRESS;initial catalog=Universitys;integrated security=true";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection(connstring);
                string query = "select * from Students";
                SqlDataAdapter data = new SqlDataAdapter(query, conn);
                DataSet ds = new DataSet();
                data.Fill(ds);
                dtaviewdisplay.DataSource=ds.Tables[0];
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection(connstring);
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "insert into Students Values(@stdID, @fullname, @Age, @mobile)", conn
                    );
                cmd.Parameters.AddWithValue("@stdID", txtid.Text);
                cmd.Parameters.AddWithValue("@fullname", txtname.Text);
                cmd.Parameters.AddWithValue("@Age", txtage.Text);
                cmd.Parameters.AddWithValue("@mobile", txtmobile.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inserted successgully");
                conn.Close();
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection(connstring);
                conn.Open();
                SqlCommand cmd = new SqlCommand("update Students "+
                    "set stdID=@stdID, Fullname=@Fullname, Age=@Age, mobile=@mobile " +
                    "where stdID= @stdID"
                    , conn

                    );
                cmd.Parameters.AddWithValue("@stdID", txtid.Text);
                cmd.Parameters.AddWithValue("@Fullname", txtname.Text);
                cmd.Parameters.AddWithValue("@Age", txtage.Text);
                cmd.Parameters.AddWithValue("@mobile", txtmobile.Text);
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
            }catch( Exception ex )
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection(connstring);

                SqlCommand cmd = new SqlCommand("delete from Students where stdID = @stdID", conn);
                cmd.Parameters.AddWithValue("@stdID", txtid.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("deleted successfully!");
                txtid.Clear();
                txtname.Clear();
                txtage.Clear();
                txtmobile.Clear();
            }catch( Exception ex )
            {
                MessageBox.Show (ex.Message);
            }
        }
    }
}
