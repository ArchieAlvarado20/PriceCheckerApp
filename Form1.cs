using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;


namespace PriceCheck
{
    public partial class Form1 : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        Class1 clscon = new Class1();
        String price;
        string _barcode, _description, _cost, _price;

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            int i = dataGridView1.CurrentRow.Index;
            _barcode = dataGridView1[1, i].Value.ToString();
            _description = dataGridView1[2, i].Value.ToString();
            _cost = dataGridView1[3, i].Value.ToString();
            _price = dataGridView1[4, i].Value.ToString();


        }
        public Form1()
        {
            InitializeComponent();
            cn = new SqlConnection(clscon.dbconnect());
            LoadRecords();

        }


       
        public void LoadRecords()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from tblCheck order by barcode,description,cost,price", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i += 1;
                dataGridView1.Rows.Add(i,dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString());

            }

            dr.Close();
            cn.Close();
        }

        private void btnAdd_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if(txtSearch.Text.Length > 0)
            {
                txtBarcode.Clear();
            }
            Search();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2(this);
            frm.btnUpdate.Visible = false;
            frm.ShowDialog();
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                txtBarcode.Clear();
            }
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                txtSearch.Clear();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {
            if (txtBarcode.Text.Length > 0)
            {
                txtSearch.Clear();
            }
            Search();
        }

        public void Search()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from tblCheck where description like '%" + txtSearch.Text + "%' and barcode like '%" + txtBarcode.Text + "%' ", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dataGridView1.Rows.Add(i, dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString());
                
            }

            dr.Close();
            cn.Close();
            


        }
       

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (colName == "colEdit")
            {
                Form2 frm = new Form2(this);
                frm.btnSave.Visible = false;
                frm.btnUpdate.Enabled = true;
                frm.txtBarcode.Enabled = false;
                frm.txtDescription.Enabled = false;
                frm.txtBarcode.Text = _barcode;
                frm.txtDescription.Text = _description;
                frm.txtItemCost.Text = _cost;
                frm.txtPrice.Text = _price;
                frm.lblBanner.Text = "Update Records";
                frm.txtItemCost.TabIndex = 0;
                frm.ShowDialog();
                
                LoadRecords();
            }
            else if (colName == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("delete from tblCheck where barcode like'" + dataGridView1[1, e.RowIndex].Value.ToString() + "'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Brand has been successfully deleted.", "POS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRecords();
                }





            }


        }
    }
}


