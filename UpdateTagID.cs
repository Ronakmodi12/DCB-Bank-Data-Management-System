using RBI_DataEntry;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DCB_Bank
{
    public partial class UpdateTagID : Form
    {
        private Manager mgr = new Manager();
        public UpdateTagID()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void RefreshDataGridViewFileNo()
        {
            try
            {
                /*//this.dataGridView1.Rows.Clear();
                //string str = string.Concat("SELECT * from tbl_Registration where FileNo ='", this.txtFileNo.Text.Trim(), "'");
                //DataTable dt = this.mgr.ExecuteQuery(str, "GetData").Tables[0];
                //for (int i = 0; i < dt.Rows.Count; i++)
                //{
                //    this.dataGridView1.Rows.Add();
                //    if (!dt.Rows[i]["TagId"].ToString().Equals(""))
                //    {
                //        this.dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.Green;
                //    }
                //    else
                //    {
                //        this.dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                //    }
                //    this.dataGridView1.Rows[i].Cells[0].Value = dt.Rows[i]["Id"].ToString();
                //    this.dataGridView1.Rows[i].Cells[1].Value = dt.Rows[i]["FileNo"].ToString();
                //    this.dataGridView1.Rows[i].Cells[2].Value = dt.Rows[i]["Types"].ToString();
                //    this.dataGridView1.Rows[i].Cells[3].Value = dt.Rows[i]["Location"].ToString();
                //    this.dataGridView1.Rows[i].Cells[4].Value = dt.Rows[i]["EarlierNameOfTheCompany"].ToString();
                //    this.dataGridView1.Rows[i].Cells[5].Value = dt.Rows[i]["EarlierNameOfTheCompany1"].ToString();
                //    this.dataGridView1.Rows[i].Cells[6].Value = dt.Rows[i]["Volume"].ToString();
                //    this.dataGridView1.Rows[i].Cells[7].Value = dt.Rows[i]["TagId"].ToString();
                }*/
            }
            catch (Exception exception)
            {
            }
        }
        private void clearform()
        {
            this.txtBoxTagID.Clear();
            //this.txtBoxID.Clear();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!this.txtBoxTagID.Text.Trim().Equals(""))
            {
                string str1 = string.Concat("SELECT * from tbl_Registration where TagID ='", this.txtBoxTagID.Text.Trim(), "'");
                if (this.mgr.ExecuteQuery(str1, "GetData").Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("TagID already exist.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    this.txtBoxTagID.Clear();
                }
                else if (System.Windows.Forms.DialogResult.Yes == MessageBox.Show("Do you really want to update file Information?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                {
                   // string str = string.Concat(new string[] { "UPDATE tbl_Registration SET  TagID ='", this.txtBoxTagID.Text.Trim(), "' where   Id='", this.txtBoxID.Text.Trim(), "';" });
                   /* this.mgr.ExecuteQuery(str, "UpdateInfo");
                    MessageBox.Show("Update Successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    this.RefreshDataGridViewFileNo();
                    this.clearform();*/
                }
            }
            else
            {
                MessageBox.Show("TagID should be there.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
        }
    }
}
