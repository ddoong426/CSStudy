using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        enum Operators {None,Add,Subtract,Multiply,Divide,Result }

        Operators currentOperator=Operators.None;

        bool operatorChangeFlag = false;

        double firstValue = 0;
        double secondValue = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void button_Result_Click(object sender, EventArgs e)
        {
            secondValue = double.Parse(display.Text);

            // firstvalue 연산자 secondvalue

            if (currentOperator == Operators.Add)
            {
                firstValue += secondValue;
                display.Text = firstValue.ToString();
            }
            else if (currentOperator == Operators.Subtract)
            {
                firstValue -= secondValue;
                display.Text = firstValue.ToString();
            }       
            else if (currentOperator == Operators.Multiply)
            {
                firstValue *= secondValue;
                display.Text = firstValue.ToString();
            }
            else if (currentOperator == Operators.Divide)
            {
                if(secondValue == 0)
                {
                    // MessageBox.Show("첫 번째 데이터에는 알려줄 정보를 입력하는 내용", "메세지 박스의 제목을 입력", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    MessageBox.Show("0으로는 숫자를 나눌 수 없습니다.", "나누기의 에러", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    firstValue /= secondValue;
                    display.Text = firstValue.ToString();
                }
            }
            else if (currentOperator == Operators.Result)
            {
                MessageBox.Show("현재 버전에서는 결과 버튼으로 이전 데이터를 불러 올 수 없습니다.", "연속된 결과 사용 불가능", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
                // 기존의 계산기 같은 경우에는 
            }

            currentOperator = Operators.Result;

            explain.Text = firstValue.ToString();

        }

        private void button_AllClear_Click(object sender, EventArgs e)
        {
            firstValue = 0;
            secondValue = 0;
            currentOperator = Operators.None;
            display.Text = "0";
            explain.Text = "0";
        }

        private void button_0_Click(object sender, EventArgs e)
        {
            if(operatorChangeFlag || display.Text == "0")
            {
                display.Text = "0";
                operatorChangeFlag = false;
            }
            else
            {
                display.Text += "0";
            }
        }

        private void button_Dot_Click(object sender, EventArgs e)
        {
            if(display.Text.Contains("."))
            {
                return;
            }
            else
            {
                display.Text += ".";
            }
        }

        private void button_Divide_Click(object sender, EventArgs e)
        {
            firstValue = double.Parse(display.Text);
            currentOperator = Operators.Divide;
            operatorChangeFlag = true;

            explain.Text = display.Text + "÷";
        }

        private void button_1_Click(object sender, EventArgs e)
        {
            ReturnStringToDouble("1");
        }

        private void button_2_Click(object sender, EventArgs e)
        {
            ReturnStringToDouble("2");
        }

        private void button_3_Click(object sender, EventArgs e)
        {
            ReturnStringToDouble("3");
        }

        private void button_Multiply_Click(object sender, EventArgs e)
        {
            firstValue = double.Parse(display.Text);
            currentOperator = Operators.Multiply;
            operatorChangeFlag = true;

            explain.Text = display.Text + "×";
        }

        private void button_4_Click(object sender, EventArgs e)
        {
            ReturnStringToDouble("4");
        }

        private void button_5_Click(object sender, EventArgs e)
        {
            ReturnStringToDouble("5");
        }

        private void button_6_Click(object sender, EventArgs e)
        {
            ReturnStringToDouble("6");
        }

        private void button_Minus_Click(object sender, EventArgs e)
        {
            firstValue = double.Parse(display.Text);
            currentOperator = Operators.Subtract;
            operatorChangeFlag = true;

            explain.Text = display.Text + "-";
        }

        private void button_8_Click(object sender, EventArgs e)
        {
            ReturnStringToDouble("8");
        }

        private void button_9_Click(object sender, EventArgs e)
        {
            ReturnStringToDouble("9");
        }

        private void button_Plus_Click(object sender, EventArgs e)
        {
            firstValue = double.Parse(display.Text);
            currentOperator = Operators.Add;
            operatorChangeFlag = true;

            explain.Text = display.Text + " + ";
        }

        private void button_7_Click(object sender, EventArgs e)
        {
            ReturnStringToDouble("7");
        }

        private void display_Click(object sender, EventArgs e)
        {

        }

        private void explain_Click(object sender, EventArgs e)
        {

        }

        private void ReturnStringToDouble(string stringNumber)
        {
            if (operatorChangeFlag)
            {
                // 연산자 처리만 이루어 져아 되기 때문에
                display.Text = "";
                operatorChangeFlag = false;
            }

            string result = display.Text += stringNumber;

            display.Text = double.Parse(result).ToString();

            double doubleNumber = double.Parse(stringNumber);
        }
    }
}
