using System.Globalization;
using System.Drawing.Printing;
using System.Reflection;

namespace Bartolo_IT202NS_Lesson4Activity
{
    public partial class Form1 : Form
    {
        private ToolTip toolTip;

        public Form1()
        {
            InitializeComponent();
            // initialize tooltips and defaults
            toolTip = new ToolTip();
            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 500;
            toolTip.ReshowDelay = 200;

            toolTip.SetToolTip(btnCalculate, "Calculate gross income, deductions and net pay");
            toolTip.SetToolTip(btnNew, "Clear all fields to start a new entry");
            toolTip.SetToolTip(btnCancel, "Clear calculated values (gross, net, totals)");
            toolTip.SetToolTip(btnPrint, "Print the payslip");
            toolTip.SetToolTip(btnPreview, "Preview payslip details in a dialog");
            toolTip.SetToolTip(btnExit, "Exit the application");
            toolTip.SetToolTip(btnBrowse, "Browse and load employee photo");

            // default combobox selection if present
            try { if (cmbOthers != null && cmbOthers.Items.Count > 0) cmbOthers.SelectedIndex = 0; } catch { }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif|All Files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        pictureBox.Image = System.Drawing.Image.FromFile(ofd.FileName);
                        pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch { }
                }
            }
        }

        private decimal ParseDecimal(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0m;
            decimal v;
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out v)) return v;
            // try current culture
            if (decimal.TryParse(s, out v)) return v;
            return 0m;
        }

        // Helper: get text from a control by name (field or by name lookup)
        private string GetControlText(string name)
        {
            // try field lookup first
            var t = this.GetType();
            var field = t.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (field != null)
            {
                var val = field.GetValue(this);
                if (val is TextBox tb) return tb.Text;
                if (val is ComboBox cb) return cb.Text;
                if (val is NumericUpDown nud) return nud.Value.ToString(CultureInfo.InvariantCulture);
                if (val is DateTimePicker dtp) return dtp.Value.ToShortDateString();
            }

            // fallback: Find control by name
            try
            {
                var ctrls = this.Controls.Find(name, true);
                if (ctrls.Length > 0)
                {
                    var c = ctrls[0];
                    if (c is TextBox tbb) return tbb.Text;
                    if (c is ComboBox cbb) return cbb.Text;
                    if (c is NumericUpDown nudd) return nudd.Value.ToString(CultureInfo.InvariantCulture);
                    if (c is DateTimePicker dtpp) return dtpp.Value.ToShortDateString();
                }
            }
            catch { }
            return string.Empty;
        }

        // Helper: set text on a control by name
        private void SetControlText(string name, string text)
        {
            var t = this.GetType();
            var field = t.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (field != null)
            {
                var val = field.GetValue(this);
                if (val is TextBox tb) { tb.Text = text; return; }
            }
            try
            {
                var ctrls = this.Controls.Find(name, true);
                if (ctrls.Length > 0 && ctrls[0] is TextBox tbb)
                {
                    tbb.Text = text;
                }
            }
            catch { }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Compute totals
            var basicRate = ParseDecimal(GetControlText("txtBasicRate"));
            var basicHours = ParseDecimal(GetControlText("txtBasicHours"));
            var basicTotal = basicRate * basicHours;

            // Set income per cut off if field exists
            try { SetControlText("txtIncomePerCutOff", basicTotal.ToString("F2", CultureInfo.InvariantCulture)); } catch { }

            var honorRate = ParseDecimal(GetControlText("txtHonorRate"));
            var honorHours = ParseDecimal(GetControlText("txtHonorHours"));
            var honorTotal = honorRate * honorHours;

            try { SetControlText("txtHonorTotal", honorTotal.ToString("F2", CultureInfo.InvariantCulture)); } catch { }

            var otherRate = ParseDecimal(GetControlText("txtOtherRate"));
            var otherHours = ParseDecimal(GetControlText("txtOtherHours"));
            var otherTotal = otherRate * otherHours;

            try { SetControlText("txtOtherTotal", otherTotal.ToString("F2", CultureInfo.InvariantCulture)); } catch { }

            var gross = basicTotal + honorTotal + otherTotal;
            txtGross.Text = gross.ToString("F2", CultureInfo.InvariantCulture);

            // Deductions (user-provided)
            var sss = ParseDecimal(GetControlText("txtSSS"));
            var phil = ParseDecimal(GetControlText("txtPhil"));
            var pagibig = ParseDecimal(GetControlText("txtPagibig"));
            var tax = ParseDecimal(GetControlText("txtTax"));
            var sssLoan = ParseDecimal(GetControlText("txtSSSLoan"));
            var pagibigLoan = ParseDecimal(GetControlText("txtPagibigLoan"));
            var salaryLoan = ParseDecimal(GetControlText("txtSalaryLoan"));
            var facultySavingsDeposit = ParseDecimal(GetControlText("txtFacultySavingsDeposit"));
            var facultySavingLoan = ParseDecimal(GetControlText("txtFacultySavingLoan"));
            var others = ParseDecimal(GetControlText("txtOthers"));

            var totalDeduction = sss + phil + pagibig + tax + sssLoan + pagibigLoan + salaryLoan + facultySavingsDeposit + facultySavingLoan + others;
            SetControlText("txtTotalDeduction", totalDeduction.ToString("F2", CultureInfo.InvariantCulture));

            var net = gross - totalDeduction;
            SetControlText("txtNet", net.ToString("F2", CultureInfo.InvariantCulture));
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            // Clear all input fields and outputs
            foreach (Control c in this.Controls)
            {
                ClearControls(c);
            }
            // ensure totals are cleared
            SetControlText("txtGross", string.Empty);
            SetControlText("txtNet", string.Empty);
            SetControlText("txtTotalDeduction", string.Empty);
            SetControlText("txtIncomePerCutOff", string.Empty);
            SetControlText("txtHonorTotal", string.Empty);
            SetControlText("txtOtherTotal", string.Empty);
            // keep the form visible
        }

        private void ClearControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox tb) tb.Text = string.Empty;
                else if (c is PictureBox pb) pb.Image = null;
                else if (c is NumericUpDown nud) nud.Value = 0;
                else if (c is DateTimePicker dtp) dtp.Value = DateTime.Today;
                else ClearControls(c);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Cancel: clear calculated fields (gross, net, totals)
            SetControlText("txtGross", string.Empty);
            SetControlText("txtNet", string.Empty);
            SetControlText("txtTotalDeduction", string.Empty);
            // leave personal info
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            var summary = BuildSummaryText();
            MessageBox.Show(summary, "Payslip Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string BuildSummaryText()
        {
            var name = $"{GetControlText("txtFirstName")} {GetControlText("txtMiddleName")} {GetControlText("txtSurname")}".Trim();
            var empNo = GetControlText("txtEmployeeNumber");
            var civil = GetControlText("txtCivilStatus");
            var designation = GetControlText("txtDesignation");
            var gross = GetControlText("txtGross");
            var totalDed = GetControlText("txtTotalDeduction");
            var net = GetControlText("txtNet");
            var paydate = GetControlText("dtpPaydate");
            var details = $"Employee: {name}\r\nEmployee No: {empNo}\r\nCivil Status: {civil}\r\nDesignation: {designation}\r\nPaydate: {paydate}\r\n\r\nGross Income: {gross}\r\nTotal Deductions: {totalDed}\r\nNet Income: {net}";
            // include deduction breakdown if available
            details += "\r\n\r\nDeductions breakdown:\r\n";
            details += $"SSS: {GetControlText("txtSSS")}\r\nPhilHealth: {GetControlText("txtPhil")}\r\nPagibig: {GetControlText("txtPagibig")}\r\nTax: {GetControlText("txtTax")}\r\nSSS Loan: {GetControlText("txtSSSLoan")}\r\nPAGIBIG Loan: {GetControlText("txtPagibigLoan")}\r\nSalary Loan: {GetControlText("txtSalaryLoan")}\r\nFaculty Savings Deposit: {GetControlText("txtFacultySavingsDeposit")}\r\nFaculty Saving Loan: {GetControlText("txtFacultySavingLoan")}\r\nOthers: {GetControlText("txtOthers")}";
            return details;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            using (var dlg = new PrintDialog())
            {
                dlg.Document = printDocument;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                }
            }
        }

        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            var text = BuildSummaryText();
            var font = new System.Drawing.Font("Arial", 10);
            e.Graphics.DrawString(text, font, System.Drawing.Brushes.Black, e.MarginBounds.Left, e.MarginBounds.Top);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void grpDeductionSummary_Enter(object sender, EventArgs e)
        {

        }

        private void grpPersonal_Enter(object sender, EventArgs e)
        {

        }

        private void lblEmployeeNumber_Click(object sender, EventArgs e)
        {

        }

        private void numDependents_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblOthers_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
