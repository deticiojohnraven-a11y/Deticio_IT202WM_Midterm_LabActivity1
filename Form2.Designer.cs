namespace Deticio_IT202WM_Midterm_LabActivity1;

partial class Form2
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

        this.pnlSlipHeader = new Panel();
        this.lblCompany = new Label();
        this.lblPayslipTitle = new Label();

        this.pnlSlipBody = new Panel();

        this.lblEmpCodeL = new Label();
        this.lblEmpCode = new Label();
        this.lblEmpNameL = new Label();
        this.lblEmpName = new Label();
        this.lblDeptL = new Label();
        this.lblDepartment = new Label();
        this.lblPayPeriodL = new Label();
        this.lblPayPeriod = new Label();

        this.lblEarningsTitle = new Label();
        this.lblBasicPayL = new Label();
        this.lblBasicPay = new Label();
        this.lblOvertimeL = new Label();
        this.lblOvertime = new Label();
        this.lblHonorariumL = new Label();
        this.lblHonorarium = new Label();
        this.lblHonorariumAdjL = new Label();
        this.lblHonorariumAdj = new Label();
        this.lblGrossIncomeL = new Label();
        this.lblGrossIncome = new Label();

        this.lblDeductionsTitle = new Label();
        this.lblSSSL = new Label();
        this.lblSSS = new Label();
        this.lblPhilHealthL = new Label();
        this.lblPhilHealth = new Label();
        this.lblWithholdingTaxL = new Label();
        this.lblWithholdingTax = new Label();
        this.lblHDMFL = new Label();
        this.lblHDMF = new Label();
        this.lblSSSWISPL = new Label();
        this.lblSSSWISP = new Label();
        this.lblTotalDeductionsL = new Label();
        this.lblTotalDeductions = new Label();

        this.lblNetIncomeL = new Label();
        this.lblNetIncome = new Label();

        this.btnClose = new Button();

        Color headerBg = Color.FromArgb(30, 120, 180);
        Color sectionBg = Color.FromArgb(240, 248, 255);
        Color labelColor = Color.FromArgb(30, 80, 130);
        Font labelFont = new Font("Segoe UI", 9.5f);
        Font boldFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        Font valueFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);

        this.SuspendLayout();

        this.Text = "Payslip Report";
        this.Size = new Size(600, 680);
        this.StartPosition = FormStartPosition.CenterParent;
        this.BackColor = Color.White;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        this.pnlSlipHeader.Location = new Point(0, 0);
        this.pnlSlipHeader.Size = new Size(600, 80);
        this.pnlSlipHeader.BackColor = headerBg;
        this.Controls.Add(this.pnlSlipHeader);

        this.lblCompany.Text = "Lyceum of the Philippines University Cavite";
        this.lblCompany.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        this.lblCompany.ForeColor = Color.White;
        this.lblCompany.AutoSize = false;
        this.lblCompany.Size = new Size(600, 40);
        this.lblCompany.Location = new Point(0, 5);
        this.lblCompany.TextAlign = ContentAlignment.MiddleCenter;
        this.pnlSlipHeader.Controls.Add(this.lblCompany);

        this.lblPayslipTitle.Text = "PAYSLIP";
        this.lblPayslipTitle.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        this.lblPayslipTitle.ForeColor = Color.LightYellow;
        this.lblPayslipTitle.AutoSize = false;
        this.lblPayslipTitle.Size = new Size(600, 30);
        this.lblPayslipTitle.Location = new Point(0, 45);
        this.lblPayslipTitle.TextAlign = ContentAlignment.MiddleCenter;
        this.pnlSlipHeader.Controls.Add(this.lblPayslipTitle);

        this.pnlSlipBody.Location = new Point(20, 95);
        this.pnlSlipBody.Size = new Size(555, 520);
        this.pnlSlipBody.BackColor = sectionBg;
        this.pnlSlipBody.BorderStyle = BorderStyle.FixedSingle;
        this.Controls.Add(this.pnlSlipBody);

        int lx = 20, rx = 290, lw = 200;
        int y = 20;

        this.lblEmpCodeL.Text = "Employee Code:"; this.lblEmpCodeL.Font = labelFont; this.lblEmpCodeL.ForeColor = labelColor;
        this.lblEmpCodeL.Location = new Point(lx, y); this.lblEmpCodeL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblEmpCodeL);
        this.lblEmpCode.Text = ""; this.lblEmpCode.Font = valueFont; this.lblEmpCode.ForeColor = Color.Black;
        this.lblEmpCode.Location = new Point(rx, y); this.lblEmpCode.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblEmpCode);

        y += 28;
        this.lblEmpNameL.Text = "Employee Name:"; this.lblEmpNameL.Font = labelFont; this.lblEmpNameL.ForeColor = labelColor;
        this.lblEmpNameL.Location = new Point(lx, y); this.lblEmpNameL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblEmpNameL);
        this.lblEmpName.Text = ""; this.lblEmpName.Font = valueFont; this.lblEmpName.ForeColor = Color.Black;
        this.lblEmpName.Location = new Point(rx, y); this.lblEmpName.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblEmpName);

        y += 28;
        this.lblDeptL.Text = "Department:"; this.lblDeptL.Font = labelFont; this.lblDeptL.ForeColor = labelColor;
        this.lblDeptL.Location = new Point(lx, y); this.lblDeptL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblDeptL);
        this.lblDepartment.Text = ""; this.lblDepartment.Font = valueFont; this.lblDepartment.ForeColor = Color.Black;
        this.lblDepartment.Location = new Point(rx, y); this.lblDepartment.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblDepartment);

        y += 28;
        this.lblPayPeriodL.Text = "Cut Off / Pay Period:"; this.lblPayPeriodL.Font = labelFont; this.lblPayPeriodL.ForeColor = labelColor;
        this.lblPayPeriodL.Location = new Point(lx, y); this.lblPayPeriodL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblPayPeriodL);
        this.lblPayPeriod.Text = ""; this.lblPayPeriod.Font = valueFont; this.lblPayPeriod.ForeColor = Color.Black;
        this.lblPayPeriod.Location = new Point(rx, y); this.lblPayPeriod.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblPayPeriod);

        y += 38;
        this.lblEarningsTitle.Text = "EARNINGS";
        this.lblEarningsTitle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        this.lblEarningsTitle.ForeColor = Color.White;
        this.lblEarningsTitle.BackColor = Color.FromArgb(70, 160, 210);
        this.lblEarningsTitle.Location = new Point(0, y);
        this.lblEarningsTitle.Size = new Size(555, 24);
        this.lblEarningsTitle.TextAlign = ContentAlignment.MiddleCenter;
        this.pnlSlipBody.Controls.Add(this.lblEarningsTitle);

        y += 32;
        this.lblBasicPayL.Text = "Basic Pay:"; this.lblBasicPayL.Font = labelFont; this.lblBasicPayL.ForeColor = labelColor;
        this.lblBasicPayL.Location = new Point(lx, y); this.lblBasicPayL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblBasicPayL);
        this.lblBasicPay.Text = "0.00"; this.lblBasicPay.Font = valueFont; this.lblBasicPay.ForeColor = Color.Black;
        this.lblBasicPay.Location = new Point(rx, y); this.lblBasicPay.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblBasicPay);

        y += 28;
        this.lblOvertimeL.Text = "Overtime:"; this.lblOvertimeL.Font = labelFont; this.lblOvertimeL.ForeColor = labelColor;
        this.lblOvertimeL.Location = new Point(lx, y); this.lblOvertimeL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblOvertimeL);
        this.lblOvertime.Text = "0.00"; this.lblOvertime.Font = valueFont; this.lblOvertime.ForeColor = Color.Black;
        this.lblOvertime.Location = new Point(rx, y); this.lblOvertime.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblOvertime);

        y += 28;
        this.lblHonorariumL.Text = "Honorarium:"; this.lblHonorariumL.Font = labelFont; this.lblHonorariumL.ForeColor = labelColor;
        this.lblHonorariumL.Location = new Point(lx, y); this.lblHonorariumL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblHonorariumL);
        this.lblHonorarium.Text = "0.00"; this.lblHonorarium.Font = valueFont; this.lblHonorarium.ForeColor = Color.Black;
        this.lblHonorarium.Location = new Point(rx, y); this.lblHonorarium.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblHonorarium);

        y += 28;
        this.lblHonorariumAdjL.Text = "Honorarium Adj / Substitution / Tardy:"; this.lblHonorariumAdjL.Font = labelFont; this.lblHonorariumAdjL.ForeColor = labelColor;
        this.lblHonorariumAdjL.Location = new Point(lx, y); this.lblHonorariumAdjL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblHonorariumAdjL);
        this.lblHonorariumAdj.Text = "0.00"; this.lblHonorariumAdj.Font = valueFont; this.lblHonorariumAdj.ForeColor = Color.Black;
        this.lblHonorariumAdj.Location = new Point(rx, y); this.lblHonorariumAdj.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblHonorariumAdj);

        y += 28;
        this.lblGrossIncomeL.Text = "Gross Income:"; this.lblGrossIncomeL.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold); this.lblGrossIncomeL.ForeColor = labelColor;
        this.lblGrossIncomeL.Location = new Point(lx, y); this.lblGrossIncomeL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblGrossIncomeL);
        this.lblGrossIncome.Text = "0.00"; this.lblGrossIncome.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold); this.lblGrossIncome.ForeColor = Color.FromArgb(0, 120, 50);
        this.lblGrossIncome.Location = new Point(rx, y); this.lblGrossIncome.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblGrossIncome);

        y += 38;
        this.lblDeductionsTitle.Text = "DEDUCTIONS";
        this.lblDeductionsTitle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        this.lblDeductionsTitle.ForeColor = Color.White;
        this.lblDeductionsTitle.BackColor = Color.FromArgb(70, 160, 210);
        this.lblDeductionsTitle.Location = new Point(0, y);
        this.lblDeductionsTitle.Size = new Size(555, 24);
        this.lblDeductionsTitle.TextAlign = ContentAlignment.MiddleCenter;
        this.pnlSlipBody.Controls.Add(this.lblDeductionsTitle);

        y += 32;
        this.lblSSSL.Text = "SSS:"; this.lblSSSL.Font = labelFont; this.lblSSSL.ForeColor = labelColor;
        this.lblSSSL.Location = new Point(lx, y); this.lblSSSL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblSSSL);
        this.lblSSS.Text = "0.00"; this.lblSSS.Font = valueFont; this.lblSSS.ForeColor = Color.Black;
        this.lblSSS.Location = new Point(rx, y); this.lblSSS.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblSSS);

        y += 28;
        this.lblPhilHealthL.Text = "PhilHealth:"; this.lblPhilHealthL.Font = labelFont; this.lblPhilHealthL.ForeColor = labelColor;
        this.lblPhilHealthL.Location = new Point(lx, y); this.lblPhilHealthL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblPhilHealthL);
        this.lblPhilHealth.Text = "0.00"; this.lblPhilHealth.Font = valueFont; this.lblPhilHealth.ForeColor = Color.Black;
        this.lblPhilHealth.Location = new Point(rx, y); this.lblPhilHealth.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblPhilHealth);

        y += 28;
        this.lblWithholdingTaxL.Text = "Withholding Tax:"; this.lblWithholdingTaxL.Font = labelFont; this.lblWithholdingTaxL.ForeColor = labelColor;
        this.lblWithholdingTaxL.Location = new Point(lx, y); this.lblWithholdingTaxL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblWithholdingTaxL);
        this.lblWithholdingTax.Text = "0.00"; this.lblWithholdingTax.Font = valueFont; this.lblWithholdingTax.ForeColor = Color.Black;
        this.lblWithholdingTax.Location = new Point(rx, y); this.lblWithholdingTax.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblWithholdingTax);

        y += 28;
        this.lblHDMFL.Text = "HDMF (Pag-IBIG):"; this.lblHDMFL.Font = labelFont; this.lblHDMFL.ForeColor = labelColor;
        this.lblHDMFL.Location = new Point(lx, y); this.lblHDMFL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblHDMFL);
        this.lblHDMF.Text = "0.00"; this.lblHDMF.Font = valueFont; this.lblHDMF.ForeColor = Color.Black;
        this.lblHDMF.Location = new Point(rx, y); this.lblHDMF.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblHDMF);

        y += 28;
        this.lblSSSWISPL.Text = "SSS WISP:"; this.lblSSSWISPL.Font = labelFont; this.lblSSSWISPL.ForeColor = labelColor;
        this.lblSSSWISPL.Location = new Point(lx, y); this.lblSSSWISPL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblSSSWISPL);
        this.lblSSSWISP.Text = "750.00"; this.lblSSSWISP.Font = valueFont; this.lblSSSWISP.ForeColor = Color.Black;
        this.lblSSSWISP.Location = new Point(rx, y); this.lblSSSWISP.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblSSSWISP);

        y += 28;
        this.lblTotalDeductionsL.Text = "Total Deductions:"; this.lblTotalDeductionsL.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold); this.lblTotalDeductionsL.ForeColor = labelColor;
        this.lblTotalDeductionsL.Location = new Point(lx, y); this.lblTotalDeductionsL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblTotalDeductionsL);
        this.lblTotalDeductions.Text = "0.00"; this.lblTotalDeductions.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold); this.lblTotalDeductions.ForeColor = Color.DarkRed;
        this.lblTotalDeductions.Location = new Point(rx, y); this.lblTotalDeductions.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblTotalDeductions);

        y += 38;
        this.lblNetIncomeL.Text = "NET INCOME:"; this.lblNetIncomeL.Font = new Font("Segoe UI", 11f, FontStyle.Bold); this.lblNetIncomeL.ForeColor = labelColor;
        this.lblNetIncomeL.Location = new Point(lx, y); this.lblNetIncomeL.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblNetIncomeL);
        this.lblNetIncome.Text = "0.00"; this.lblNetIncome.Font = new Font("Segoe UI", 11f, FontStyle.Bold); this.lblNetIncome.ForeColor = Color.FromArgb(0, 100, 200);
        this.lblNetIncome.Location = new Point(rx, y); this.lblNetIncome.AutoSize = true; this.pnlSlipBody.Controls.Add(this.lblNetIncome);

        this.btnClose.Text = "CLOSE";
        this.btnClose.Location = new Point(220, 630);
        this.btnClose.Size = new Size(140, 35);
        this.btnClose.BackColor = Color.FromArgb(30, 120, 180);
        this.btnClose.ForeColor = Color.White;
        this.btnClose.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        this.btnClose.FlatStyle = FlatStyle.Flat;
        this.btnClose.FlatAppearance.BorderSize = 0;
        this.btnClose.Cursor = Cursors.Hand;
        this.btnClose.Click += new EventHandler(this.btnClose_Click);
        this.Controls.Add(this.btnClose);

        this.ResumeLayout(false);
    }

    public Label lblEmpCode = new Label();
    public Label lblEmpName = new Label();
    public Label lblDepartment = new Label();
    public Label lblPayPeriod = new Label();
    public Label lblBasicPay = new Label();
    public Label lblOvertime = new Label();
    public Label lblHonorarium = new Label();
    public Label lblHonorariumAdj = new Label();
    public Label lblGrossIncome = new Label();
    public Label lblSSS = new Label();
    public Label lblPhilHealth = new Label();
    public Label lblWithholdingTax = new Label();
    public Label lblHDMF = new Label();
    public Label lblSSSWISP = new Label();
    public Label lblTotalDeductions = new Label();
    public Label lblNetIncome = new Label();

    private Panel pnlSlipHeader;
    private Label lblCompany;
    private Label lblPayslipTitle;
    private Panel pnlSlipBody;
    private Label lblEmpCodeL;
    private Label lblEmpNameL;
    private Label lblDeptL;
    private Label lblPayPeriodL;
    private Label lblEarningsTitle;
    private Label lblBasicPayL;
    private Label lblOvertimeL;
    private Label lblHonorariumL;
    private Label lblHonorariumAdjL;
    private Label lblGrossIncomeL;
    private Label lblDeductionsTitle;
    private Label lblSSSL;
    private Label lblPhilHealthL;
    private Label lblWithholdingTaxL;
    private Label lblHDMFL;
    private Label lblSSSWISPL;
    private Label lblTotalDeductionsL;
    private Label lblNetIncomeL;
    private Button btnClose;
}
