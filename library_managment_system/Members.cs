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

namespace library_managment_system
{
    public partial class Members : Form
    {
        SqlConnection conn;
        string cs = @"Data Source=DESKTOP-HF7QLOB;Initial Catalog=LibraryDB;Integrated Security=True;Encrypt=False";

        public Members()
        {
            InitializeComponent();
            conn = new SqlConnection(cs);

            LoadMembers();
        }

        private void LoadMembers()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("GetAllMembers", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearFields()
        {
            tbmemberid.Clear();
            tbname.Clear();
            tbemail.Clear();
            tbphone.Clear();
            tbaddress.Clear();
            tbsearch.Clear();

            tbmemberid.Focus();
        }
        private void Members_Load(object sender, EventArgs e)
        {

        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Dashboard db = new Dashboard();
            db.Show();
            this.Hide();

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("AddMember", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(tbmemberid.Text));
                cmd.Parameters.AddWithValue("@Name", tbname.Text);
                cmd.Parameters.AddWithValue("@Email", tbemail.Text);
                cmd.Parameters.AddWithValue("@Phone", tbphone.Text);
                cmd.Parameters.AddWithValue("@Address", tbaddress.Text);

                conn.Open();

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Member Added Successfully!");

                LoadMembers();
                ClearFields();
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                MessageBox.Show(ex.Message);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {

            try
            {

                SqlCommand cmd = new SqlCommand("UpdateMember", conn);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(tbmemberid.Text));
                cmd.Parameters.AddWithValue("@Name", tbname.Text);
                cmd.Parameters.AddWithValue("@Email", tbemail.Text);
                cmd.Parameters.AddWithValue("@Phone", tbphone.Text);
                cmd.Parameters.AddWithValue("@Address", tbaddress.Text);

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                conn.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Member Updated Successfully!");

                    LoadMembers();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Member ID Not Found!");
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                MessageBox.Show(ex.Message);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("DeleteMember", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(tbmemberid.Text));

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                conn.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Member Deleted Successfully!");

                    LoadMembers();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Member ID Not Found!");
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                MessageBox.Show(ex.Message);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SearchMember", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Search", "%" + tbsearch.Text + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                tbmemberid.Text = row.Cells["Member_ID"].Value.ToString();
                tbname.Text = row.Cells["Name"].Value.ToString();
                tbemail.Text = row.Cells["Email"].Value.ToString();
                tbphone.Text = row.Cells["Phone"].Value.ToString();
                tbaddress.Text = row.Cells["Address"].Value.ToString();
            }
        }
    }
}
