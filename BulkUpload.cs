using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using ClosedXML.Excel;
using Microsoft.Office.Interop.Excel;
using RBI_DataEntry;
using DataTable = System.Data.DataTable;

namespace DCB_Bank
{
    public partial class BulkUpload : Form
    {
        private Manager mgr = new Manager();
        public UserData ud = new UserData();
        public BulkUpload()
        {
            InitializeComponent();
        }


        string sFileName;
        int iRow, iCol = 2;
        DataTableCollection tableCollection;

        private void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {

                int count;
                string fname = "";
                OpenFileDialog fdlg = new OpenFileDialog();

                fdlg.Title = "Excel File Dialog";
                fdlg.InitialDirectory = @"c:\Desktop\";
                fdlg.Filter = "All files (*.*)|*.*|All files (*.*)|*.*";
                fdlg.FilterIndex = 2;
                fdlg.RestoreDirectory = true;
                if (fdlg.ShowDialog() == DialogResult.OK)
                {
                    fname = fdlg.FileName;
                }
                txtFile.Text = fdlg.FileName;

                Microsoft.Office.Interop.Excel.Application xlApp = new Microsoft.Office.Interop.Excel.Application();
                Workbook xlWorkbook = xlApp.Workbooks.Open(fname);
                _Worksheet xlWorksheet = xlWorkbook.Sheets[1];
                Range xlRange = xlWorksheet.UsedRange;

                int rowCount = xlRange.Rows.Count;
                int colCount = xlRange.Columns.Count;

                dataGridView1.ColumnCount = colCount;
                dataGridView1.RowCount = rowCount-1;

                for (int i = 2; i <= rowCount; i++)
                {
                    string checkInwardNo = Convert.ToString(xlRange.Cells[i, 2].Value2);
                    string checkCustName = Convert.ToString(xlRange.Cells[i, 3].Value2);
                    string checkCustID = Convert.ToString(xlRange.Cells[i, 5].Value2);
                    string checkCustLoanNo = Convert.ToString(xlRange.Cells[i, 4].Value2);
                    string checkFileLoaction = Convert.ToString(xlRange.Cells[i, 6].Value2);
                    string checkTagID = Convert.ToString(xlRange.Cells[i, 15].Value2);

                    if (checkCustID == null)
                    {
                        MessageBox.Show(string.Format("Customer id not found for inward no. : {0} , Kindly check and correct the data in excel.", xlRange.Cells[i, 2].Value2));
                        return;
                    }
                    else if (checkCustID.Length < 9)
                    {
                        MessageBox.Show(string.Format("Customer id less then 9 digit for inward no. : {0} , Kindly check and correct the data in excel.", xlRange.Cells[i, 2].Value2));

                        return;
                    }
                     

                    else if (checkInwardNo == null)
                    {
                        MessageBox.Show(string.Format(" Inward No. Not Found...\n Kindly check and correct the data in excel."));//, xlRange.Cells[i, 2].Value2));
                        return;
                    }
                    else if (checkInwardNo.Length > 8)
                    {
                        MessageBox.Show(string.Format("Inward No.is Greater Then 8  digit.....\n Kindly check and correct the data in excel."));//, xlRange.Cells[i, 2].Value2));
                        return;
                    }

                    else if (checkCustName == null)
                    {
                        MessageBox.Show(string.Format("Customer Name not found for inward no. : {0} , Kindly check and correct the data in excel.", xlRange.Cells[i, 2].Value2));
                        return;
                    }

                    else if (checkCustLoanNo == null)
                    {
                        MessageBox.Show(string.Format("Customer Loan Number is Not Found...\n inward no. : {0} , Kindly check and correct the data in excel.", xlRange.Cells[i, 2].Value2));
                        return;
                    }
                    else if (checkCustLoanNo.Length > 15)
                    {
                        MessageBox.Show(string.Format("Customer Loan Number is Greater Then 15 digit..... inward no. : {0} , Kindly check and correct the data in excel.", xlRange.Cells[i, 2].Value2));
                        return;
                    }
                    else if (checkFileLoaction == null)
                    {
                        MessageBox.Show(string.Format(" File Loaction Not Found...\n inward no. : {0} , Kindly check and correct the data in excel.", xlRange.Cells[i, 2].Value2));
                        return;
                    }
                    else if (checkTagID == null)
                    {
                        MessageBox.Show(string.Format(" TagId Not Found...\n inward no. : {0} , Kindly check and correct the data in excel.", xlRange.Cells[i, 2].Value2));
                        return;
                    }

                    for (int j = 1; j <= colCount; j++)
                    {
                        //if (xlRange.Cells[i, j] != null && xlRange.Cells[i, j].Value2 != null)
                       // {
                        dataGridView1.Rows[i - 2].Cells[j - 1].Value = Convert.ToString(xlRange.Cells[i, j].Value2);
                        //}
                        // Console.WriteLine(xlRange.Cells[i, j].Value2);
                    }
                }
                
                GC.Collect();
                GC.WaitForPendingFinalizers();
                xlWorkbook.Close();
                xlApp.Quit();
                count = this.dataGridView1.Rows.Count;
                lblDataCount.Text = count.ToString();
                btnUploadData.Visible = true;
              
            }
            catch (Exception ex)
            {
                MessageBox.Show("Try Again..." + ex.Message);
            }
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
         
        }

