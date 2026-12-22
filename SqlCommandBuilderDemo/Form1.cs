using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ContactApp
{
    // Contact Book - SqlCommandBuilder example
    // The ONLY SQL we write is:  SELECT * FROM contact
    // SqlCommandBuilder creates INSERT, UPDATE and DELETE for us automatically.
    public class Form1 : Form
    {
        // ---------- Controls (built in code so there is no Designer file) ----------
        TextBox textBoxId = new TextBox();
        TextBox textBoxName = new TextBox();
        TextBox textBoxMobile = new TextBox();
        Button buttonInsert = new Button();
        Button buttonUpdate = new Button();
        Button buttonDelete = new Button();
        DataGridView dataGridViewContact = new DataGridView();

        // ---------- ADO.NET objects ----------
        // If your SQL Server is SQL Express, change (local) to .\SQLEXPRESS
        string connectionString =
            "Data Source=(local);Initial Catalog=ContactDB;Integrated Security=SSPI";

        SqlConnection con;
        SqlDataAdapter adapter;
        SqlCommandBuilder builder;
        DataTable table;

        public Form1()
        {
            BuildForm();
            con = new SqlConnection(connectionString);
            LoadData();
        }

        // ---------- Step 1: SELECT + Fill ----------
        void LoadData()
        {
            try
            {
                // 1) the adapter only needs a SELECT statement
                adapter = new SqlDataAdapter("SELECT * FROM contact", con);

                // 2) the builder looks at the adapter's SELECT and
                //    generates INSERT, UPDATE and DELETE automatically
                builder = new SqlCommandBuilder(adapter);

                // 3) fill a DataTable (connection opens and closes by itself)
                table = new DataTable();
                adapter.Fill(table);

                // 4) show it in the grid
                dataGridViewContact.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load data:\n" + ex.Message);
            }
        }

        // ---------- Step 2: INSERT ----------
        void buttonInsert_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(textBoxId.Text, out id))
            {
                MessageBox.Show("ID must be a number.");
                return;
            }

            try
            {
                // add a new row to the LOCAL DataTable
                table.Rows.Add(id, textBoxName.Text, textBoxMobile.Text);

                // send the change to the database (builder's INSERT is used)
                adapter.Update(table);

                MessageBox.Show("Contact inserted.");
                ClearBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert failed:\n" + ex.Message);
                LoadData(); // reload so the table matches the database again
            }
        }

        // ---------- Step 3: UPDATE ----------
        void buttonUpdate_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(textBoxId.Text, out id))
            {
                MessageBox.Show("Select a contact first.");
                return;
            }

            try
            {
                DataRow row = FindRow(id);
                if (row == null)
                {
                    MessageBox.Show("No contact with that ID.");
                    return;
                }

                // change the row in the LOCAL DataTable
                row["NAME"] = textBoxName.Text;
                row["MOBILE"] = textBoxMobile.Text;

                // send the change to the database (builder's UPDATE is used)
                adapter.Update(table);

                MessageBox.Show("Contact updated.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed:\n" + ex.Message);
                LoadData();
            }
        }

        // ---------- Step 4: DELETE ----------
        void buttonDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(textBoxId.Text, out id))
            {
                MessageBox.Show("Select a contact first.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this contact?",
                "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes) return;

            try
            {
                DataRow row = FindRow(id);
                if (row == null)
                {
                    MessageBox.Show("No contact with that ID.");
                    return;
                }

                row.Delete();           // mark the row as deleted locally
                adapter.Update(table);  // builder's DELETE is used

                MessageBox.Show("Contact deleted.");
                ClearBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed:\n" + ex.Message);
                LoadData();
            }
        }

        // ---------- Helpers ----------
        // Find the row that has this ID (ignores rows already deleted)
        DataRow FindRow(int id)
        {
            foreach (DataRow row in table.Rows)
            {
                if (row.RowState != DataRowState.Deleted && (int)row["ID"] == id)
                    return row;
            }
            return null;
        }

        // Click a row in the grid -> its values go into the text boxes
        void dataGridViewContact_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow r = dataGridViewContact.Rows[e.RowIndex];
            textBoxId.Text = Convert.ToString(r.Cells["ID"].Value);
            textBoxName.Text = Convert.ToString(r.Cells["NAME"].Value);
            textBoxMobile.Text = Convert.ToString(r.Cells["MOBILE"].Value);
        }

        void ClearBoxes()
        {
            textBoxId.Clear();
            textBoxName.Clear();
            textBoxMobile.Clear();
        }

        // ---------- Build the screen ----------
        void BuildForm()
        {
            Text = "Contact Book - SqlCommandBuilder Demo";
            ClientSize = new Size(560, 420);
            StartPosition = FormStartPosition.CenterScreen;

            AddLabel("ID:", 20, 23);
            AddLabel("Name:", 20, 58);
            AddLabel("Mobile:", 20, 93);

            textBoxId.SetBounds(90, 20, 200, 25);
            textBoxName.SetBounds(90, 55, 200, 25);
            textBoxMobile.SetBounds(90, 90, 200, 25);

            buttonInsert.Text = "Insert";
            buttonUpdate.Text = "Update";
            buttonDelete.Text = "Delete";
            buttonInsert.SetBounds(330, 20, 100, 30);
            buttonUpdate.SetBounds(330, 55, 100, 30);
            buttonDelete.SetBounds(330, 90, 100, 30);

            buttonInsert.Click += buttonInsert_Click;
            buttonUpdate.Click += buttonUpdate_Click;
            buttonDelete.Click += buttonDelete_Click;

            dataGridViewContact.SetBounds(20, 140, 520, 260);
            dataGridViewContact.ReadOnly = true;
            dataGridViewContact.AllowUserToAddRows = false;
            dataGridViewContact.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewContact.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewContact.CellClick += dataGridViewContact_CellClick;

            Controls.Add(textBoxId);
            Controls.Add(textBoxName);
            Controls.Add(textBoxMobile);
            Controls.Add(buttonInsert);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonDelete);
            Controls.Add(dataGridViewContact);
        }

        void AddLabel(string text, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.Location = new Point(x, y);
            Controls.Add(l);
        }
    }
}
