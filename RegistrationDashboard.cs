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
using System.IO;

namespace DCB_Bank
{
    public partial class RegistrationDashboard : Form
    {
        private Manager mgr = new Manager();


        public RegistrationDashboard()
        {
            InitializeComponent();
          
        }
        private Form lastForm;
        private void showForm(Form frm)
        {
            frm.FormClosed += (sender, ea) =>
            {
                if (object.ReferenceEquals(lastForm, sender)) lastForm = null;
            };
            // frm.MdiParent = this;
            frm.Show();
            if (lastForm != null) lastForm.Dispose();
            lastForm = frm;
            frm.Location = new Point(268, 100);

        }

        private void btnNewRegistration_Click(object sender, EventArgs e)
        {
            showForm(new Registration());
            this.SetDesktopLocation(300, 120);

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            showForm(new Registration());
        }

        private void RegistrationDashboard_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dbDCB_BankDataSet.tbl_Registration' table. You can move, or remove it, as needed.
            this.tbl_RegistrationTableAdapter.Fill(this.dbDCB_BankDataSet.tbl_Registration);


        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = null;
                DataSet dts = new DataSet();

                BindingSource bindingSource = (BindingSource)advGridViewRegister.DataSource;
                dts = (DataSet)bindingSource.DataSource;
                DataTable dt = new DataTable();
                if (dts.Tables.Count>0)
                {
                    dt = dts.Tables[0];
                    dt.Columns.Remove("Id");
                    dt.Columns.Remove("CreatedBy");
                    dt.Columns.Remove("Createddate");

                }

                if ((dt == null ? true : dt.Rows.Count == 0))
                {
                    MessageBox.Show("No Data to Export...", "Empty Table", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                if (this.saveFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    fileName = this.saveFileDialog1.FileName;
                    XLWorkbook wb = new XLWorkbook();
                    wb.Worksheets.Add(dt, "Sheet1");
                    wb.SaveAs(string.Concat(fileName, ".xlsx"));
                    MessageBox.Show("Data Exported Successfully..", "Export Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //try
            //{

            //    //if (advGridViewRegister.Rows.Count == 0)
            //    //{
            //    //    MessageBox.Show("Details not found.", "Report warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //    //    return;
            //    //}
            //    //Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
            //    //Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);
            //    //Microsoft.Office.Interop.Excel._Worksheet worksheet = null;
            //    //app.Visible = true;
            //    //worksheet = workbook.Sheets["Sheet1"];
            //    //worksheet = workbook.ActiveSheet;
            //    //for (int i = 1; i < advGridViewRegister.Columns.Count + 1; i++)
            //    //{
            //    //    worksheet.Cells[1, i] = advGridViewRegister.Columns[i - 1].HeaderText;
            //    //}
            //    //for (int i = 0; i < advGridViewRegister.Rows.Count; i++)
            //    //{
            //    //    for (int j = 0; j < advGridViewRegister.Columns.Count; j++)
            //    //    {
            //    //        if (advGridViewRegister.Rows[i].Cells[j].Value != null)
            //    //        {
            //    //            worksheet.Cells[i + 2, j + 1] = advGridViewRegister.Rows[i].Cells[j].Value.ToString();
            //    //        }
            //    //        else
            //    //        {
            //    //            worksheet.Cells[i + 2, j + 1] = "";
            //    //        }
            //    //    }
            //    //}
            //    //worksheet.Cells[1, 1].EntireRow.Font.Bold = true;
            //}
            //catch (Exception ex)
            //{

            //    MessageBox.Show(ex.Message);
            //}


        }

        private void tblRegistrationBindingSource_ListChanged(object sender, ListChangedEventArgs e)
        {
           
        }

        private void advGridViewRegister_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
           

        }

        private void tblRegistrationsBindingSource_ListChanged(object sender, ListChangedEventArgs e)
        {
           // lblcount.Text = string.Format("Total Rows: {0}", this.tblRegistrationsBindingSource.List.Count);
        }

        private void tblRegistrationsBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void advGridViewRegister_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void advGridViewRegister_SortStringChanged(object sender, Zuby.ADGV.AdvancedDataGridView.SortEventArgs e)
        {
            this.tblRegistrationBindingSource.Sort = this.advGridViewRegister.SortString;
        }

        private void advGridViewRegister_FilterStringChanged(object sender, Zuby.ADGV.AdvancedDataGridView.FilterEventArgs e)
        {
            this.tblRegistrationBindingSource.Filter = this.advGridViewRegister.FilterString;
        }

     

        private void advGridViewRegister_CellClick_2(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == -1)
            {
                try
                {
                    Registration reg = new Registration();
                    reg.dgvr = advGridViewRegister.Rows[e.RowIndex];
                    reg.Show();
                    

                }
                catch (Exception er)
                { 
                    MessageBox.Show("Something Went Wrong...!","",MessageBoxButtons.OK);
                }
            }
        }

        private void tblRegistrationBindingSource_ListChanged_2(object sender, ListChangedEventArgs e)
        {
            lblcount.Text = string.Format("Total Entries: {0}", this.tblRegistrationBindingSource.List.Count);
        }
    }
}
