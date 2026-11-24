namespace Engiin_toonii_mashin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculator_Click(object sender, EventArgs e)
        {
            double number1 = 0;
            double number2 = 0;

            bool ok1 = double.TryParse(txtNumber1.Text, out number1);
            bool ok2 = double.TryParse(txtNumber2.Text, out number2);

            if (!ok1 || !ok2)
            {
                MessageBox.Show("incorrect number provided");
                return;
            }

            string ope = txtOperator.Text;

            if (!string.IsNullOrEmpty(ope))
            {
                switch (ope)
                {
                    case "+":
                        lblResult.Text = (number1 + number2).ToString();
                        break;

                    case "-":
                        lblResult.Text = (number1 - number2).ToString();
                        break;

                    case "*":
                        lblResult.Text = (number1 * number2).ToString();
                        break;

                    case "/":
                        if (number2 != 0)
                        {
                            lblResult.Text = (number1 / number2).ToString();
                        }
                        else
                        {
                            MessageBox.Show("0-д хувааж болохгүй!");
                        }
                        break;

                    default:
                        lblResult.Text = "unknown operator!";
                        break;
                }
            }
        }
    }
}