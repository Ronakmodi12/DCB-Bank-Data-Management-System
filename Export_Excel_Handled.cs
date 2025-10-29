using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using IronXL;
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
    public partial class Export_Excel_Handled : Form
    {
        private Manager mgr = new Manager();
        public Export_Excel_Handled()
        {
            InitializeComponent();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = null;
                DataTable dttl = this.dataGridView1.DataSource as DataTable;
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

        private void Export_Excel_Handled_Load(object sender, EventArgs e)
        {
            //try
            //{
            //    //  if (this.lblUserName.Text.ToUpper().Contains("ADMIN"))
            //    {
                     
            //        Manager manager = this.mgr;
            //        string str= "  select id,TagID,InwardNumber,CustomerID,FileLocation from [tbl_Registration]";
            //        DataSet dt = new DataSet();
            //        dt = manager.ExecuteQuery(str, "GetData");
            //        dataGridView1.DataSource = dt.Tables[0];
            //    }
            //}
            //catch (Exception exception)
            //{
            //    MessageBox.Show(exception.Message);
            //}
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int count;
            if (textBox1.Text != "")
            {
                 
                DataGridView item = this.dataGridView1;
                Manager manager = this.mgr;
                string str = "SELECT id,TagID,InwardNumber,CustomerID,FileLocation FROM tbl_Registration WHERE FileLocation='" + textBox1.Text + "'" ;

                item.DataSource = manager.ExecuteQuery(string.Concat(str), "GetSearchedRecords").Tables[0];
                Label label = this.lblDataCount;
                count = this.dataGridView1.Rows.Count;
                label.Text = count.ToString();
            }
            else
            {
                MessageBox.Show("Please Select Location", "", MessageBoxButtons.OK);

            }
        }
    }
}
