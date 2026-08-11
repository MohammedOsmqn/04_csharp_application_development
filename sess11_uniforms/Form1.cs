namespace sess_11_winforms_addnums
{
    public partial class FrmAddNums : Form
    {
        public FrmAddNums()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtFirstNum_TextChanged(object sender, EventArgs e)
        {
            Console.WriteLine(txtFirstNum.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear all the text fields
            txtFirstNum.Clear();
            txtSecondNum.Text = string.Empty;
            txtSum.Text = string.Empty;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtFirstNum.Text.Trim().Length == 0)
            {
                MessageBox.Show("Please enter the first number to be added", "Missing First Number", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // use an empty return to cease further method execution
            }
            if (txtSecondNum.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the second number to be added", "Missing Second Number", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int num1 = int.Parse(txtFirstNum.Text);
                int num2 = int.Parse(txtSecondNum.Text);
                //long sum = num1 + num2;
                txtSum.Text = (num1 + num2).ToString();
            }
            catch (FormatException fex)
            {
                MessageBox.Show("Please enter a valid number eg 5", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"The error \"{ex.Message}\" ocurred");
            }
        }

        private void frmAddNums_Load(object sender, EventArgs e)
        {
            txtSum.Enabled = false;
        }
    }
}