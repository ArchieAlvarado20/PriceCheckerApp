using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace PriceCheck
{
    public partial class Form2 : Form
    {
        SqlConnection cn;
        SqlCommand cm;
        SqlDataReader dr;
        Class1 clscon = new Class1();
        Form1 f1;
        public Form2(Form1 frm1)
        {
            InitializeComponent();
            cn = new SqlConnection(clscon.dbconnect());
            f1 = frm1;
        }
        public void Clear()
        {
            txtBarcode.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
            txtItemCost.Clear();
    
        }
      
        private void txtItemCost_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnUpdate.PerformClick();
                btnSave.PerformClick();

            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {

                if ((txtBarcode.Text == string.Empty) ||
                   (txtDescription.Text == string.Empty) ||
                   (txtItemCost.Text == string.Empty) ||
                   (txtPrice.Text == string.Empty))



                {
                    MessageBox.Show("Warning: Required Empty Field!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                cn.Open();
                cm = new SqlCommand("update tblCheck set description= '" + txtDescription.Text + "',cost= '" + txtItemCost.Text + "',price= '" + txtPrice.Text + "'where barcode like '" + txtBarcode.Text + "'", cn);
                cm.ExecuteNonQuery();
                cn.Close();
                MessageBox.Show("Item has been successfully updated.", "Product Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Clear();
                f1.LoadRecords();
                this.Dispose();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show("Warning: " + ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {

                if ((txtBarcode.Text == string.Empty) ||
                   (txtDescription.Text == string.Empty) ||
                   (txtItemCost.Text == string.Empty) ||
                   (txtPrice.Text == string.Empty))

                {
                    MessageBox.Show("Warning: Required Empty Field!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                cn.Open();
                cm = new SqlCommand("insert into tblCheck(barcode,description,cost,price)values('" + txtBarcode.Text + "','" + txtDescription.Text + "','" + double.Parse(txtItemCost.Text) + "','" + double.Parse(txtPrice.Text) + "')", cn);
                cm.ExecuteNonQuery();
                cn.Close();
                MessageBox.Show("Record has been successfully saved.", "Employee Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Clear();
                f1.LoadRecords();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show("Warning: " + ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnUpdate_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode ==  Keys.Enter)
            {
                btnUpdate.PerformClick();
            }
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnUpdate.PerformClick();
            }
        }

        private void txtDescription_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnUpdate.PerformClick();
            }
        }

        private void txtPrice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnUpdate.PerformClick();
                btnSave.PerformClick();
            }
        }

      
    }
}
