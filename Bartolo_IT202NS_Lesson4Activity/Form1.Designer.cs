namespace Bartolo_IT202NS_Lesson4Activity
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpPersonal = new GroupBox();
            textBox1 = new TextBox();
            button1 = new Button();
            pictureBox = new PictureBox();
            lblEmployeeNumber = new Label();
            txtEmployeeNumber = new TextBox();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblMiddleName = new Label();
            txtMiddleName = new TextBox();
            lblSurname = new Label();
            txtSurname = new TextBox();
            lblDependents = new Label();
            numDependents = new NumericUpDown();
            lblPaydate = new Label();
            dtpPaydate = new DateTimePicker();
            lblEmployeeStatus = new Label();
            txtEmployeeStatus = new TextBox();
            lblDepartment = new Label();
            txtDepartment = new TextBox();
            lblCivilStatus = new Label();
            txtCivilStatus = new TextBox();
            lblDesignation = new Label();
            txtDesignation = new TextBox();
            btnBrowse = new Button();
            grpBasicPay = new GroupBox();
            label1 = new Label();
            textBox2 = new TextBox();
            lblBasicRate = new Label();
            txtBasicRate = new TextBox();
            lblBasicHours = new Label();
            txtBasicHours = new TextBox();
            grpHonorarium = new GroupBox();
            label2 = new Label();
            textBox3 = new TextBox();
            label3 = new Label();
            textBox4 = new TextBox();
            label4 = new Label();
            textBox5 = new TextBox();
            grpOtherIncome = new GroupBox();
            label5 = new Label();
            textBox6 = new TextBox();
            label6 = new Label();
            textBox7 = new TextBox();
            label7 = new Label();
            textBox8 = new TextBox();
            txtGross = new TextBox();
            lblNet = new Label();
            txtNet = new TextBox();
            grpRegularDeductions = new GroupBox();
            lblSSS = new Label();
            txtSSS = new TextBox();
            lblPhil = new Label();
            txtPhil = new TextBox();
            lblPagibig = new Label();
            txtPagibig = new TextBox();
            lblTax = new Label();
            txtTax = new TextBox();
            txtOthers = new TextBox();
            grpDeductionSummary = new GroupBox();
            lblTotalDeduction = new Label();
            btnCalculate = new Button();
            btnNew = new Button();
            btnCancel = new Button();
            btnPrint = new Button();
            btnPreview = new Button();
            btnExit = new Button();
            printDocument = new System.Drawing.Printing.PrintDocument();
            label9 = new Label();
            lblOthers = new Label();
            txtPagibigLoan = new TextBox();
            lblPagibigLoan = new Label();
            txtSSSLoan = new TextBox();
            lblSSSLoan = new Label();
            grpLoans = new GroupBox();
            label14 = new Label();
            textBox13 = new TextBox();
            label12 = new Label();
            textBox11 = new TextBox();
            label10 = new Label();
            textBox9 = new TextBox();
            label11 = new Label();
            textBox10 = new TextBox();
            groupBox1 = new GroupBox();
            grpPersonal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDependents).BeginInit();
            grpBasicPay.SuspendLayout();
            grpHonorarium.SuspendLayout();
            grpOtherIncome.SuspendLayout();
            grpRegularDeductions.SuspendLayout();
            grpDeductionSummary.SuspendLayout();
            grpLoans.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // grpPersonal
            // 
            grpPersonal.Controls.Add(textBox1);
            grpPersonal.Controls.Add(button1);
            grpPersonal.Controls.Add(pictureBox);
            grpPersonal.Controls.Add(lblEmployeeNumber);
            grpPersonal.Controls.Add(txtEmployeeNumber);
            grpPersonal.Controls.Add(lblFirstName);
            grpPersonal.Controls.Add(txtFirstName);
            grpPersonal.Controls.Add(lblMiddleName);
            grpPersonal.Controls.Add(txtMiddleName);
            grpPersonal.Controls.Add(lblSurname);
            grpPersonal.Controls.Add(txtSurname);
            grpPersonal.Controls.Add(lblDependents);
            grpPersonal.Controls.Add(numDependents);
            grpPersonal.Controls.Add(lblPaydate);
            grpPersonal.Controls.Add(dtpPaydate);
            grpPersonal.Controls.Add(lblEmployeeStatus);
            grpPersonal.Controls.Add(txtEmployeeStatus);
            grpPersonal.Controls.Add(lblDepartment);
            grpPersonal.Controls.Add(txtDepartment);
            grpPersonal.Controls.Add(lblCivilStatus);
            grpPersonal.Controls.Add(txtCivilStatus);
            grpPersonal.Controls.Add(lblDesignation);
            grpPersonal.Controls.Add(txtDesignation);
            grpPersonal.Font = new Font("Segoe UI", 9F);
            grpPersonal.Location = new Point(12, 12);
            grpPersonal.Name = "grpPersonal";
            grpPersonal.Size = new Size(1277, 224);
            grpPersonal.TabIndex = 0;
            grpPersonal.TabStop = false;
            grpPersonal.Enter += grpPersonal_Enter;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(1061, 121);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(136, 27);
            textBox1.TabIndex = 20;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(64, 64, 64);
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(1083, 166);
            button1.Name = "button1";
            button1.Size = new Size(90, 28);
            button1.TabIndex = 19;
            button1.Text = "BROWSE";
            button1.UseVisualStyleBackColor = false;
            // 
            // pictureBox
            // 
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            pictureBox.Location = new Point(1033, 18);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(194, 142);
            pictureBox.TabIndex = 1;
            pictureBox.TabStop = false;
            pictureBox.Click += pictureBox_Click;
            // 
            // lblEmployeeNumber
            // 
            lblEmployeeNumber.AutoSize = true;
            lblEmployeeNumber.Location = new Point(35, 22);
            lblEmployeeNumber.Name = "lblEmployeeNumber";
            lblEmployeeNumber.Size = new Size(136, 20);
            lblEmployeeNumber.TabIndex = 0;
            lblEmployeeNumber.Text = "Employee Number:";
            lblEmployeeNumber.Click += lblEmployeeNumber_Click;
            // 
            // txtEmployeeNumber
            // 
            txtEmployeeNumber.Location = new Point(198, 22);
            txtEmployeeNumber.Name = "txtEmployeeNumber";
            txtEmployeeNumber.Size = new Size(215, 27);
            txtEmployeeNumber.TabIndex = 1;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(13, 58);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(83, 20);
            lblFirstName.TabIndex = 2;
            lblFirstName.Text = "First Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(121, 55);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(227, 27);
            txtFirstName.TabIndex = 3;
            // 
            // lblMiddleName
            // 
            lblMiddleName.AutoSize = true;
            lblMiddleName.Location = new Point(12, 91);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Size = new Size(99, 20);
            lblMiddleName.TabIndex = 4;
            lblMiddleName.Text = "MiddleName:";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Location = new Point(121, 88);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(227, 27);
            txtMiddleName.TabIndex = 5;
            // 
            // lblSurname
            // 
            lblSurname.AutoSize = true;
            lblSurname.Location = new Point(12, 124);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(70, 20);
            lblSurname.TabIndex = 6;
            lblSurname.Text = "Surname:";
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(121, 121);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(227, 27);
            txtSurname.TabIndex = 7;
            // 
            // lblDependents
            // 
            lblDependents.AutoSize = true;
            lblDependents.Location = new Point(550, 41);
            lblDependents.Name = "lblDependents";
            lblDependents.Size = new Size(178, 20);
            lblDependents.TabIndex = 8;
            lblDependents.Text = "Number of Dependent(s):";
            // 
            // numDependents
            // 
            numDependents.Location = new Point(734, 34);
            numDependents.Name = "numDependents";
            numDependents.Size = new Size(54, 27);
            numDependents.TabIndex = 9;
            numDependents.ValueChanged += numDependents_ValueChanged;
            // 
            // lblPaydate
            // 
            lblPaydate.AutoSize = true;
            lblPaydate.Location = new Point(550, 72);
            lblPaydate.Name = "lblPaydate";
            lblPaydate.Size = new Size(64, 20);
            lblPaydate.TabIndex = 10;
            lblPaydate.Text = "Paydate:";
            // 
            // dtpPaydate
            // 
            dtpPaydate.Location = new Point(684, 67);
            dtpPaydate.Name = "dtpPaydate";
            dtpPaydate.Size = new Size(247, 27);
            dtpPaydate.TabIndex = 11;
            // 
            // lblEmployeeStatus
            // 
            lblEmployeeStatus.AutoSize = true;
            lblEmployeeStatus.Location = new Point(550, 100);
            lblEmployeeStatus.Name = "lblEmployeeStatus";
            lblEmployeeStatus.Size = new Size(122, 20);
            lblEmployeeStatus.TabIndex = 12;
            lblEmployeeStatus.Text = "Employee Status:";
            // 
            // txtEmployeeStatus
            // 
            txtEmployeeStatus.Location = new Point(684, 100);
            txtEmployeeStatus.Name = "txtEmployeeStatus";
            txtEmployeeStatus.Size = new Size(204, 27);
            txtEmployeeStatus.TabIndex = 13;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Location = new Point(550, 136);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(92, 20);
            lblDepartment.TabIndex = 14;
            lblDepartment.Text = "Department:";
            // 
            // txtDepartment
            // 
            txtDepartment.Location = new Point(684, 133);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(204, 27);
            txtDepartment.TabIndex = 15;
            // 
            // lblCivilStatus
            // 
            lblCivilStatus.AutoSize = true;
            lblCivilStatus.Location = new Point(12, 157);
            lblCivilStatus.Name = "lblCivilStatus";
            lblCivilStatus.Size = new Size(84, 20);
            lblCivilStatus.TabIndex = 16;
            lblCivilStatus.Text = "Civil Status:";
            // 
            // txtCivilStatus
            // 
            txtCivilStatus.Location = new Point(121, 154);
            txtCivilStatus.Name = "txtCivilStatus";
            txtCivilStatus.Size = new Size(227, 27);
            txtCivilStatus.TabIndex = 17;
            // 
            // lblDesignation
            // 
            lblDesignation.AutoSize = true;
            lblDesignation.Location = new Point(12, 190);
            lblDesignation.Name = "lblDesignation";
            lblDesignation.Size = new Size(92, 20);
            lblDesignation.TabIndex = 18;
            lblDesignation.Text = "Designation:";
            // 
            // txtDesignation
            // 
            txtDesignation.Location = new Point(121, 187);
            txtDesignation.Name = "txtDesignation";
            txtDesignation.Size = new Size(227, 27);
            txtDesignation.TabIndex = 19;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(600, 140);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(80, 26);
            btnBrowse.TabIndex = 2;
            btnBrowse.Text = "BROWSE";
            btnBrowse.Click += btnBrowse_Click;
            // 
            // grpBasicPay
            // 
            grpBasicPay.Controls.Add(label1);
            grpBasicPay.Controls.Add(textBox2);
            grpBasicPay.Controls.Add(lblBasicRate);
            grpBasicPay.Controls.Add(txtBasicRate);
            grpBasicPay.Controls.Add(lblBasicHours);
            grpBasicPay.Controls.Add(txtBasicHours);
            grpBasicPay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpBasicPay.Location = new Point(12, 242);
            grpBasicPay.Name = "grpBasicPay";
            grpBasicPay.Size = new Size(531, 138);
            grpBasicPay.TabIndex = 3;
            grpBasicPay.TabStop = false;
            grpBasicPay.Text = "BASIC PAY";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 102);
            label1.Name = "label1";
            label1.Size = new Size(131, 20);
            label1.TabIndex = 5;
            label1.Text = "Income Per Cut Off:";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(234, 99);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(198, 27);
            textBox2.TabIndex = 4;
            // 
            // lblBasicRate
            // 
            lblBasicRate.AutoSize = true;
            lblBasicRate.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBasicRate.Location = new Point(22, 37);
            lblBasicRate.Name = "lblBasicRate";
            lblBasicRate.Size = new Size(84, 20);
            lblBasicRate.TabIndex = 0;
            lblBasicRate.Text = "Rate / Hour:";
            // 
            // txtBasicRate
            // 
            txtBasicRate.Location = new Point(234, 34);
            txtBasicRate.Name = "txtBasicRate";
            txtBasicRate.Size = new Size(198, 27);
            txtBasicRate.TabIndex = 1;
            // 
            // lblBasicHours
            // 
            lblBasicHours.AutoSize = true;
            lblBasicHours.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBasicHours.Location = new Point(21, 69);
            lblBasicHours.Name = "lblBasicHours";
            lblBasicHours.Size = new Size(151, 20);
            lblBasicHours.TabIndex = 2;
            lblBasicHours.Text = "NO. of Hours / Cut Off:";
            // 
            // txtBasicHours
            // 
            txtBasicHours.Location = new Point(234, 66);
            txtBasicHours.Name = "txtBasicHours";
            txtBasicHours.Size = new Size(198, 27);
            txtBasicHours.TabIndex = 3;
            // 
            // grpHonorarium
            // 
            grpHonorarium.Controls.Add(label2);
            grpHonorarium.Controls.Add(textBox3);
            grpHonorarium.Controls.Add(label3);
            grpHonorarium.Controls.Add(textBox4);
            grpHonorarium.Controls.Add(label4);
            grpHonorarium.Controls.Add(textBox5);
            grpHonorarium.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpHonorarium.Location = new Point(12, 386);
            grpHonorarium.Name = "grpHonorarium";
            grpHonorarium.Size = new Size(531, 146);
            grpHonorarium.TabIndex = 4;
            grpHonorarium.TabStop = false;
            grpHonorarium.Text = "HONORARIUM";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 100);
            label2.Name = "label2";
            label2.Size = new Size(143, 20);
            label2.TabIndex = 11;
            label2.Text = "Total Honorarium Pay:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(234, 97);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(198, 27);
            textBox3.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(22, 35);
            label3.Name = "label3";
            label3.Size = new Size(84, 20);
            label3.TabIndex = 6;
            label3.Text = "Rate / Hour:";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(234, 32);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(198, 27);
            textBox4.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(21, 67);
            label4.Name = "label4";
            label4.Size = new Size(151, 20);
            label4.TabIndex = 8;
            label4.Text = "NO. of Hours / Cut Off:";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(234, 64);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(198, 27);
            textBox5.TabIndex = 9;
            // 
            // grpOtherIncome
            // 
            grpOtherIncome.Controls.Add(label5);
            grpOtherIncome.Controls.Add(textBox6);
            grpOtherIncome.Controls.Add(label6);
            grpOtherIncome.Controls.Add(textBox7);
            grpOtherIncome.Controls.Add(label7);
            grpOtherIncome.Controls.Add(textBox8);
            grpOtherIncome.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpOtherIncome.Location = new Point(12, 538);
            grpOtherIncome.Name = "grpOtherIncome";
            grpOtherIncome.Size = new Size(531, 149);
            grpOtherIncome.TabIndex = 5;
            grpOtherIncome.TabStop = false;
            grpOtherIncome.Text = "Other Income";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(21, 98);
            label5.Name = "label5";
            label5.Size = new Size(131, 20);
            label5.TabIndex = 11;
            label5.Text = "Income Per Cut Off:";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(234, 95);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(198, 27);
            textBox6.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(22, 33);
            label6.Name = "label6";
            label6.Size = new Size(84, 20);
            label6.TabIndex = 6;
            label6.Text = "Rate / Hour:";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(234, 30);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(198, 27);
            textBox7.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(21, 65);
            label7.Name = "label7";
            label7.Size = new Size(151, 20);
            label7.TabIndex = 8;
            label7.Text = "NO. of Hours / Cut Off:";
            // 
            // textBox8
            // 
            textBox8.Location = new Point(234, 62);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(198, 27);
            textBox8.TabIndex = 9;
            // 
            // txtGross
            // 
            txtGross.Location = new Point(212, 36);
            txtGross.Name = "txtGross";
            txtGross.Size = new Size(150, 27);
            txtGross.TabIndex = 7;
            // 
            // lblNet
            // 
            lblNet.AutoSize = true;
            lblNet.Location = new Point(102, 70);
            lblNet.Name = "lblNet";
            lblNet.Size = new Size(105, 20);
            lblNet.TabIndex = 8;
            lblNet.Text = "NET INCOME:";
            // 
            // txtNet
            // 
            txtNet.Location = new Point(212, 66);
            txtNet.Name = "txtNet";
            txtNet.Size = new Size(150, 27);
            txtNet.TabIndex = 9;
            // 
            // grpRegularDeductions
            // 
            grpRegularDeductions.Controls.Add(lblSSS);
            grpRegularDeductions.Controls.Add(txtSSS);
            grpRegularDeductions.Controls.Add(lblPhil);
            grpRegularDeductions.Controls.Add(txtPhil);
            grpRegularDeductions.Controls.Add(lblPagibig);
            grpRegularDeductions.Controls.Add(txtPagibig);
            grpRegularDeductions.Controls.Add(lblTax);
            grpRegularDeductions.Controls.Add(txtTax);
            grpRegularDeductions.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpRegularDeductions.Location = new Point(585, 242);
            grpRegularDeductions.Name = "grpRegularDeductions";
            grpRegularDeductions.Size = new Size(704, 187);
            grpRegularDeductions.TabIndex = 10;
            grpRegularDeductions.TabStop = false;
            grpRegularDeductions.Text = "REGULAR DEDUCTIONS";
            // 
            // lblSSS
            // 
            lblSSS.AutoSize = true;
            lblSSS.Font = new Font("Segoe UI Light", 9F);
            lblSSS.Location = new Point(85, 43);
            lblSSS.Name = "lblSSS";
            lblSSS.Size = new Size(113, 20);
            lblSSS.TabIndex = 0;
            lblSSS.Text = "SSS Contribution:";
            // 
            // txtSSS
            // 
            txtSSS.Location = new Point(269, 38);
            txtSSS.Name = "txtSSS";
            txtSSS.Size = new Size(255, 27);
            txtSSS.TabIndex = 1;
            // 
            // lblPhil
            // 
            lblPhil.AutoSize = true;
            lblPhil.Font = new Font("Segoe UI Light", 9F);
            lblPhil.Location = new Point(85, 71);
            lblPhil.Name = "lblPhil";
            lblPhil.Size = new Size(154, 20);
            lblPhil.TabIndex = 2;
            lblPhil.Text = "PhilHealth Contribution:";
            // 
            // txtPhil
            // 
            txtPhil.Location = new Point(269, 71);
            txtPhil.Name = "txtPhil";
            txtPhil.Size = new Size(255, 27);
            txtPhil.TabIndex = 3;
            // 
            // lblPagibig
            // 
            lblPagibig.AutoSize = true;
            lblPagibig.Font = new Font("Segoe UI Light", 9F);
            lblPagibig.Location = new Point(85, 99);
            lblPagibig.Name = "lblPagibig";
            lblPagibig.Size = new Size(136, 20);
            lblPagibig.TabIndex = 4;
            lblPagibig.Text = "Pagibig Contribution:";
            // 
            // txtPagibig
            // 
            txtPagibig.Location = new Point(269, 104);
            txtPagibig.Name = "txtPagibig";
            txtPagibig.Size = new Size(255, 27);
            txtPagibig.TabIndex = 5;
            // 
            // lblTax
            // 
            lblTax.AutoSize = true;
            lblTax.Font = new Font("Segoe UI Light", 9F);
            lblTax.Location = new Point(85, 127);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(31, 20);
            lblTax.TabIndex = 6;
            lblTax.Text = "Tax:";
            // 
            // txtTax
            // 
            txtTax.Location = new Point(269, 137);
            txtTax.Name = "txtTax";
            txtTax.Size = new Size(255, 27);
            txtTax.TabIndex = 7;
            // 
            // txtOthers
            // 
            txtOthers.Location = new Point(140, 30);
            txtOthers.Name = "txtOthers";
            txtOthers.Size = new Size(145, 27);
            txtOthers.TabIndex = 5;
            // 
            // grpDeductionSummary
            // 
            grpDeductionSummary.Controls.Add(lblTotalDeduction);
            grpDeductionSummary.Controls.Add(txtOthers);
            grpDeductionSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDeductionSummary.Location = new Point(643, 729);
            grpDeductionSummary.Name = "grpDeductionSummary";
            grpDeductionSummary.Size = new Size(310, 96);
            grpDeductionSummary.TabIndex = 12;
            grpDeductionSummary.TabStop = false;
            grpDeductionSummary.Text = "DEDUCTION SUMMARY";
            grpDeductionSummary.Enter += grpDeductionSummary_Enter;
            // 
            // lblTotalDeduction
            // 
            lblTotalDeduction.AutoSize = true;
            lblTotalDeduction.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalDeduction.Location = new Point(10, 30);
            lblTotalDeduction.Name = "lblTotalDeduction";
            lblTotalDeduction.Size = new Size(108, 20);
            lblTotalDeduction.TabIndex = 0;
            lblTotalDeduction.Text = "Total Deduction:";
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.FromArgb(64, 64, 64);
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Location = new Point(142, 850);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(104, 28);
            btnCalculate.TabIndex = 13;
            btnCalculate.Text = "CALCULATE";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.FromArgb(64, 64, 64);
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(266, 850);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(104, 28);
            btnNew.TabIndex = 14;
            btnNew.Text = "NEW";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(64, 64, 64);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(389, 850);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(104, 28);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "CANCEL";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(64, 64, 64);
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(512, 850);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(124, 28);
            btnPrint.TabIndex = 16;
            btnPrint.Text = "PRINT PAYSLIP";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnPreview
            // 
            btnPreview.BackColor = Color.FromArgb(64, 64, 64);
            btnPreview.FlatStyle = FlatStyle.Flat;
            btnPreview.ForeColor = Color.White;
            btnPreview.Location = new Point(653, 850);
            btnPreview.Name = "btnPreview";
            btnPreview.Size = new Size(206, 28);
            btnPreview.TabIndex = 17;
            btnPreview.Text = "PREVIEW PAYSLIP DETAILS";
            btnPreview.UseVisualStyleBackColor = false;
            btnPreview.Click += btnPreview_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(64, 64, 64);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(879, 850);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(104, 28);
            btnExit.TabIndex = 18;
            btnExit.Text = "EXIT";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // printDocument
            // 
            printDocument.PrintPage += printDocument_PrintPage;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(88, 36);
            label9.Name = "label9";
            label9.Size = new Size(124, 20);
            label9.TabIndex = 8;
            label9.Text = "GROSS INCOME:";
            // 
            // lblOthers
            // 
            lblOthers.AutoSize = true;
            lblOthers.Font = new Font("Segoe UI Light", 9F);
            lblOthers.Location = new Point(85, 198);
            lblOthers.Name = "lblOthers";
            lblOthers.Size = new Size(54, 20);
            lblOthers.TabIndex = 4;
            lblOthers.Text = "Others:";
            lblOthers.Click += lblOthers_Click;
            // 
            // txtPagibigLoan
            // 
            txtPagibigLoan.Location = new Point(269, 63);
            txtPagibigLoan.Name = "txtPagibigLoan";
            txtPagibigLoan.Size = new Size(256, 27);
            txtPagibigLoan.TabIndex = 3;
            // 
            // lblPagibigLoan
            // 
            lblPagibigLoan.AutoSize = true;
            lblPagibigLoan.Font = new Font("Segoe UI Light", 9F);
            lblPagibigLoan.Location = new Point(80, 66);
            lblPagibigLoan.Name = "lblPagibigLoan";
            lblPagibigLoan.Size = new Size(95, 20);
            lblPagibigLoan.TabIndex = 2;
            lblPagibigLoan.Text = "PAGIBIG Loan:";
            // 
            // txtSSSLoan
            // 
            txtSSSLoan.Location = new Point(269, 30);
            txtSSSLoan.Name = "txtSSSLoan";
            txtSSSLoan.Size = new Size(256, 27);
            txtSSSLoan.TabIndex = 1;
            // 
            // lblSSSLoan
            // 
            lblSSSLoan.AutoSize = true;
            lblSSSLoan.Font = new Font("Segoe UI Light", 9F);
            lblSSSLoan.Location = new Point(80, 33);
            lblSSSLoan.Name = "lblSSSLoan";
            lblSSSLoan.Size = new Size(67, 20);
            lblSSSLoan.TabIndex = 0;
            lblSSSLoan.Text = "SSS Loan:";
            // 
            // grpLoans
            // 
            grpLoans.Controls.Add(label14);
            grpLoans.Controls.Add(textBox13);
            grpLoans.Controls.Add(label12);
            grpLoans.Controls.Add(textBox11);
            grpLoans.Controls.Add(lblOthers);
            grpLoans.Controls.Add(label10);
            grpLoans.Controls.Add(textBox9);
            grpLoans.Controls.Add(label11);
            grpLoans.Controls.Add(textBox10);
            grpLoans.Controls.Add(lblSSSLoan);
            grpLoans.Controls.Add(txtSSSLoan);
            grpLoans.Controls.Add(lblPagibigLoan);
            grpLoans.Controls.Add(txtPagibigLoan);
            grpLoans.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpLoans.Location = new Point(585, 435);
            grpLoans.Name = "grpLoans";
            grpLoans.Size = new Size(704, 277);
            grpLoans.TabIndex = 11;
            grpLoans.TabStop = false;
            grpLoans.Text = "REGULAR DEDUCTIONS";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(85, 231);
            label14.Name = "label14";
            label14.Size = new Size(0, 20);
            label14.TabIndex = 12;
            // 
            // textBox13
            // 
            textBox13.Location = new Point(269, 195);
            textBox13.Name = "textBox13";
            textBox13.Size = new Size(256, 27);
            textBox13.TabIndex = 13;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Light", 9F);
            label12.Location = new Point(80, 165);
            label12.Name = "label12";
            label12.Size = new Size(83, 20);
            label12.TabIndex = 8;
            label12.Text = "Salary Loan:";
            // 
            // textBox11
            // 
            textBox11.Location = new Point(269, 162);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(256, 27);
            textBox11.TabIndex = 9;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Light", 9F);
            label10.Location = new Point(80, 99);
            label10.Name = "label10";
            label10.Size = new Size(155, 20);
            label10.TabIndex = 4;
            label10.Text = "Faculty Savings Deposit:";
            // 
            // textBox9
            // 
            textBox9.Location = new Point(268, 96);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(256, 27);
            textBox9.TabIndex = 5;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Light", 9F);
            label11.Location = new Point(80, 132);
            label11.Name = "label11";
            label11.Size = new Size(138, 20);
            label11.TabIndex = 6;
            label11.Text = "Faculty Savings Loan:";
            label11.Click += label11_Click;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(268, 129);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(256, 27);
            textBox10.TabIndex = 7;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtNet);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(lblNet);
            groupBox1.Controls.Add(txtGross);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(34, 693);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(509, 108);
            groupBox1.TabIndex = 19;
            groupBox1.TabStop = false;
            groupBox1.Text = "INCOME SALARY";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(1370, 1055);
            Controls.Add(groupBox1);
            Controls.Add(grpPersonal);
            Controls.Add(btnBrowse);
            Controls.Add(grpBasicPay);
            Controls.Add(grpHonorarium);
            Controls.Add(grpOtherIncome);
            Controls.Add(grpRegularDeductions);
            Controls.Add(grpLoans);
            Controls.Add(grpDeductionSummary);
            Controls.Add(btnCalculate);
            Controls.Add(btnNew);
            Controls.Add(btnCancel);
            Controls.Add(btnPrint);
            Controls.Add(btnPreview);
            Controls.Add(btnExit);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Payroll - Form1";
            Load += Form1_Load;
            grpPersonal.ResumeLayout(false);
            grpPersonal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDependents).EndInit();
            grpBasicPay.ResumeLayout(false);
            grpBasicPay.PerformLayout();
            grpHonorarium.ResumeLayout(false);
            grpHonorarium.PerformLayout();
            grpOtherIncome.ResumeLayout(false);
            grpOtherIncome.PerformLayout();
            grpRegularDeductions.ResumeLayout(false);
            grpRegularDeductions.PerformLayout();
            grpDeductionSummary.ResumeLayout(false);
            grpDeductionSummary.PerformLayout();
            grpLoans.ResumeLayout(false);
            grpLoans.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpPersonal;
        private System.Windows.Forms.Label lblEmployeeNumber;
        private System.Windows.Forms.TextBox txtEmployeeNumber;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label lblSurname;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.Label lblDependents;
        private System.Windows.Forms.NumericUpDown numDependents;
        private System.Windows.Forms.Label lblPaydate;
        private System.Windows.Forms.DateTimePicker dtpPaydate;
        private System.Windows.Forms.Label lblEmployeeStatus;
        private System.Windows.Forms.TextBox txtEmployeeStatus;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Label lblCivilStatus;
        private System.Windows.Forms.TextBox txtCivilStatus;
        private System.Windows.Forms.Label lblDesignation;
        private System.Windows.Forms.TextBox txtDesignation;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Button btnBrowse;

        private System.Windows.Forms.GroupBox grpBasicPay;
        private System.Windows.Forms.Label lblBasicRate;
        private System.Windows.Forms.TextBox txtBasicRate;
        private System.Windows.Forms.Label lblBasicHours;
        private System.Windows.Forms.TextBox txtBasicHours;

        private System.Windows.Forms.GroupBox grpHonorarium;

        private System.Windows.Forms.GroupBox grpOtherIncome;
        private System.Windows.Forms.Label lblOtherTotal;
        private System.Windows.Forms.TextBox txtOtherTotal;
        private System.Windows.Forms.TextBox txtGross;
        private System.Windows.Forms.Label lblNet;
        private System.Windows.Forms.TextBox txtNet;

        private System.Windows.Forms.GroupBox grpRegularDeductions;
        private System.Windows.Forms.Label lblSSS;
        private System.Windows.Forms.TextBox txtSSS;
        private System.Windows.Forms.Label lblPhil;
        private System.Windows.Forms.TextBox txtPhil;
        private System.Windows.Forms.Label lblPagibig;
        private System.Windows.Forms.TextBox txtPagibig;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.TextBox txtTax;
        private System.Windows.Forms.Label lblSalaryLoan;
        private System.Windows.Forms.TextBox txtSalaryLoan;
        private System.Windows.Forms.Label lblFacultySavingsDeposit;
        private System.Windows.Forms.TextBox txtFacultySavingsDeposit;
        private System.Windows.Forms.Label lblFacultySavingLoan;
        private System.Windows.Forms.TextBox txtFacultySavingLoan;
        private System.Windows.Forms.ComboBox cmbOthers;
        private System.Windows.Forms.TextBox txtOthers;

        private System.Windows.Forms.GroupBox grpDeductionSummary;
        private System.Windows.Forms.Label lblTotalDeduction;

        private System.Windows.Forms.Label lblIncomePerCutOff;
        private System.Windows.Forms.TextBox txtIncomePerCutOff;
        private System.Windows.Forms.Label lblHonorTotal;
        private System.Windows.Forms.TextBox txtHonorTotal;

        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnExit;

        private System.Drawing.Printing.PrintDocument printDocument;

        #endregion

        private Button button1;
        private TextBox textBox1;
        private Label label1;
        private TextBox textBox2;
        private Label label2;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox4;
        private Label label4;
        private TextBox textBox5;
        private Label label5;
        private TextBox textBox6;
        private Label label6;
        private TextBox textBox7;
        private Label label7;
        private TextBox textBox8;
        private Label label9;
        private Label lblOthers;
        private TextBox txtPagibigLoan;
        private Label lblPagibigLoan;
        private TextBox txtSSSLoan;
        private Label lblSSSLoan;
        private GroupBox grpLoans;
        private Label label14;
        private TextBox textBox13;
        private Label label12;
        private TextBox textBox11;
        private Label label10;
        private TextBox textBox9;
        private Label label11;
        private TextBox textBox10;
        private GroupBox groupBox1;
    }
}
