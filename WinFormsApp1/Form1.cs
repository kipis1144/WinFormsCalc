using System.Data;
using System.Security.Cryptography.Xml;
using static System.Net.Mime.MediaTypeNames;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        bool operationFinished = false;

        DataTable dt = new DataTable();

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_1_Click(object sender, EventArgs e)
        {
            if (operationFinished)
            {
                operationFinished = false;
                textBox1.Clear();
            }
            textBox1.Text = textBox1.Text + "1";
        }
        private void btn_2_Click_1(object sender, EventArgs e)
        {
            if (operationFinished)
            {
                operationFinished = false;
                textBox1.Clear();
            }
            textBox1.Text = textBox1.Text + "2";
        }
        private void btn_3_Click_1(object sender, EventArgs e)
        {
            if (operationFinished)
            {
                operationFinished = false;
                textBox1.Clear();
            }
            textBox1.Text = textBox1.Text + "3";
        }
        private void btn_4_Click_1(object sender, EventArgs e)
        {
            if (operationFinished)
            {
                operationFinished = false;
                textBox1.Clear();
            }
            textBox1.Text = textBox1.Text + "4";
        }
        private void btn_5_Click_1(object sender, EventArgs e)
        {
            if (operationFinished)
            {
                operationFinished = false;
                textBox1.Clear();
            }
            textBox1.Text = textBox1.Text + "5";
        }
        private void btn_6_Click_1(object sender, EventArgs e)
        {
            if (operationFinished)
            {
                operationFinished = false;
                textBox1.Clear();
            }
            textBox1.Text = textBox1.Text + "6";
        }
        private void btn_7_Click_1(object sender, EventArgs e)
        {
            if (operationFinished)
            {
                operationFinished = false;
                textBox1.Clear();
            }
            textBox1.Text = textBox1.Text + "7";
        }
        private void btn_8_Click_1(object sender, EventArgs e)
        {
            if (operationFinished)
            {
                operationFinished = false;
                textBox1.Clear();
            }
            textBox1.Text = textBox1.Text + "8";
        }
        private void btn_9_Click_1(object sender, EventArgs e)
        {
            if (operationFinished)
            {
                operationFinished = false;
                textBox1.Clear();
            }
            textBox1.Text = textBox1.Text + "9";
        }
        private void btn_0_Click_1(object sender, EventArgs e)
        {
            if (operationFinished)
            {
                operationFinished = false;
                textBox1.Clear();
            }
            textBox1.Text = textBox1.Text + "0";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }



        private void btn_plus_Click(object sender, EventArgs e)
        {
            if (operationFinished) return;

            if (string.IsNullOrEmpty(textBox1.Text)) return;

            char last = textBox1.Text[^1];
            if ("+-*/".Contains(last)) return;

            textBox1.Text = textBox1.Text + "+";
        }

        private void btn_minus_Click(object sender, EventArgs e)
        {
            if (operationFinished) return;

            if (string.IsNullOrEmpty(textBox1.Text)) return;

            char last = textBox1.Text[^1];
            if ("+-*/".Contains(last)) return;

            textBox1.Text = textBox1.Text + "-";
        }

        private void btn_umn_Click(object sender, EventArgs e)
        {
            if (operationFinished) return;

            if (string.IsNullOrEmpty(textBox1.Text)) return;

            char last = textBox1.Text[^1];
            if ("+-*/".Contains(last)) return;

            textBox1.Text = textBox1.Text + "*";
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (operationFinished) return;

            if (string.IsNullOrEmpty(textBox1.Text)) return;

            char last = textBox1.Text[^1];
            if ("+-*/".Contains(last)) return;

            textBox1.Text = textBox1.Text + "/";
        }

        private void btn_ravno_Click(object sender, EventArgs e)
        {
            if (textBox1.Text[textBox1.Text.Length - 1] != '+' && textBox1.Text[textBox1.Text.Length - 1] != '-' && textBox1.Text[textBox1.Text.Length - 1] != '*' && textBox1.Text[textBox1.Text.Length - 1] != '/')
            {
                try
                {
                    object answer = dt.Compute(textBox1.Text, null);
                    textBox1.Text = answer.ToString();
                    operationFinished = true;
                }
                catch
                {
                    MessageBox.Show("Последний символ не должен быть оператором");
                }


            }
        }

        private void btn_zap_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + ".";
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            operationFinished = false;
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;

            if (char.IsDigit(ch))
                return;

            if (ch == (char)Keys.Back)
                return;

            if (ch == '+' || ch == '-' || ch == '*' || ch == '/')
            {
                if (string.IsNullOrEmpty(textBox1.Text))
                {
                    e.Handled = true;
                    return;
                }

                char last = textBox1.Text[^1];

                if (last == '+' || last == '-' || last == '*' || last == '/')
                {
                    e.Handled = true;
                }

                return;
            }

            if (ch == ',')
                return;

            e.Handled = true;
        }

        private void btn_help_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("барамадзе лох");
        }

        private void btn_perc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || operationFinished)
                return;

            string expression = textBox1.Text;

            int lastOperatorIndex = -1;
            char lastOperator = '+';
            for (int i = expression.Length - 1; i >= 0; i--)
            {
                if ("+-*/".Contains(expression[i]))
                {
                    lastOperatorIndex = i;
                    lastOperator = expression[i];
                    break;
                }
            }

            string leftPart = "";
            string rightPart = expression;

            if (lastOperatorIndex != -1)
            {
                leftPart = expression.Substring(0, lastOperatorIndex + 1);
                rightPart = expression.Substring(lastOperatorIndex + 1);
            }

            if (!double.TryParse(rightPart.Replace(',', '.'), out double rightNumber))
            {
                MessageBox.Show("Невозможно применить процент");
                return;
            }

            double percentValue = 0;

            if (lastOperator == '+' || lastOperator == '-')
            {
                double leftNumber = 0;
                if (!string.IsNullOrEmpty(leftPart.Substring(0, leftPart.Length - 1)))
                {
                    double.TryParse(leftPart.Substring(0, leftPart.Length - 1).Replace(',', '.'), out leftNumber);
                }
                percentValue = leftNumber * rightNumber / 100.0;
            }
            else
            {
                percentValue = rightNumber / 100.0;
            }

            textBox1.Text = leftPart + percentValue.ToString();
            operationFinished = true;
        }

        private void btn_sqr_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || operationFinished)
                return;

            string expression = textBox1.Text;

            int lastOperatorIndex = -1;
            for (int i = expression.Length - 1; i >= 0; i--)
            {
                if ("+-*/".Contains(expression[i]))
                {
                    lastOperatorIndex = i;
                    break;
                }
            }

            string leftPart = "";
            string rightPart = expression;

            if (lastOperatorIndex != -1)
            {
                leftPart = expression.Substring(0, lastOperatorIndex + 1);
                rightPart = expression.Substring(lastOperatorIndex + 1);
            }

            if (!double.TryParse(rightPart.Replace(',', '.'), out double number))
            {
                MessageBox.Show("Невозможно возвести в квадрат");
                return;
            }

            double squared = number * number;

            textBox1.Text = leftPart + squared.ToString();
            operationFinished = true;
        }
    }
}
