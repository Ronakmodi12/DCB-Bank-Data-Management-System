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
using ClosedXML.Excel;

namespace DCB_Bank
{
    public partial class UserManagement : Form
    {
        private Manager mgr = new Manager();

        public UserManagement()
        {
            InitializeComponent();
            dgvUserRecords.AutoGenerateColumns = false;
        }

        private void getAllData()
        {
            try
            {
                this.dgvUserRecords.DataSource = this.mgr.ExecuteQuery("SELECT * from tbl_UserRegistration where UserStatus='"+true+"'", "").Tables[0];
            }
            catch (Exception exception)
            {
            }
        }


        public void ClearAll()
        {
            txtName.Clear();
            txtUserName.Clear();
        }

        private void btnRegistration_Click(object sender, EventArgs e)
        {
            DateTime now;
            bool itemChecked;
            if (this.txtName.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Name  .", "Validation.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.txtName.Focus();
            }
            else if (this.txtUserName.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter DomainID.", "Validation.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.txtUserName.Focus();
            }
            else if (this.btnRegistration.Text.Trim() == "Update Information")
            {
                try
                {
                    Manager manager1 = this.mgr;
                    string[] strArrays = new string[35];
                    strArrays[0] = "UPDATE tbl_UserRegistration SET [Name]='";
                    strArrays[1] = this.txtName.Text.Trim();
                     
                    strArrays[2] = "',[Registration]='";
                    itemChecked = this.chklstPermission.GetItemChecked(0);
                    strArrays[3] = itemChecked.ToString();

                    strArrays[4] = "',[FileDetailsReport]='";
                    itemChecked = this.chklstPermission.GetItemChecked(6);
                    strArrays[5] = itemChecked.ToString();

                    strArrays[6] = "',[FileRetieval]='";
                    itemChecked = this.chklstPermission.GetItemChecked(1);
                    strArrays[7] = itemChecked.ToString();

                    strArrays[8] = "',[FileRevault]='";
                    itemChecked = this.chklstPermission.GetItemChecked(2);
                    strArrays[9] = itemChecked.ToString();

                    strArrays[10] = "',[FileRetievalReport]='";
                    itemChecked = this.chklstPermission.GetItemChecked(7);
                    strArrays[11] = itemChecked.ToString();

                    strArrays[12] = "',[FileSearchReport]='";
                    itemChecked = this.chklstPermission.GetItemChecked(8);
                    strArrays[13] = itemChecked.ToString();

                    strArrays[14] = "',[ClosureAcknowledgements]='";
                    itemChecked = this.chklstPermission.GetItemChecked(3);
                    strArrays[15] = itemChecked.ToString();

                    strArrays[16] = "',[RegistrationReport]='";
                    itemChecked = this.chklstPermission.GetItemChecked(9);
                    strArrays[17] = itemChecked.ToString();

                    strArrays[18] = "',[BulkUpload]='";
                    itemChecked = this.chklstPermission.GetItemChecked(4);
                     
                    strArrays[19] = itemChecked.ToString();
                    strArrays[20] = "',[LocationChange]='";
                    itemChecked = this.chklstPermission.GetItemChecked(5);

                    strArrays[21] = itemChecked.ToString();
                    strArrays[22] = "',[FileTransferReport]='";
                    itemChecked = this.chklstPermission.GetItemChecked(10);
                     
                    strArrays[23] = itemChecked.ToString();
                    strArrays[24] = "',[ClosureReport]='";
                    itemChecked = this.chklstPermission.GetItemChecked(11);
                    strArrays[25] = itemChecked.ToString();
                    strArrays[26] = "',[ExcelForHandled]='";
                    itemChecked = this.chklstPermission.GetItemChecked(12);
                    strArrays[27] = itemChecked.ToString();
                    strArrays[28] = "',[UserMgmt]='";
                    itemChecked = this.chklstPermission.GetItemChecked(13);
                    strArrays[29] = itemChecked.ToString();
                    strArrays[30] = "',[UpdateTime]='";
                    now = DateTime.Now;
                    strArrays[31] = now.ToString("yyyy-MM-dd HH:mm:ss");
                    strArrays[32] = "' WHERE Id='";
                    strArrays[33] = this.lblId.Text.Trim();
                    strArrays[34] = "'";
                    manager1.ExecuteQuery(string.Concat(strArrays), "");
                    MessageBox.Show("User information updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    //ClearAll();
                }
                catch (Exception exception1)
                {
                    MessageBox.Show(exception1.Message);
                }
            }
            else if (this.btnRegistration.Text.Trim() == "Register")
            {
                try
                {
                    Manager manager2 = this.mgr;
                    string[] str1 = new string[39];
                    str1[0] = "INSERT INTO tbl_UserRegistration ([Name],[UserName],[Registration],[FileDetailsReport],[FileRetieval],[FileRevault],[FileRetievalReport],[FileSearchReport],[RegistrationReport],[BulkUpload],[LocationChange],[FileTransferReport],[ClosureAcknowledgements],[ClosureReport],[ExcelForHandled],[UserMgmt],[UpdateTime])VALUES('";
                    str1[1] = this.txtName.Text.Trim();
                    str1[2] = "','";

                    str1[3] = this.txtUserName.Text.Trim();
                    str1[4] = "','";
                     
                    itemChecked = this.chklstPermission.GetItemChecked(0);
                    str1[5] = itemChecked.ToString();
                    str1[6] = "','";

                    itemChecked = this.chklstPermission.GetItemChecked(6);
                    str1[7] = itemChecked.ToString();
                    str1[8] = "','";

                    itemChecked = this.chklstPermission.GetItemChecked(1);
                    str1[9] = itemChecked.ToString();
                    str1[10] = "','";

                    itemChecked = this.chklstPermission.GetItemChecked(2);
                    str1[11] = itemChecked.ToString();
                    str1[12] = "','";

                    itemChecked = this.chklstPermission.GetItemChecked(7);
                    str1[13] = itemChecked.ToString();
                    str1[14] = "','";

                    itemChecked = this.chklstPermission.GetItemChecked(8);
                    str1[15] = itemChecked.ToString();
                    str1[16] = "','";

                    itemChecked = this.chklstPermission.GetItemChecked(9);
                    str1[17] = itemChecked.ToString();
                    str1[18] = "','";

                    itemChecked = this.chklstPermission.GetItemChecked(4);
                    str1[19] = itemChecked.ToString();
                    str1[20] = "','";

                    itemChecked = this.chklstPermission.GetItemChecked(5);
                    str1[21] = itemChecked.ToString();
                    str1[22] = "','";

                    itemChecked = this.chklstPermission.GetItemChecked(10);
                    str1[23] = itemChecked.ToString();
                    str1[24] = "','";

                    itemChecked = this.chklstPermission.GetItemChecked(3);
                    str1[25] = itemChecked.ToString();
                    str1[26] = "','";

                    itemChecked = this.chklstPermission.GetItemChecked(11);
                    str1[27] = itemChecked.ToString();
                    str1[28] = "','";

                    itemChecked = this.chklstPermission.GetItemChecked(12);
                    str1[29] = itemChecked.ToString();
                    str1[30] = "','";

                    itemChecked = this.chklstPermission.GetItemChecked(13);
                    str1[31] = itemChecked.ToString();
                    str1[32] = "','";

                    
                    now = DateTime.Now;
                    str1[37] = now.ToString("yyyy-MM-dd HH:mm:ss");
                    str1[38] = "')";
                    manager2.ExecuteQuery(string.Concat(str1), "");
                    MessageBox.Show("User Registered successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    ClearAll();
                }
                catch (Exception exception2)
                {
                    MessageBox.Show(exception2.Message);
                }
            }

            this.getAllData();
        }
    
       


        private void UserManagement_Load(object sender, EventArgs e)
        {
           // this.lbluserExist.Visible = false;
            this.getAllData();
            //this.lblView.ForeColor = Color.Red;
        }

        private void txtUserName_Leave(object sender, EventArgs e)
        {
            //try
            //{
            //    DataTable dt = new DataTable();
            //    if (this.mgr.ExecuteQuery(string.Concat("SELECT username from tbl_UserRegistration where username='", this.txtUserName.Text.Trim(), "'"), "").Tables[0].Rows.Count <= 0)
            //    {
            //        this.lbluserExist.Visible = false;
            //    }
            //    else
            //    {
            //        this.lbluserExist.Visible = true;
            //    }
            //}
            //catch (Exception exception)
            //{
            //}
        }

        private void lblView_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (this.lblView.ForeColor != Color.DarkGray)
            //    {
            //        this.txtPassword.PasswordChar = '\0';
            //        this.lblView.ForeColor = Color.DarkGray;
            //    }
            //    else
            //    {
            //        this.txtPassword.PasswordChar = '\u25CF';
            //        this.lblView.ForeColor = Color.Red;
            //    }
            //}
            //catch (Exception exception)
            //{
            //}
        }

        private void dgvUserRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                if (e.ColumnIndex != -1)
                {
                    if (e.ColumnIndex != 0)
                    {
                        this.lblId.Text = this.dgvUserRecords.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
                        this.txtName.Text = this.dgvUserRecords.Rows[e.RowIndex].Cells[2].FormattedValue.ToString();
                        this.txtUserName.Text = this.dgvUserRecords.Rows[e.RowIndex].Cells[3].FormattedValue.ToString();
                        this.txtUserName.Enabled = false;
                        
                        this.chklstPermission.SetItemChecked(0, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[4].FormattedValue));
                        this.chklstPermission.SetItemChecked(1, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[5].FormattedValue));
                        this.chklstPermission.SetItemChecked(2, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[6].FormattedValue));
                        this.chklstPermission.SetItemChecked(3, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[7].FormattedValue));
                        this.chklstPermission.SetItemChecked(4, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[8].FormattedValue));
                        this.chklstPermission.SetItemChecked(5, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[9].FormattedValue));
                        this.chklstPermission.SetItemChecked(6, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[10].FormattedValue));
                        this.chklstPermission.SetItemChecked(7, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[11].FormattedValue));
                        this.chklstPermission.SetItemChecked(8, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[12].FormattedValue));
                        this.chklstPermission.SetItemChecked(9, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[13].FormattedValue));
                        this.chklstPermission.SetItemChecked(10, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[14].FormattedValue));
                        this.chklstPermission.SetItemChecked(11, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[15].FormattedValue));
                        this.chklstPermission.SetItemChecked(12, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[16].FormattedValue));
                        this.chklstPermission.SetItemChecked(13, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[17].FormattedValue));
                       // this.chklstPermission.SetItemChecked(14, Convert.ToBoolean(this.dgvUserRecords.Rows[e.RowIndex].Cells[18].FormattedValue));

                        this.btnRegistration.Text = "Update Information";
                    }
                    else if (System.Windows.Forms.DialogResult.Yes == MessageBox.Show(string.Concat("Do you want to deActive this user ?: ", this.dgvUserRecords.Rows[e.RowIndex].Cells[3].FormattedValue.ToString(), Environment.NewLine, "DeActived data will not recovered and user will no longer accessible."), "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                    {
                        if (this.dgvUserRecords.Rows[e.RowIndex].Cells[3].FormattedValue.ToString().ToUpper() == Environment.UserName)
                        {
                            MessageBox.Show("You can not DeActive default user.", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                            return;
                        }
                        this.mgr.ExecuteQuery(string.Concat("UPDATE tbl_UserRegistration SET [UserStatus]='"+0+ "' where Id='", this.dgvUserRecords.Rows[e.RowIndex].Cells[1].FormattedValue.ToString(), "'"), "");
                        MessageBox.Show("User information Deactivated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        this.getAllData();
                        
                    }
                    //else if (System.Windows.Forms.DialogResult.Yes == MessageBox.Show(string.Concat("Do you want to delete this user ?: ", this.dgvUserRecords.Rows[e.RowIndex].Cells[3].FormattedValue.ToString(), Environment.NewLine, "Deleted data will not recovered and user will no longer accessible."), "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                    //{
                    //    if (this.dgvUserRecords.Rows[e.RowIndex].Cells[3].FormattedValue.ToString().ToUpper() == "ADMIN")
                    //    {
                    //        MessageBox.Show("You can not delete default user ADMIN.", "Stop", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    //        return;
                    //    }
                    //    this.mgr.ExecuteQuery(string.Concat("DELETE FROM tbl_UserRegistration where Id='", this.dgvUserRecords.Rows[e.RowIndex].Cells[1].FormattedValue.ToString(), "'"), "");
                    //    MessageBox.Show("User information delete successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    //    this.getAllData();
                    //}
                }
            }
        }

        private void dgvUserRecords_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //if ((e.ColumnIndex != 4 ? false : e.Value != null))
            //{
            //    this.dgvUserRecords.Rows[e.RowIndex].Tag = e.Value;
            //    e.Value = new string('\u25CF', e.Value.ToString().Length);
            //}
        }

        private void dgvUserRecords_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void chklstPermission_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = null;
                DataTable dttl = this.dgvUserRecords.DataSource as DataTable;
                if ((dttl == null ? true : dttl.Rows.Count == 0))
                {
                    MessageBox.Show("No Data to Export...", "Empty Table", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else if (this.saveFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    fileName = this.saveFileDialog1.FileName;
                    XLWorkbook wb = new XLWorkbook();
                    wb.Worksheets.Add(dttl, "WorksheetName");
                    wb.SaveAs(string.Concat(fileName, ".xlsx"));
                    MessageBox.Show("Data Exported Successfully..", "Export Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Error during Exporting...Data!!!", "Failed..", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
        }

        private void chkAllUser_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkAllUser_Click(object sender, EventArgs e)
        {
            try
            {
                this.dgvUserRecords.DataSource = this.mgr.ExecuteQuery("SELECT * from tbl_UserRegistration ", "").Tables[0];

            }
            catch (Exception exception)
            {
            }
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }
    }
}
