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
    public partial class Books : Form
    {
        SqlConnection conn;
        string cs = @"Data Source=DESKTOP-HF7QLOB;Initial Catalog=LibraryDB;Integrated Security=True;Encrypt=False";

        public Books()
        {
            InitializeComponent();
            conn = new SqlConnection(cs);
            tbadminid.Text = Session.AdminID.ToString();
            tbadminid.ReadOnly = true;


            LoadBooks();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                tbbookid.Text = row.Cells["Book_ID"].Value.ToString();
                tbisbn.Text = row.Cells["ISBN"].Value.ToString();
                tbadminid.Text = Session.AdminID.ToString();
                tbtitle.Text = row.Cells["Title"].Value.ToString();
                tbauthor.Text = row.Cells["Author"].Value.ToString();
                tbcategory.Text = row.Cells["Category"].Value.ToString();
                tbquantity.Text = row.Cells["Quantity"].Value.ToString();
            }
        }
        
        private void btnback_Click(object sender, EventArgs e)
        {
            Dashboard db = new Dashboard();
            db.Show();
            this.Hide();

        }

        private void ClearFields()
        {
            tbbookid.Clear();
            tbisbn.Clear();
            tbadminid.Text = Session.AdminID.ToString();
            tbtitle.Clear();
            tbauthor.Clear();
            tbcategory.Clear();
            tbquantity.Clear();
            tbsearch.Clear();

            tbbookid.Focus();
        }
        private void LoadBooks()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("GetAllBooks", conn);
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
        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

         private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("AddBook", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BookID", Convert.ToInt32(tbbookid.Text));
                cmd.Parameters.AddWithValue("@ISBN", tbisbn.Text);

                // Automatically get logged-in Admin ID
                cmd.Parameters.AddWithValue("@AdminID", Session.AdminID);

                cmd.Parameters.AddWithValue("@Title", tbtitle.Text);
                cmd.Parameters.AddWithValue("@Author", tbauthor.Text);
                cmd.Parameters.AddWithValue("@Category", tbcategory.Text);
                cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(tbquantity.Text));

                conn.Open();

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Book Added Successfully!");

                LoadBooks();
                ClearFields();

                // Show Admin ID again after clearing
                tbadminid.Text = Session.AdminID.ToString();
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
                SqlCommand cmd = new SqlCommand("DeleteBook", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BookID", Convert.ToInt32(tbbookid.Text));

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                conn.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Book Deleted Successfully!");

                    LoadBooks();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Book ID Not Found!");
                }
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
                SqlCommand cmd = new SqlCommand("UpdateBook", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BookID", Convert.ToInt32(tbbookid.Text));
                cmd.Parameters.AddWithValue("@ISBN", tbisbn.Text);
                cmd.Parameters.AddWithValue("@AdminID", Convert.ToInt32(tbadminid.Text));
                cmd.Parameters.AddWithValue("@Title", tbtitle.Text);
                cmd.Parameters.AddWithValue("@Author", tbauthor.Text);
                cmd.Parameters.AddWithValue("@Category", tbcategory.Text);
                cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(tbquantity.Text));

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                conn.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Book Updated Successfully!");
                    LoadBooks();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Book ID Not Found!");
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                MessageBox.Show(ex.Message);
            }
        }

       
        private void btnsearch_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SearchBook", conn);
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
    }
}