        private void btnDownloadFormat_Click(object sender, EventArgs e)
        {
            //var saveFileDialog = new SaveFileDialog();
            //saveFileDialog.DefaultExt = "xls";
            //saveFileDialog.Filter = "Excel files (*.xls)|*.xls |All files (*.*)|*.*";
            //if (saveFileDialog.ShowDialog() == DialogResult.OK)
            //{
            //    const string MyFileName = "filename.xlsx";
            //    string execPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().CodeBase);
            //    var filePath = Path.Combine(execPath, MyFileName);
            //    Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
            //    Microsoft.Office.Interop.Excel.Workbook book = app.Workbooks.Open(filePath);
            //    book.SaveAs(saveFileDialog.FileName); //Save
            //    book.Close();
            //    MessageBox.Show("File download Successfully", "Excel File", MessageBoxButtons.OK);
            //}
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            dtRejected.Rows.Clear();
             
            int i = 0;
            if (dataGridView1.Rows.Count == 1)
            {
                MessageBox.Show("There is no data to export.", "Report warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }


            StringBuilder sb = new StringBuilder();
            string columnsHeader = "";
            for (i = 0; i < dataGridView1.Columns.Count; i++)
            {
                columnsHeader += dataGridView1.Columns[i].Name + ",";

            }
            sb.Append(columnsHeader + Environment.NewLine);

            foreach (DataGridViewRow dgvRow in dataGridView1.Rows)
            {
                if (dgvRow.DefaultCellStyle.BackColor != Color.YellowGreen)
                {
                    DataRow dr = dtRejected.NewRow();

                    for (int c = 0; c < dgvRow.Cells.Count; c++)
                    {
                        //  sb.Append(dgvRow.Cells[c].Value + ",");
                        if (dgvRow.Cells[c].Value==null)
                        {
                            continue;
                        }
                        dr[c] = dgvRow.Cells[c].Value;                       

                    }
                    dtRejected.Rows.Add(dr);

                    // sb.Append(Environment.NewLine);
                }

            }

            var cntr = dtRejected.Rows.Count;
            try
            {
                string fileName = null;
                 
                if ((dtRejected == null ? true : dtRejected.Rows.Count == 0))
                {
                    MessageBox.Show("No Data to Export...", "Empty Table", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else if (this.saveFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    fileName = this.saveFileDialog1.FileName;
                    XLWorkbook wb = new XLWorkbook();
                    wb.Worksheets.Add(dtRejected, "WorksheetName");
                    wb.SaveAs(string.Concat(fileName, ".xlsx"));
                    MessageBox.Show("Data Exported Successfully..", "Export Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Error during Exporting...Data!!!", "Failed..", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
        }

        DataTable dtRejected = null;
        private void BulkUpload_Load(object sender, EventArgs e)
        {
            btnExport.Visible = false;
            btnUploadData.Visible = false;

            dtRejected = new DataTable();
            dtRejected.Columns.Add("ID", typeof(int));
            dtRejected.Columns.Add("InwardNumber", typeof(int));
            dtRejected.Columns.Add("CustomerName", typeof(string));
            dtRejected.Columns.Add("CustomerLoan_No", typeof(string));
            dtRejected.Columns.Add("CustomerID", typeof(string));
            dtRejected.Columns.Add("FileLocation", typeof(string));
            dtRejected.Columns.Add("LinkLoan_Account_No1", typeof(string));
            dtRejected.Columns.Add("LinkLoan_Account_No2", typeof(string));
            dtRejected.Columns.Add("LinkLoan_Account_No3", typeof(string));
            dtRejected.Columns.Add("LinkLoan_Account_No4", typeof(string));
            dtRejected.Columns.Add("LinkLoan_Account_No5", typeof(string));
            dtRejected.Columns.Add("LinkLoan_Account_No6", typeof(string));
            dtRejected.Columns.Add("ProductName", typeof(string));
            dtRejected.Columns.Add("SourcingBranch", typeof(string));
            dtRejected.Columns.Add("TagID", typeof(string));
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnUploadData_Click(object sender, EventArgs e)
        {
            Manager manager = mgr;
            List<int> termsList = new List<int>();
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                try
                {
                    
                    string query = "INSERT INTO tbl_Registration(InwardNumber,CustomerName,CustomerLoan_No,CustomerID,FileLocation,LinkLoan_Account_No1,LinkLoan_Account_No2,LinkLoan_Account_No3,LinkLoan_Account_No4,LinkLoan_Account_No5,LinkLoan_Account_No6,ProductName,SourcingBranch,TagID,CreatedBy,CreatedDate,RackLocation)VALUES('" + dataGridView1.Rows[i].Cells[1].FormattedValue + "','" + dataGridView1.Rows[i].Cells[2].FormattedValue + "','" + dataGridView1.Rows[i].Cells[3].FormattedValue + "','" + dataGridView1.Rows[i].Cells[4].FormattedValue + "','" + dataGridView1.Rows[i].Cells[5].FormattedValue + "','" + dataGridView1.Rows[i].Cells[6].FormattedValue + "','" + dataGridView1.Rows[i].Cells[7].FormattedValue + "','" + dataGridView1.Rows[i].Cells[8].FormattedValue + "','" + dataGridView1.Rows[i].Cells[9].FormattedValue + "','" + dataGridView1.Rows[i].Cells[10].FormattedValue + "','" + dataGridView1.Rows[i].Cells[11].FormattedValue + "','" + dataGridView1.Rows[i].Cells[12].FormattedValue + "','" + dataGridView1.Rows[i].Cells[13].FormattedValue + "','" + dataGridView1.Rows[i].Cells[14].FormattedValue + "','" + this.ud.UserName + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:ss") + "','" + dataGridView1.Rows[i].Cells[15].FormattedValue + "')";
                    manager.ExecuteQuery(query, "InsertData");
                    termsList.Add(i);
                    dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.YellowGreen;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    Logging.WriteToLog("Duplicate Inward Number Or Cust.ID");
                }
            }
            MessageBox.Show("Rows Inserted Successfully....", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnExport.Visible = true;
        }
    }
}











