
using RBI_DataEntry;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;
namespace DCB_Bank
{
    public partial class Inventory : Form
    {
        private Manager mgr = new Manager();
        public Label lblUserName;


        public Inventory()
        {
            InitializeComponent();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
              //  if (this.lblUserName.Text.ToUpper().Contains("ADMIN"))
                {
                    DataGridView item = this.dataGridView1;
                    Manager manager = this.mgr;
                    string[] str = new string[] { "SELECT Id,Location,Found,Missed,Total,InventoryDate from tbl_InventoryData where CONVERT(DATE,InventoryDate) BETWEEN '", null, null, null, null };
                    DateTime value = this.dtpFromDate.Value;
                    str[1] = value.ToString("yyyy-MM-dd");
                    str[2] = "' and '";
                    value = this.dtpToDate.Value;
                    str[3] = value.ToString("yyyy-MM-dd");
                    str[4] = "'";
                    item.DataSource = manager.ExecuteQuery(string.Concat(str), "GetData").Tables[0];
                    this.lblDataCount.Text = this.dataGridView1.Rows.Count.ToString();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                if (e.ColumnIndex == 0)
                {
                    InventoryFiles inf = new InventoryFiles()
                    {
                        x = this.dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString()
                    };
                    inf.ShowDialog();
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Details not found.", "Report warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
            Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);
            Microsoft.Office.Interop.Excel._Worksheet worksheet = null;
            app.Visible = true;
            worksheet = workbook.Sheets["Sheet1"];
            worksheet = workbook.ActiveSheet;
            for (int i = 1; i < dataGridView1.Columns.Count + 1; i++)
            {
                worksheet.Cells[1, i] = dataGridView1.Columns[i - 1].HeaderText;
            }
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                {
                    if (dataGridView1.Rows[i].Cells[j].Value != null)
                    {
                        worksheet.Cells[i + 2, j + 1] = dataGridView1.Rows[i].Cells[j].Value.ToString();
                    }
                    else
                    {
                        worksheet.Cells[i + 2, j + 1] = "";
                    }
                }
            }

            worksheet.Cells[1, 1].EntireRow.Font.Bold = true;
        }
    }
}
