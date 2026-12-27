using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BankAssignment
{
    public partial class Form1 : Form
    {
        string cs = @"Server=DESKTOP-5BQOC3K\SQLEXPRESS;Database=Bank;Integrated Security=True;";

        public Form1()
        {
            InitializeComponent();

            txtAccountID.ReadOnly = true;

            Load += Form1_Load;
            btnSave.Click += btnSave_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnCount.Click += btnCount_Click;
            btnLoad.Click += btnLoad_Click;

            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        // FORM LOAD
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadAccounts();
        }

        // DISPLAY DATA
        private void LoadAccounts()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Accounts", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        // SAVE BUTTON
        private void btnSave_Click(object sender, EventArgs e)
        {
            int deposit;

            if (string.IsNullOrWhiteSpace(txtAccountName.Text) ||
                !int.TryParse(txtDeposit.Text, out deposit) ||
                deposit <= 0)
            {
                MessageBox.Show("Enter a name and deposit greater than 0.");
                return;
            }

            DateTime date = DateTime.Today;

            if (txtDataCreated.Text.Trim() != "" &&
                !DateTime.TryParse(txtDataCreated.Text, out date))
            {
                MessageBox.Show("Invalid date.");
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"INSERT INTO Accounts
                    (FullName, Deposit, DateOffCreateAccount)
                    VALUES (@name, @deposit, @date)";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@name", txtAccountName.Text.Trim());
                cmd.Parameters.AddWithValue("@deposit", deposit);
                cmd.Parameters.Add("@date", SqlDbType.Date).Value = date;

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Saved successfully.");
            LoadAccounts();
            ClearFields();
        }

        // UPDATE BUTTON
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id, deposit;

            if (!int.TryParse(txtAccountID.Text, out id))
            {
                MessageBox.Show("Select an account first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAccountName.Text) ||
                !int.TryParse(txtDeposit.Text, out deposit) ||
                deposit <= 0)
            {
                MessageBox.Show("Enter a name and valid deposit.");
                return;
            }

            DateTime date = DateTime.Today;

            if (txtDataCreated.Text.Trim() != "" &&
                !DateTime.TryParse(txtDataCreated.Text, out date))
            {
                MessageBox.Show("Invalid date.");
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = @"UPDATE Accounts
                    SET FullName=@name,
                        Deposit=@deposit,
                        DateOffCreateAccount=@date
                    WHERE AccountID=@id";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@name", txtAccountName.Text.Trim());
                cmd.Parameters.AddWithValue("@deposit", deposit);
                cmd.Parameters.Add("@date", SqlDbType.Date).Value = date;
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Updated successfully.");
            LoadAccounts();
            ClearFields();
        }

        // DELETE BUTTON
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(txtAccountID.Text, out id))
            {
                MessageBox.Show("Select an account first.");
                return;
            }

            if (MessageBox.Show("Delete this account?", "Confirm",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = "DELETE FROM Accounts WHERE AccountID=@id";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Deleted successfully.");
            LoadAccounts();
            ClearFields();
        }

        // CLEAR BUTTON
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtAccountID.Clear();
            txtAccountName.Clear();
            txtDeposit.Clear();
            txtDataCreated.Clear();
            dataGridView1.ClearSelection();
            txtAccountName.Focus();
        }

        // TOTAL COUNT BUTTON
        private void btnCount_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = "SELECT COUNT(*) FROM Accounts";

                SqlCommand cmd = new SqlCommand(sql, con);

                con.Open();

                lblDisplayCount.Text = cmd.ExecuteScalar().ToString();
            }
        }

        // LOAD RECORDS BUTTON
        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Accounts", con);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        // DATAGRIDVIEW ROW CLICK
        private void dataGridView1_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            if (row.IsNewRow) return;

            txtAccountID.Text = row.Cells["AccountID"].Value.ToString();
            txtAccountName.Text = row.Cells["FullName"].Value.ToString();
            txtDeposit.Text = row.Cells["Deposit"].Value.ToString();

            txtDataCreated.Text = Convert.ToString(
                row.Cells["DateOffCreateAccount"].Value);
        }
    }
}