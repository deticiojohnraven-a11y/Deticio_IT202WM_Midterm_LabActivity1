namespace Deticio_IT202WM_Midterm_LabActivity1;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();

        this.pnlHeader = new Panel();
        this.lblTitle = new Label();

        this.pnlEmployee = new Panel();
        this.lblEmpInfo = new Label();
        this.lblEmpNumber = new Label();
        this.txtEmpNumber = new TextBox();
        this.lblDepartmentL = new Label();
        this.txtDepartment = new TextBox();
        this.lblFirstnameL = new Label();
        this.txtFirstname = new TextBox();
        this.lblMiddleNameL = new Label();
        this.txtMiddleName = new TextBox();
        this.lblSurnameL = new Label();
        this.txtSurname = new TextBox();
        this.lblCivilStatus = new Label();
        this.cmbCivilStatus = new ComboBox();
        this.lblQualifiedDep = new Label();
        this.cmbQualifiedDependents = new ComboBox();
        this.lblPaydateL = new Label();
        this.dtpPaydate = new DateTimePicker();
        this.lblEmpStatusL = new Label();
        this.cmbEmpStatus = new ComboBox();
        this.lblDesignationL = new Label();
        this.txtDesignation = new TextBox();

        this.pnlIncome = new Panel();
        this.lblIncomeTitle = new Label();
        this.lblIncomeHeader = new Label();
        this.lblRateHeader = new Label();
        this.lblHoursHeader = new Label();
        this.lblIncomePerHeader = new Label();

        this.lblBasicL = new Label();
        this.txtBasicRate = new TextBox();
        this.txtBasicHours = new TextBox();
        this.txtBasicIncome = new TextBox();

        this.lblHonorL = new Label();
        this.txtHonorRate = new TextBox();
        this.txtHonorHours = new TextBox();
        this.txtHonorIncome = new TextBox();

        this.lblOtherIncomeL = new Label();
        this.txtOtherRate = new TextBox();
        this.txtOtherHours = new TextBox();
        this.txtOtherIncome = new TextBox();

        this.pnlDeductions = new Panel();
        this.lblDeductTitle = new Label();
        this.lblRegularDed = new Label();
        this.lblSSSContribL = new Label();
        this.txtSSSContrib = new TextBox();
        this.lblPhilHealthL = new Label();
        this.txtPhilHealthContrib = new TextBox();
        this.lblPagIBIGL = new Label();
        this.txtPagIBIGContrib = new TextBox();
        this.lblIncomeTaxL = new Label();
        this.txtIncomeTax = new TextBox();

        this.lblOtherDed = new Label();
        this.lblSSSLoanL = new Label();
        this.txtSSSLoan = new TextBox();
        this.lblPagIBIGLoanL = new Label();
        this.txtPagIBIGLoan = new TextBox();
        this.lblFacSavingsDepL = new Label();
        this.txtFacSavingsDeposit = new TextBox();
        this.lblFacSavingsLoanL = new Label();
        this.txtFacSavingsLoan = new TextBox();
        this.lblSalaryLoanL = new Label();
        this.txtSalaryLoan = new TextBox();
        this.lblOtherLoansL = new Label();
        this.txtOtherLoans = new TextBox();

        this.pnlSummary = new Panel();
        this.lblSummaryTitle = new Label();
        this.lblGrossIncomeL = new Label();
        this.txtGrossIncome = new TextBox();
        this.lblTotalDeductionsL = new Label();
        this.txtTotalDeductions = new TextBox();
        this.lblNetIncomeL = new Label();
        this.txtNetIncome = new TextBox();

        this.pnlButtons = new Panel();
        this.btnGrossIncome = new Button();
        this.btnNetIncome = new Button();
        this.btnNew = new Button();
        this.btnSave = new Button();

        Color headerBg = Color.FromArgb(30, 120, 180);
        Color sectionBg = Color.FromArgb(240, 248, 255);
        Color sectionBorder = Color.FromArgb(173, 216, 230);
        Color labelColor = Color.FromArgb(30, 80, 130);
        Font labelFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        Font boldFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        Font sectionFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);

        this.SuspendLayout();

        this.Text = "Se-Ri's Choice Payroll System";
        this.Size = new Size(1000, 820);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.White;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        this.pnlHeader.Location = new Point(0, 0);
        this.pnlHeader.Size = new Size(1000, 65);
        this.pnlHeader.BackColor = headerBg;
        this.Controls.Add(this.pnlHeader);

        this.lblTitle.Text = "SE-RI'S CHOICE PAYROLL SYSTEM";
        this.lblTitle.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
        this.lblTitle.ForeColor = Color.White;
        this.lblTitle.AutoSize = false;
        this.lblTitle.Size = new Size(1000, 65);
        this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        this.lblTitle.Location = new Point(0, 0);
        this.pnlHeader.Controls.Add(this.lblTitle);

        this.pnlEmployee.Location = new Point(10, 75);
        this.pnlEmployee.Size = new Size(480, 250);
        this.pnlEmployee.BackColor = sectionBg;
        this.pnlEmployee.BorderStyle = BorderStyle.FixedSingle;
        this.Controls.Add(this.pnlEmployee);

        this.lblEmpInfo.Text = "EMPLOYEE INFORMATION";
        this.lblEmpInfo.Font = sectionFont;
        this.lblEmpInfo.ForeColor = Color.White;
        this.lblEmpInfo.BackColor = Color.FromArgb(70, 160, 210);
        this.lblEmpInfo.Location = new Point(0, 0);
        this.lblEmpInfo.Size = new Size(480, 26);
        this.lblEmpInfo.TextAlign = ContentAlignment.MiddleCenter;
        this.pnlEmployee.Controls.Add(this.lblEmpInfo);

        int ey = 35;
        int elx = 10, erx = 250, fw = 110, sw = 200;

        this.lblEmpNumber.Text = "Employee Number:"; this.lblEmpNumber.Font = labelFont; this.lblEmpNumber.ForeColor = labelColor;
        this.lblEmpNumber.Location = new Point(elx, ey); this.lblEmpNumber.AutoSize = true; this.pnlEmployee.Controls.Add(this.lblEmpNumber);
        this.txtEmpNumber.Location = new Point(elx + fw + 5, ey - 2); this.txtEmpNumber.Size = new Size(120, 22); this.pnlEmployee.Controls.Add(this.txtEmpNumber);

        this.lblDepartmentL.Text = "Department:"; this.lblDepartmentL.Font = labelFont; this.lblDepartmentL.ForeColor = labelColor;
        this.lblDepartmentL.Location = new Point(erx, ey); this.lblDepartmentL.AutoSize = true; this.pnlEmployee.Controls.Add(this.lblDepartmentL);
        this.txtDepartment.Location = new Point(erx + 80, ey - 2); this.txtDepartment.Size = new Size(130, 22); this.pnlEmployee.Controls.Add(this.txtDepartment);

        ey += 30;
        this.lblFirstnameL.Text = "First Name:"; this.lblFirstnameL.Font = labelFont; this.lblFirstnameL.ForeColor = labelColor;
        this.lblFirstnameL.Location = new Point(elx, ey); this.lblFirstnameL.AutoSize = true; this.pnlEmployee.Controls.Add(this.lblFirstnameL);
        this.txtFirstname.Location = new Point(elx + fw + 5, ey - 2); this.txtFirstname.Size = new Size(120, 22); this.pnlEmployee.Controls.Add(this.txtFirstname);

        this.lblMiddleNameL.Text = "Middle Name:"; this.lblMiddleNameL.Font = labelFont; this.lblMiddleNameL.ForeColor = labelColor;
        this.lblMiddleNameL.Location = new Point(erx, ey); this.lblMiddleNameL.AutoSize = true; this.pnlEmployee.Controls.Add(this.lblMiddleNameL);
        this.txtMiddleName.Location = new Point(erx + 80, ey - 2); this.txtMiddleName.Size = new Size(130, 22); this.pnlEmployee.Controls.Add(this.txtMiddleName);

        ey += 30;
        this.lblSurnameL.Text = "Surname:"; this.lblSurnameL.Font = labelFont; this.lblSurnameL.ForeColor = labelColor;
        this.lblSurnameL.Location = new Point(elx, ey); this.lblSurnameL.AutoSize = true; this.pnlEmployee.Controls.Add(this.lblSurnameL);
        this.txtSurname.Location = new Point(elx + fw + 5, ey - 2); this.txtSurname.Size = new Size(120, 22); this.pnlEmployee.Controls.Add(this.txtSurname);

        this.lblCivilStatus.Text = "Civil Status:"; this.lblCivilStatus.Font = labelFont; this.lblCivilStatus.ForeColor = labelColor;
        this.lblCivilStatus.Location = new Point(erx, ey); this.lblCivilStatus.AutoSize = true; this.pnlEmployee.Controls.Add(this.lblCivilStatus);
        this.cmbCivilStatus.Location = new Point(erx + 80, ey - 2); this.cmbCivilStatus.Size = new Size(130, 22);
        this.cmbCivilStatus.Items.AddRange(new string[] { "Single", "Married", "Widowed", "Separated" });
        this.cmbCivilStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        this.pnlEmployee.Controls.Add(this.cmbCivilStatus);

        ey += 30;
        this.lblQualifiedDep.Text = "Qual. Dependents:"; this.lblQualifiedDep.Font = labelFont; this.lblQualifiedDep.ForeColor = labelColor;
        this.lblQualifiedDep.Location = new Point(elx, ey); this.lblQualifiedDep.AutoSize = true; this.pnlEmployee.Controls.Add(this.lblQualifiedDep);
        this.cmbQualifiedDependents.Location = new Point(elx + fw + 25, ey - 2); this.cmbQualifiedDependents.Size = new Size(95, 22);
        this.cmbQualifiedDependents.Items.AddRange(new string[] { "0", "1", "2", "3", "4" });
        this.cmbQualifiedDependents.DropDownStyle = ComboBoxStyle.DropDownList;
        this.pnlEmployee.Controls.Add(this.cmbQualifiedDependents);

        this.lblPaydateL.Text = "Pay Date:"; this.lblPaydateL.Font = labelFont; this.lblPaydateL.ForeColor = labelColor;
        this.lblPaydateL.Location = new Point(erx, ey); this.lblPaydateL.AutoSize = true; this.pnlEmployee.Controls.Add(this.lblPaydateL);
        this.dtpPaydate.Location = new Point(erx + 80, ey - 2); this.dtpPaydate.Size = new Size(130, 22);
        this.pnlEmployee.Controls.Add(this.dtpPaydate);

        ey += 30;
        this.lblEmpStatusL.Text = "Employee Status:"; this.lblEmpStatusL.Font = labelFont; this.lblEmpStatusL.ForeColor = labelColor;
        this.lblEmpStatusL.Location = new Point(elx, ey); this.lblEmpStatusL.AutoSize = true; this.pnlEmployee.Controls.Add(this.lblEmpStatusL);
        this.cmbEmpStatus.Location = new Point(elx + fw + 25, ey - 2); this.cmbEmpStatus.Size = new Size(95, 22);
        this.cmbEmpStatus.Items.AddRange(new string[] { "Regular", "Contractual", "Part-time", "Probationary" });
        this.cmbEmpStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        this.pnlEmployee.Controls.Add(this.cmbEmpStatus);

        this.lblDesignationL.Text = "Designation:"; this.lblDesignationL.Font = labelFont; this.lblDesignationL.ForeColor = labelColor;
        this.lblDesignationL.Location = new Point(erx, ey); this.lblDesignationL.AutoSize = true; this.pnlEmployee.Controls.Add(this.lblDesignationL);
        this.txtDesignation.Location = new Point(erx + 80, ey - 2); this.txtDesignation.Size = new Size(130, 22); this.pnlEmployee.Controls.Add(this.txtDesignation);

        this.pnlIncome.Location = new Point(500, 75);
        this.pnlIncome.Size = new Size(480, 180);
        this.pnlIncome.BackColor = sectionBg;
        this.pnlIncome.BorderStyle = BorderStyle.FixedSingle;
        this.Controls.Add(this.pnlIncome);

        this.lblIncomeTitle.Text = "INCOME";
        this.lblIncomeTitle.Font = sectionFont;
        this.lblIncomeTitle.ForeColor = Color.White;
        this.lblIncomeTitle.BackColor = Color.FromArgb(70, 160, 210);
        this.lblIncomeTitle.Location = new Point(0, 0);
        this.lblIncomeTitle.Size = new Size(480, 26);
        this.lblIncomeTitle.TextAlign = ContentAlignment.MiddleCenter;
        this.pnlIncome.Controls.Add(this.lblIncomeTitle);

        this.lblIncomeHeader.Text = ""; this.lblIncomeHeader.Location = new Point(10, 30); this.lblIncomeHeader.AutoSize = true; this.pnlIncome.Controls.Add(this.lblIncomeHeader);
        this.lblRateHeader.Text = "Rate / Hour"; this.lblRateHeader.Font = boldFont; this.lblRateHeader.ForeColor = labelColor;
        this.lblRateHeader.Location = new Point(145, 30); this.lblRateHeader.AutoSize = true; this.pnlIncome.Controls.Add(this.lblRateHeader);
        this.lblHoursHeader.Text = "No. of Hours"; this.lblHoursHeader.Font = boldFont; this.lblHoursHeader.ForeColor = labelColor;
        this.lblHoursHeader.Location = new Point(255, 30); this.lblHoursHeader.AutoSize = true; this.pnlIncome.Controls.Add(this.lblHoursHeader);
        this.lblIncomePerHeader.Text = "Income / Cut Off"; this.lblIncomePerHeader.Font = boldFont; this.lblIncomePerHeader.ForeColor = labelColor;
        this.lblIncomePerHeader.Location = new Point(365, 30); this.lblIncomePerHeader.AutoSize = true; this.pnlIncome.Controls.Add(this.lblIncomePerHeader);

        int iy = 55;
        this.lblBasicL.Text = "Basic Income:"; this.lblBasicL.Font = labelFont; this.lblBasicL.ForeColor = labelColor;
        this.lblBasicL.Location = new Point(10, iy + 3); this.lblBasicL.AutoSize = true; this.pnlIncome.Controls.Add(this.lblBasicL);
        this.txtBasicRate.Location = new Point(145, iy); this.txtBasicRate.Size = new Size(100, 22); this.pnlIncome.Controls.Add(this.txtBasicRate);
        this.txtBasicHours.Location = new Point(255, iy); this.txtBasicHours.Size = new Size(100, 22); this.pnlIncome.Controls.Add(this.txtBasicHours);
        this.txtBasicIncome.Location = new Point(365, iy); this.txtBasicIncome.Size = new Size(100, 22); this.txtBasicIncome.ReadOnly = true; this.txtBasicIncome.BackColor = Color.FromArgb(220, 240, 255); this.pnlIncome.Controls.Add(this.txtBasicIncome);

        iy += 30;
        this.lblHonorL.Text = "Honorarium:"; this.lblHonorL.Font = labelFont; this.lblHonorL.ForeColor = labelColor;
        this.lblHonorL.Location = new Point(10, iy + 3); this.lblHonorL.AutoSize = true; this.pnlIncome.Controls.Add(this.lblHonorL);
        this.txtHonorRate.Location = new Point(145, iy); this.txtHonorRate.Size = new Size(100, 22); this.pnlIncome.Controls.Add(this.txtHonorRate);
        this.txtHonorHours.Location = new Point(255, iy); this.txtHonorHours.Size = new Size(100, 22); this.pnlIncome.Controls.Add(this.txtHonorHours);
        this.txtHonorIncome.Location = new Point(365, iy); this.txtHonorIncome.Size = new Size(100, 22); this.txtHonorIncome.ReadOnly = true; this.txtHonorIncome.BackColor = Color.FromArgb(220, 240, 255); this.pnlIncome.Controls.Add(this.txtHonorIncome);

        iy += 30;
        this.lblOtherIncomeL.Text = "Other Income:"; this.lblOtherIncomeL.Font = labelFont; this.lblOtherIncomeL.ForeColor = labelColor;
        this.lblOtherIncomeL.Location = new Point(10, iy + 3); this.lblOtherIncomeL.AutoSize = true; this.pnlIncome.Controls.Add(this.lblOtherIncomeL);
        this.txtOtherRate.Location = new Point(145, iy); this.txtOtherRate.Size = new Size(100, 22); this.pnlIncome.Controls.Add(this.txtOtherRate);
        this.txtOtherHours.Location = new Point(255, iy); this.txtOtherHours.Size = new Size(100, 22); this.pnlIncome.Controls.Add(this.txtOtherHours);
        this.txtOtherIncome.Location = new Point(365, iy); this.txtOtherIncome.Size = new Size(100, 22); this.txtOtherIncome.ReadOnly = true; this.txtOtherIncome.BackColor = Color.FromArgb(220, 240, 255); this.pnlIncome.Controls.Add(this.txtOtherIncome);

        this.pnlDeductions.Location = new Point(10, 335);
        this.pnlDeductions.Size = new Size(480, 390);
        this.pnlDeductions.BackColor = sectionBg;
        this.pnlDeductions.BorderStyle = BorderStyle.FixedSingle;
        this.Controls.Add(this.pnlDeductions);

        this.lblDeductTitle.Text = "DEDUCTIONS";
        this.lblDeductTitle.Font = sectionFont;
        this.lblDeductTitle.ForeColor = Color.White;
        this.lblDeductTitle.BackColor = Color.FromArgb(70, 160, 210);
        this.lblDeductTitle.Location = new Point(0, 0);
        this.lblDeductTitle.Size = new Size(480, 26);
        this.lblDeductTitle.TextAlign = ContentAlignment.MiddleCenter;
        this.pnlDeductions.Controls.Add(this.lblDeductTitle);

        this.lblRegularDed.Text = "Regular Deductions";
        this.lblRegularDed.Font = boldFont;
        this.lblRegularDed.ForeColor = labelColor;
        this.lblRegularDed.Location = new Point(10, 35);
        this.lblRegularDed.AutoSize = true;
        this.pnlDeductions.Controls.Add(this.lblRegularDed);

        int dy = 58;
        this.lblSSSContribL.Text = "SSS Contribution:"; this.lblSSSContribL.Font = labelFont; this.lblSSSContribL.ForeColor = labelColor;
        this.lblSSSContribL.Location = new Point(20, dy + 3); this.lblSSSContribL.AutoSize = true; this.pnlDeductions.Controls.Add(this.lblSSSContribL);
        this.txtSSSContrib.Location = new Point(200, dy); this.txtSSSContrib.Size = new Size(150, 22); this.txtSSSContrib.ReadOnly = true; this.txtSSSContrib.BackColor = Color.FromArgb(220, 240, 255); this.pnlDeductions.Controls.Add(this.txtSSSContrib);

        dy += 30;
        this.lblPhilHealthL.Text = "PhilHealth Contribution:"; this.lblPhilHealthL.Font = labelFont; this.lblPhilHealthL.ForeColor = labelColor;
        this.lblPhilHealthL.Location = new Point(20, dy + 3); this.lblPhilHealthL.AutoSize = true; this.pnlDeductions.Controls.Add(this.lblPhilHealthL);
        this.txtPhilHealthContrib.Location = new Point(200, dy); this.txtPhilHealthContrib.Size = new Size(150, 22); this.txtPhilHealthContrib.ReadOnly = true; this.txtPhilHealthContrib.BackColor = Color.FromArgb(220, 240, 255); this.pnlDeductions.Controls.Add(this.txtPhilHealthContrib);

        dy += 30;
        this.lblPagIBIGL.Text = "Pag-IBIG Contribution:"; this.lblPagIBIGL.Font = labelFont; this.lblPagIBIGL.ForeColor = labelColor;
        this.lblPagIBIGL.Location = new Point(20, dy + 3); this.lblPagIBIGL.AutoSize = true; this.pnlDeductions.Controls.Add(this.lblPagIBIGL);
        this.txtPagIBIGContrib.Location = new Point(200, dy); this.txtPagIBIGContrib.Size = new Size(150, 22); this.txtPagIBIGContrib.ReadOnly = true; this.txtPagIBIGContrib.BackColor = Color.FromArgb(220, 240, 255); this.pnlDeductions.Controls.Add(this.txtPagIBIGContrib);

        dy += 30;
        this.lblIncomeTaxL.Text = "Income Tax Contribution:"; this.lblIncomeTaxL.Font = labelFont; this.lblIncomeTaxL.ForeColor = labelColor;
        this.lblIncomeTaxL.Location = new Point(20, dy + 3); this.lblIncomeTaxL.AutoSize = true; this.pnlDeductions.Controls.Add(this.lblIncomeTaxL);
        this.txtIncomeTax.Location = new Point(200, dy); this.txtIncomeTax.Size = new Size(150, 22); this.txtIncomeTax.ReadOnly = true; this.txtIncomeTax.BackColor = Color.FromArgb(220, 240, 255); this.pnlDeductions.Controls.Add(this.txtIncomeTax);

        dy += 35;
        this.lblOtherDed.Text = "Other Deductions";
        this.lblOtherDed.Font = boldFont;
        this.lblOtherDed.ForeColor = labelColor;
        this.lblOtherDed.Location = new Point(10, dy);
        this.lblOtherDed.AutoSize = true;
        this.pnlDeductions.Controls.Add(this.lblOtherDed);

        dy += 25;
        this.lblSSSLoanL.Text = "SSS Loan:"; this.lblSSSLoanL.Font = labelFont; this.lblSSSLoanL.ForeColor = labelColor;
        this.lblSSSLoanL.Location = new Point(20, dy + 3); this.lblSSSLoanL.AutoSize = true; this.pnlDeductions.Controls.Add(this.lblSSSLoanL);
        this.txtSSSLoan.Location = new Point(200, dy); this.txtSSSLoan.Size = new Size(150, 22); this.pnlDeductions.Controls.Add(this.txtSSSLoan);

        dy += 30;
        this.lblPagIBIGLoanL.Text = "Pag-IBIG Loan:"; this.lblPagIBIGLoanL.Font = labelFont; this.lblPagIBIGLoanL.ForeColor = labelColor;
        this.lblPagIBIGLoanL.Location = new Point(20, dy + 3); this.lblPagIBIGLoanL.AutoSize = true; this.pnlDeductions.Controls.Add(this.lblPagIBIGLoanL);
        this.txtPagIBIGLoan.Location = new Point(200, dy); this.txtPagIBIGLoan.Size = new Size(150, 22); this.pnlDeductions.Controls.Add(this.txtPagIBIGLoan);

        dy += 30;
        this.lblFacSavingsDepL.Text = "Faculty Savings Deposit:"; this.lblFacSavingsDepL.Font = labelFont; this.lblFacSavingsDepL.ForeColor = labelColor;
        this.lblFacSavingsDepL.Location = new Point(20, dy + 3); this.lblFacSavingsDepL.AutoSize = true; this.pnlDeductions.Controls.Add(this.lblFacSavingsDepL);
        this.txtFacSavingsDeposit.Location = new Point(200, dy); this.txtFacSavingsDeposit.Size = new Size(150, 22); this.pnlDeductions.Controls.Add(this.txtFacSavingsDeposit);

        dy += 30;
        this.lblFacSavingsLoanL.Text = "Faculty Savings Loan:"; this.lblFacSavingsLoanL.Font = labelFont; this.lblFacSavingsLoanL.ForeColor = labelColor;
        this.lblFacSavingsLoanL.Location = new Point(20, dy + 3); this.lblFacSavingsLoanL.AutoSize = true; this.pnlDeductions.Controls.Add(this.lblFacSavingsLoanL);
        this.txtFacSavingsLoan.Location = new Point(200, dy); this.txtFacSavingsLoan.Size = new Size(150, 22); this.pnlDeductions.Controls.Add(this.txtFacSavingsLoan);

        dy += 30;
        this.lblSalaryLoanL.Text = "Salary Loan:"; this.lblSalaryLoanL.Font = labelFont; this.lblSalaryLoanL.ForeColor = labelColor;
        this.lblSalaryLoanL.Location = new Point(20, dy + 3); this.lblSalaryLoanL.AutoSize = true; this.pnlDeductions.Controls.Add(this.lblSalaryLoanL);
        this.txtSalaryLoan.Location = new Point(200, dy); this.txtSalaryLoan.Size = new Size(150, 22); this.pnlDeductions.Controls.Add(this.txtSalaryLoan);

        dy += 30;
        this.lblOtherLoansL.Text = "Other Loans:"; this.lblOtherLoansL.Font = labelFont; this.lblOtherLoansL.ForeColor = labelColor;
        this.lblOtherLoansL.Location = new Point(20, dy + 3); this.lblOtherLoansL.AutoSize = true; this.pnlDeductions.Controls.Add(this.lblOtherLoansL);
        this.txtOtherLoans.Location = new Point(200, dy); this.txtOtherLoans.Size = new Size(150, 22); this.pnlDeductions.Controls.Add(this.txtOtherLoans);

        this.pnlSummary.Location = new Point(500, 265);
        this.pnlSummary.Size = new Size(480, 160);
        this.pnlSummary.BackColor = sectionBg;
        this.pnlSummary.BorderStyle = BorderStyle.FixedSingle;
        this.Controls.Add(this.pnlSummary);

        this.lblSummaryTitle.Text = "SUMMARY";
        this.lblSummaryTitle.Font = sectionFont;
        this.lblSummaryTitle.ForeColor = Color.White;
        this.lblSummaryTitle.BackColor = Color.FromArgb(70, 160, 210);
        this.lblSummaryTitle.Location = new Point(0, 0);
        this.lblSummaryTitle.Size = new Size(480, 26);
        this.lblSummaryTitle.TextAlign = ContentAlignment.MiddleCenter;
        this.pnlSummary.Controls.Add(this.lblSummaryTitle);

        int sy = 40;
        this.lblGrossIncomeL.Text = "Gross Income:"; this.lblGrossIncomeL.Font = boldFont; this.lblGrossIncomeL.ForeColor = labelColor;
        this.lblGrossIncomeL.Location = new Point(20, sy + 3); this.lblGrossIncomeL.AutoSize = true; this.pnlSummary.Controls.Add(this.lblGrossIncomeL);
        this.txtGrossIncome.Location = new Point(200, sy); this.txtGrossIncome.Size = new Size(200, 22); this.txtGrossIncome.ReadOnly = true; this.txtGrossIncome.BackColor = Color.FromArgb(200, 235, 255); this.txtGrossIncome.Font = boldFont; this.pnlSummary.Controls.Add(this.txtGrossIncome);

        sy += 35;
        this.lblTotalDeductionsL.Text = "Total Deductions:"; this.lblTotalDeductionsL.Font = boldFont; this.lblTotalDeductionsL.ForeColor = labelColor;
        this.lblTotalDeductionsL.Location = new Point(20, sy + 3); this.lblTotalDeductionsL.AutoSize = true; this.pnlSummary.Controls.Add(this.lblTotalDeductionsL);
        this.txtTotalDeductions.Location = new Point(200, sy); this.txtTotalDeductions.Size = new Size(200, 22); this.txtTotalDeductions.ReadOnly = true; this.txtTotalDeductions.BackColor = Color.FromArgb(200, 235, 255); this.txtTotalDeductions.Font = boldFont; this.pnlSummary.Controls.Add(this.txtTotalDeductions);

        sy += 35;
        this.lblNetIncomeL.Text = "Net Income:"; this.lblNetIncomeL.Font = boldFont; this.lblNetIncomeL.ForeColor = labelColor;
        this.lblNetIncomeL.Location = new Point(20, sy + 3); this.lblNetIncomeL.AutoSize = true; this.pnlSummary.Controls.Add(this.lblNetIncomeL);
        this.txtNetIncome.Location = new Point(200, sy); this.txtNetIncome.Size = new Size(200, 22); this.txtNetIncome.ReadOnly = true; this.txtNetIncome.BackColor = Color.FromArgb(200, 235, 255); this.txtNetIncome.Font = boldFont; this.pnlSummary.Controls.Add(this.txtNetIncome);

        this.pnlButtons.Location = new Point(500, 435);
        this.pnlButtons.Size = new Size(480, 290);
        this.pnlButtons.BackColor = sectionBg;
        this.pnlButtons.BorderStyle = BorderStyle.FixedSingle;
        this.Controls.Add(this.pnlButtons);

        this.btnGrossIncome.Text = "CALCULATE\nGROSS INCOME";
        this.btnGrossIncome.Location = new Point(20, 30);
        this.btnGrossIncome.Size = new Size(200, 60);
        this.btnGrossIncome.BackColor = Color.FromArgb(30, 120, 180);
        this.btnGrossIncome.ForeColor = Color.White;
        this.btnGrossIncome.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        this.btnGrossIncome.FlatStyle = FlatStyle.Flat;
        this.btnGrossIncome.FlatAppearance.BorderSize = 0;
        this.btnGrossIncome.Cursor = Cursors.Hand;
        this.btnGrossIncome.Click += new EventHandler(this.btnGrossIncome_Click);
        this.pnlButtons.Controls.Add(this.btnGrossIncome);

        this.btnNetIncome.Text = "CALCULATE\nNET INCOME";
        this.btnNetIncome.Location = new Point(250, 30);
        this.btnNetIncome.Size = new Size(200, 60);
        this.btnNetIncome.BackColor = Color.FromArgb(0, 160, 120);
        this.btnNetIncome.ForeColor = Color.White;
        this.btnNetIncome.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        this.btnNetIncome.FlatStyle = FlatStyle.Flat;
        this.btnNetIncome.FlatAppearance.BorderSize = 0;
        this.btnNetIncome.Cursor = Cursors.Hand;
        this.btnNetIncome.Click += new EventHandler(this.btnNetIncome_Click);
        this.pnlButtons.Controls.Add(this.btnNetIncome);

        this.btnNew.Text = "NEW";
        this.btnNew.Location = new Point(20, 120);
        this.btnNew.Size = new Size(200, 50);
        this.btnNew.BackColor = Color.FromArgb(200, 120, 0);
        this.btnNew.ForeColor = Color.White;
        this.btnNew.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        this.btnNew.FlatStyle = FlatStyle.Flat;
        this.btnNew.FlatAppearance.BorderSize = 0;
        this.btnNew.Cursor = Cursors.Hand;
        this.btnNew.Click += new EventHandler(this.btnNew_Click);
        this.pnlButtons.Controls.Add(this.btnNew);

        this.btnSave.Text = "SAVE / VIEW PAYSLIP";
        this.btnSave.Location = new Point(250, 120);
        this.btnSave.Size = new Size(200, 50);
        this.btnSave.BackColor = Color.FromArgb(100, 60, 180);
        this.btnSave.ForeColor = Color.White;
        this.btnSave.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        this.btnSave.FlatStyle = FlatStyle.Flat;
        this.btnSave.FlatAppearance.BorderSize = 0;
        this.btnSave.Cursor = Cursors.Hand;
        this.btnSave.Click += new EventHandler(this.btnSave_Click);
        this.pnlButtons.Controls.Add(this.btnSave);

        this.ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblTitle;
    private Panel pnlEmployee;
    private Label lblEmpInfo;
    private Label lblEmpNumber;
    private TextBox txtEmpNumber;
    private Label lblDepartmentL;
    private TextBox txtDepartment;
    private Label lblFirstnameL;
    private TextBox txtFirstname;
    private Label lblMiddleNameL;
    private TextBox txtMiddleName;
    private Label lblSurnameL;
    private TextBox txtSurname;
    private Label lblCivilStatus;
    private ComboBox cmbCivilStatus;
    private Label lblQualifiedDep;
    private ComboBox cmbQualifiedDependents;
    private Label lblPaydateL;
    private DateTimePicker dtpPaydate;
    private Label lblEmpStatusL;
    private ComboBox cmbEmpStatus;
    private Label lblDesignationL;
    private TextBox txtDesignation;
    private Panel pnlIncome;
    private Label lblIncomeTitle;
    private Label lblIncomeHeader;
    private Label lblRateHeader;
    private Label lblHoursHeader;
    private Label lblIncomePerHeader;
    private Label lblBasicL;
    private TextBox txtBasicRate;
    private TextBox txtBasicHours;
    private TextBox txtBasicIncome;
    private Label lblHonorL;
    private TextBox txtHonorRate;
    private TextBox txtHonorHours;
    private TextBox txtHonorIncome;
    private Label lblOtherIncomeL;
    private TextBox txtOtherRate;
    private TextBox txtOtherHours;
    private TextBox txtOtherIncome;
    private Panel pnlDeductions;
    private Label lblDeductTitle;
    private Label lblRegularDed;
    private Label lblSSSContribL;
    private TextBox txtSSSContrib;
    private Label lblPhilHealthL;
    private TextBox txtPhilHealthContrib;
    private Label lblPagIBIGL;
    private TextBox txtPagIBIGContrib;
    private Label lblIncomeTaxL;
    private TextBox txtIncomeTax;
    private Label lblOtherDed;
    private Label lblSSSLoanL;
    private TextBox txtSSSLoan;
    private Label lblPagIBIGLoanL;
    private TextBox txtPagIBIGLoan;
    private Label lblFacSavingsDepL;
    private TextBox txtFacSavingsDeposit;
    private Label lblFacSavingsLoanL;
    private TextBox txtFacSavingsLoan;
    private Label lblSalaryLoanL;
    private TextBox txtSalaryLoan;
    private Label lblOtherLoansL;
    private TextBox txtOtherLoans;
    private Panel pnlSummary;
    private Label lblSummaryTitle;
    private Label lblGrossIncomeL;
    private TextBox txtGrossIncome;
    private Label lblTotalDeductionsL;
    private TextBox txtTotalDeductions;
    private Label lblNetIncomeL;
    private TextBox txtNetIncome;
    private Panel pnlButtons;
    private Button btnGrossIncome;
    private Button btnNetIncome;
    private Button btnNew;
    private Button btnSave;
}
