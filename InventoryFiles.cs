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
    public partial class InventoryFiles : Form
    {
        private Manager mgr = new Manager();
        public string x = "";


        public InventoryFiles()
        {
            InitializeComponent();
        }

        private void InventoryFiles_Load(object sender, EventArgs e)
        {
            try
            {
                this.dataGridView1.DataSource = this.mgr.ExecuteQuery(string.Concat("select reg.ID,reg.InwardNumber,reg.customerNumber,reg.customerLoan_No,reg.RequestName,reg.ReasonForRetrieval,reg.[ReturnDate],reg.FileLocation,reg.LinkLoan_Account_No,il.Flag from  tbl_Registrations reg inner join tbl_InventoryList il on reg.TagId=il.EPC where [Uid]='", this.x.Trim(), "'"), "").Tables[0];
                this.lblDataCount.Text = this.dataGridView1.Rows.Count.ToString();
            }
            catch (Exception exception)
            {
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                if (e.ColumnIndex != -1)
                {
                }
            }
        }
    }
}
