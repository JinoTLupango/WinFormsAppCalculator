using System.Reflection;

namespace WinFormsAppCalculator
{
    public partial class Form1 : Form
    {
        double resultValue = 0;
        string operationPerformed = "";
        bool isOperationPerformed = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            txtDisplays.Text = "0";
            txtDisplays.TextAlign = HorizontalAlignment.Right;

            txtDisplays.Text = "0";
            btn0.Click += number_Click;
            btn1.Click += number_Click;
            btn2.Click += number_Click;
            btn3.Click += number_Click;
            btn4.Click += number_Click;
            btn5.Click += number_Click;
            btn6.Click += number_Click;
            btn7.Click += number_Click;
            btn8.Click += number_Click;
            btn9.Click += number_Click;
            btn00.Click += number_Click;
            btnPercent.Click += number_Click;
            btnA.Click += number_Click;

            // Operator buttons
            btnAdd.Click += operator_Click;
            btnSubtract.Click += operator_Click;
            btnMultiply.Click += operator_Click;
            btnDivide.Click += operator_Click;
            //btnA.Click += operator_Click;

            // Others
            btnEquals.Click += btnEquals_Click;
            btnAC.Click += btnAC_Click;
            btnClear.Click += btnClear_Click;
        }
        private void number_Click(object sender, EventArgs e)
        {
            if ((txtDisplays.Text == "0") || (isOperationPerformed))
                txtDisplays.Clear();

            isOperationPerformed = false;
            Button button = (Button)sender;

            if (button.Text == ".")
            {
                if (!txtDisplays.Text.Contains("."))
                    txtDisplays.Text = txtDisplays.Text + button.Text;
            }
            else
            {
                txtDisplays.Text = txtDisplays.Text + button.Text;
            }
        }
        private void operator_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (resultValue != 0)
            {
                btnEquals.PerformClick();
                operationPerformed = button.Text;
                isOperationPerformed = true;
            }
            else
            {
                operationPerformed = button.Text;
                resultValue = double.Parse(txtDisplays.Text);
                isOperationPerformed = true;
            }
        }
        private void btnEquals_Click(object sender, EventArgs e)
        {
            switch (operationPerformed)
            {
                case "+":
                    txtDisplays.Text = (resultValue + double.Parse(txtDisplays.Text)).ToString();
                    break;
                case "-":
                    txtDisplays.Text = (resultValue - double.Parse(txtDisplays.Text)).ToString();
                    break;
                case "x":
                    txtDisplays.Text = (resultValue * double.Parse(txtDisplays.Text)).ToString();
                    break;
                case "/":
                    if (double.Parse(txtDisplays.Text) == 0)
                        txtDisplays.Text = "Cannot divide by zero";
                    else
                        txtDisplays.Text = (resultValue / double.Parse(txtDisplays.Text)).ToString();
                    break;
                case "%":
                    txtDisplays.Text = (resultValue % double.Parse(txtDisplays.Text)).ToString();
                    break;
                default:
                    break;
            }
            resultValue = double.Parse(txtDisplays.Text);
            operationPerformed = "";
        }


        private void btnAC_Click(object sender, EventArgs e)
        {
            txtDisplays.Text = "0";
            resultValue = 0;

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (txtDisplays.Text.Length > 0)
            {
                txtDisplays.Text = txtDisplays.Text.Remove(txtDisplays.Text.Length - 1, 1);
            }
            if (txtDisplays.Text == "")
            {
                txtDisplays.Text = "0";
            }
        }

        private void txtDisplays_TextChanged(object sender, EventArgs e)
        {

        }

        /*private void btnEquals_Click(object sender, EventArgs e)
         {
             double secondValue;
             string expression = "";

             try
             {
                 secondValue = double.Parse(txtDisplays.Text);

                 switch (operationPerformed)
                 {
                     case "+":
                         expression = $"{resultValue} + {secondValue} = {resultValue + secondValue}";
                         txtDisplays.Text = (resultValue + secondValue).ToString();
                         break;
                     case "-":
                         expression = $"{resultValue} - {secondValue} = {resultValue - secondValue}";
                         txtDisplays.Text = (resultValue - secondValue).ToString();
                         break;
                     case "x":
                         expression = $"{resultValue} x {secondValue} = {resultValue * secondValue}";
                         txtDisplays.Text = (resultValue * secondValue).ToString();
                         break;
                     case "/":
                         if (secondValue == 0)
                         {
                             txtDisplays.Text = "Cannot divide by zero";
                         }
                         else
                         {
                             expression = $"{resultValue} / {secondValue} = {resultValue / secondValue}";
                             txtDisplays.Text = (resultValue / secondValue).ToString();
                         }
                         break;
                     case "%":
                         expression = $"{resultValue} % {secondValue} = {resultValue % secondValue}";
                         txtDisplays.Text = (resultValue % secondValue).ToString();
                         break;
                 }

                 // Show the expression in a MessageBox (like “5 + 8 = 13”)
                 if (expression != "")
                 {
                     MessageBox.Show(expression, "Result");
                 }

                 resultValue = double.Parse(txtDisplays.Text);
                 operationPerformed = "";
             }
             catch (Exception)
             {
                 txtDisplays.Text = "Error";
             } */
    }



}
