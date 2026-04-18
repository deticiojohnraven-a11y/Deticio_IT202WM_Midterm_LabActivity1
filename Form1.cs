namespace Deticio_IT202WM_Midterm_LabActivity1;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void btnGrossIncome_Click(object sender, EventArgs e)
    {
        double basicRate = double.Parse(txtBasicRate.Text == "" ? "0" : txtBasicRate.Text);
        double basicHours = double.Parse(txtBasicHours.Text == "" ? "0" : txtBasicHours.Text);
        double honorRate = double.Parse(txtHonorRate.Text == "" ? "0" : txtHonorRate.Text);
        double honorHours = double.Parse(txtHonorHours.Text == "" ? "0" : txtHonorHours.Text);
        double otherRate = double.Parse(txtOtherRate.Text == "" ? "0" : txtOtherRate.Text);
        double otherHours = double.Parse(txtOtherHours.Text == "" ? "0" : txtOtherHours.Text);

        double basicIncome = basicRate * basicHours;
        double honorIncome = honorRate * honorHours;
        double otherIncome = otherRate * otherHours;
        double grossIncome = basicIncome + honorIncome + otherIncome;

        txtBasicIncome.Text = basicIncome.ToString("F2");
        txtHonorIncome.Text = honorIncome.ToString("F2");
        txtOtherIncome.Text = otherIncome.ToString("F2");
        txtGrossIncome.Text = grossIncome.ToString("F2");

        double sss = 0;
        if (grossIncome <= 4249) sss = 180;
        else if (grossIncome <= 4749) sss = 202.50;
        else if (grossIncome <= 5249) sss = 225;
        else if (grossIncome <= 5749) sss = 247.50;
        else if (grossIncome <= 6249) sss = 270;
        else if (grossIncome <= 6749) sss = 292.50;
        else if (grossIncome <= 7249) sss = 315;
        else if (grossIncome <= 7749) sss = 337.50;
        else if (grossIncome <= 8249) sss = 360;
        else if (grossIncome <= 8749) sss = 382.50;
        else if (grossIncome <= 9249) sss = 405;
        else if (grossIncome <= 9749) sss = 427.50;
        else if (grossIncome <= 10249) sss = 450;
        else if (grossIncome <= 10749) sss = 472.50;
        else if (grossIncome <= 11249) sss = 495;
        else if (grossIncome <= 11749) sss = 517.50;
        else if (grossIncome <= 12249) sss = 540;
        else if (grossIncome <= 12749) sss = 562.50;
        else if (grossIncome <= 13249) sss = 585;
        else if (grossIncome <= 13749) sss = 607.50;
        else if (grossIncome <= 14249) sss = 630;
        else if (grossIncome <= 14749) sss = 652.50;
        else if (grossIncome <= 15249) sss = 675;
        else if (grossIncome <= 15749) sss = 697.50;
        else if (grossIncome <= 16249) sss = 720;
        else if (grossIncome <= 16749) sss = 742.50;
        else if (grossIncome <= 17249) sss = 765;
        else if (grossIncome <= 17749) sss = 787.50;
        else if (grossIncome <= 18249) sss = 810;
        else if (grossIncome <= 18749) sss = 832.50;
        else if (grossIncome <= 19249) sss = 855;
        else if (grossIncome <= 19749) sss = 877.50;
        else sss = 900;

        double philhealth = grossIncome * 0.03 / 2;
        if (philhealth < 450) philhealth = 450;
        if (philhealth > 1800) philhealth = 1800;

        double pagibig = 200;

        double incomeTax = 0;
        double taxableIncome = grossIncome * 2;
        if (taxableIncome <= 250000) incomeTax = 0;
        else if (taxableIncome <= 400000) incomeTax = ((taxableIncome - 250000) * 0.20) / 24;
        else if (taxableIncome <= 800000) incomeTax = (30000 + (taxableIncome - 400000) * 0.25) / 24;
        else if (taxableIncome <= 2000000) incomeTax = (130000 + (taxableIncome - 800000) * 0.30) / 24;
        else if (taxableIncome <= 8000000) incomeTax = (490000 + (taxableIncome - 2000000) * 0.32) / 24;
        else incomeTax = (2410000 + (taxableIncome - 8000000) * 0.35) / 24;

        txtSSSContrib.Text = sss.ToString("F2");
        txtPhilHealthContrib.Text = philhealth.ToString("F2");
        txtPagIBIGContrib.Text = pagibig.ToString("F2");
        txtIncomeTax.Text = incomeTax.ToString("F2");
    }

    private void btnNetIncome_Click(object sender, EventArgs e)
    {
        double grossIncome = double.Parse(txtGrossIncome.Text == "" ? "0" : txtGrossIncome.Text);
        double sss = double.Parse(txtSSSContrib.Text == "" ? "0" : txtSSSContrib.Text);
        double philhealth = double.Parse(txtPhilHealthContrib.Text == "" ? "0" : txtPhilHealthContrib.Text);
        double pagibig = double.Parse(txtPagIBIGContrib.Text == "" ? "0" : txtPagIBIGContrib.Text);
        double incomeTax = double.Parse(txtIncomeTax.Text == "" ? "0" : txtIncomeTax.Text);

        double sssLoan = double.Parse(txtSSSLoan.Text == "" ? "0" : txtSSSLoan.Text);
        double pagibigLoan = double.Parse(txtPagIBIGLoan.Text == "" ? "0" : txtPagIBIGLoan.Text);
        double facSavingsDeposit = double.Parse(txtFacSavingsDeposit.Text == "" ? "0" : txtFacSavingsDeposit.Text);
        double facSavingsLoan = double.Parse(txtFacSavingsLoan.Text == "" ? "0" : txtFacSavingsLoan.Text);
        double salaryLoan = double.Parse(txtSalaryLoan.Text == "" ? "0" : txtSalaryLoan.Text);
        double otherLoans = double.Parse(txtOtherLoans.Text == "" ? "0" : txtOtherLoans.Text);

        double totalDeductions = sss + philhealth + pagibig + incomeTax + sssLoan + pagibigLoan + facSavingsDeposit + facSavingsLoan + salaryLoan + otherLoans;
        double netIncome = grossIncome - totalDeductions;

        txtTotalDeductions.Text = totalDeductions.ToString("F2");
        txtNetIncome.Text = netIncome.ToString("F2");
    }

    private void btnNew_Click(object sender, EventArgs e)
    {
        txtEmpNumber.Clear();
        txtDepartment.Clear();
        txtFirstname.Clear();
        txtMiddleName.Clear();
        txtSurname.Clear();
        cmbCivilStatus.SelectedIndex = -1;
        cmbQualifiedDependents.SelectedIndex = -1;
        dtpPaydate.Value = DateTime.Today;
        cmbEmpStatus.SelectedIndex = -1;
        txtDesignation.Clear();

        txtBasicRate.Clear();
        txtBasicHours.Clear();
        txtBasicIncome.Clear();
        txtHonorRate.Clear();
        txtHonorHours.Clear();
        txtHonorIncome.Clear();
        txtOtherRate.Clear();
        txtOtherHours.Clear();
        txtOtherIncome.Clear();

        txtSSSContrib.Clear();
        txtPhilHealthContrib.Clear();
        txtPagIBIGContrib.Clear();
        txtIncomeTax.Clear();

        txtSSSLoan.Clear();
        txtPagIBIGLoan.Clear();
        txtFacSavingsDeposit.Clear();
        txtFacSavingsLoan.Clear();
        txtSalaryLoan.Clear();
        txtOtherLoans.Clear();

        txtGrossIncome.Clear();
        txtTotalDeductions.Clear();
        txtNetIncome.Clear();
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        Form2 payslip = new Form2();

        payslip.lblEmpCode.Text = txtEmpNumber.Text;
        payslip.lblEmpName.Text = txtFirstname.Text + " " + txtMiddleName.Text + " " + txtSurname.Text;
        payslip.lblDepartment.Text = txtDepartment.Text;
        payslip.lblPayPeriod.Text = dtpPaydate.Value.ToString("MMMM dd, yyyy");
        payslip.lblBasicPay.Text = txtBasicIncome.Text;
        payslip.lblOvertime.Text = txtOtherIncome.Text;
        payslip.lblHonorarium.Text = txtHonorIncome.Text;
        payslip.lblHonorariumAdj.Text = "0.00";
        payslip.lblSSS.Text = txtSSSContrib.Text;
        payslip.lblPhilHealth.Text = txtPhilHealthContrib.Text;
        payslip.lblWithholdingTax.Text = txtIncomeTax.Text;
        payslip.lblHDMF.Text = txtPagIBIGContrib.Text;
        payslip.lblSSSWISP.Text = "750.00";
        payslip.lblGrossIncome.Text = txtGrossIncome.Text;
        payslip.lblTotalDeductions.Text = txtTotalDeductions.Text;
        payslip.lblNetIncome.Text = txtNetIncome.Text;

        payslip.ShowDialog();
    }
}
