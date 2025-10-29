using RBI_DataEntry;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.NetworkInformation;

namespace DCB_Bank
{
    public partial class ReaderMaster : Form
    {

        private Manager mgr = new Manager();

        private static int ReaderCounter;
        
        public ReaderMaster()
        {
            InitializeComponent();
        }

        private void btnSaveVaultLocation_Click(object sender, EventArgs e)
        {

        }

        private void btnRefreshStatus_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }

        private void btnSaveReaders_Click(object sender, EventArgs e)
        {

        }
        private void ClearFieldReaderMaster()
        {
            this.lblReaderId.Text = "";
            this.txtReaderIp.Clear();
            this.txtReaderPort.Clear();
            this.txtReaderLocationName.Clear();
        }

        public void GetReadersMaster()
        {
            DataTable dt = this.mgr.ExecuteQuery("SELECT [ID], [ReaderIP],[ReaderPort],[ReaderLocationName],[ReaderStatus] from tbl_ReaderMaster", "").Tables[0];
            this.dgvReaderMaster.DataSource = dt;
        }

        public void GetReadersStatusMaster()
        {
            DataTable dt = this.mgr.ExecuteQuery("SELECT [ReaderIP],[ReaderLocationName] from tbl_ReaderMaster", "").Tables[0];
            this.dgvReaderHealth.DataSource = dt;
        }

        private void btnSaveReaders_Click_1(object sender, EventArgs e)
        {
            bool @checked;
            if (this.txtReaderIp.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Reader IP Address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (this.txtReaderPort.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Reader Port.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (this.txtReaderLocationName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Reader Location Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            
            else if (this.btnSaveReaders.Text.Trim() != "Save")
            {
                try
                {
                    @checked = this.chkStatus.Checked;
                    Manager manager = this.mgr;
                   string query= "UPDATE tbl_ReaderMaster SET ReaderIP='"+ this.txtReaderIp.Text.Trim()+ "',ReaderPort='"+ this.txtReaderPort.Text.Trim()+ "',ReaderLocationName='"+ this.txtReaderLocationName.Text.Trim()+ "',ReaderStatus='"+@checked+ "' WHERE Id='"+this.lblReaderId.Text.Trim()+ "'"; 

                    //str[7] = @checked.ToString();
                    //str[8] = "',LocationType='";
                    //str[9] = "' WHERE Id='";
                    //str[10] = this.lblReaderId.Text.Trim();
                    //str[11] = "'";
                    manager.ExecuteQuery(query, "UpdateQuery");
                    MessageBox.Show("Reader Inforation Updated Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    this.ClearFieldReaderMaster();
                    this.btnSaveReaders.Text = "Save";
                    this.GetReadersMaster();
                }
                catch (Exception exception)
                {
                    Exception ex = exception;
                    MessageBox.Show("Error occured.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    Logging.WriteToLog(ex.Message);
                }
            }
            else
            {
                try
                {
                    @checked = this.chkStatus.Checked;
                    Manager manager1 = this.mgr;
                   string query="INSERT INTO tbl_ReaderMaster(ReaderIP,ReaderPort,ReaderLocationName,ReaderStatus)VALUES('" +this.txtReaderIp.Text.Trim()+ "','" +this.txtReaderPort.Text.Trim()+ "','" + this.txtReaderLocationName.Text.Trim() + "' , '"+@checked+"')";
                    
                    //selectedValue[7] = @checked.ToString();
                    //selectedValue[8] = "','";
                    //selectedValue[9] = "')";
                    manager1.ExecuteQuery(query, "InsertQuery");
                    MessageBox.Show("New Reader Added Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    this.ClearFieldReaderMaster();
                    this.GetReadersMaster();
                    this.GetReadersStatusMaster();
                }
                catch (Exception exception1)
                {
                    Exception ex = exception1;
                    MessageBox.Show("Error occured.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    Logging.WriteToLog(ex.Message);
                }
            }
        }

        private void dgvReaderMaster_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void LocationMaster_Load(object sender, EventArgs e)
        {
            GetReadersMaster();
        }

        private void dgvReaderMaster_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView sendrGrid = (DataGridView)sender;
            if (e.RowIndex != -1)
            {
                if (e.ColumnIndex != 0)
                {
                    this.lblReaderId.Text = sendrGrid.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
                    this.txtReaderIp.Text = sendrGrid.Rows[e.RowIndex].Cells[2].FormattedValue.ToString();
                    this.txtReaderPort.Text = sendrGrid.Rows[e.RowIndex].Cells[3].FormattedValue.ToString();
                    this.txtReaderLocationName.Text = sendrGrid.Rows[e.RowIndex].Cells[4].FormattedValue.ToString();
                    this.chkStatus.Checked = Convert.ToBoolean(sendrGrid.Rows[e.RowIndex].Cells[5].FormattedValue);
                    // this.cmbLocationTypeLocMaster.Text = sendrGrid.Rows[e.RowIndex].Cells[5].FormattedValue.ToString();
                    this.btnSaveReaders.Text = "Update";
                }
                else if (MessageBox.Show("Do you want to delete this Reader Information ?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                {
                    this.mgr.ExecuteQuery(string.Concat("DELETE FROM tbl_ReaderMaster where Id='", sendrGrid.Rows[e.RowIndex].Cells[1].FormattedValue.ToString(), "'"), "RecordDeleted");
                    MessageBox.Show(string.Concat("Record deleted ", sendrGrid.Rows[e.RowIndex].Cells[1].FormattedValue.ToString(), " # ", sendrGrid.Rows[e.RowIndex].Cells[2].FormattedValue.ToString()));
                    this.ClearFieldReaderMaster();
                    this.GetReadersMaster();
                    this.btnSaveReaders.Text = "Save";
                }
            }
        }

        public static bool PingHost(string nameOrAddress)
        {
            bool pingable = false;
            try
            {
                Ping pinger = new Ping();
                PingReply reply = pinger.Send(nameOrAddress, 200);
                pingable = reply.Status == IPStatus.Success;
            }
            catch (PingException pingException)
            {
            }
            return pingable;
        }
        private void btnRefreshStatus_Click_1(object sender, EventArgs e)
        {
            ReaderMaster.ReaderCounter = 0;
            foreach (DataGridViewRow row in (IEnumerable)this.dgvReaderHealth.Rows)
            {
                if (!ReaderMaster.PingHost(row.Cells[1].FormattedValue.ToString().Trim()))
                {
                    this.dgvReaderHealth.Invoke(new MethodInvoker(() => row.Cells[0].Style.BackColor = Color.LightCoral));
                }
                else
                {
                    this.dgvReaderHealth.Invoke(new MethodInvoker(() => row.Cells[0].Style.BackColor = Color.Lime));
                    ReaderMaster.ReaderCounter++;
                }
            }
            TextBox str = this.txtTotalReaders;
            int count = this.dgvReaderHealth.Rows.Count;
            str.Text = count.ToString();
            this.txtReaderActive.Text = ReaderMaster.ReaderCounter.ToString();
            TextBox textBox = this.txtReaderInactive;
            count = this.dgvReaderHealth.Rows.Count - ReaderMaster.ReaderCounter;
            textBox.Text = count.ToString();
        }
    }
}
