using System.Globalization;

namespace BazuevaSashaKursov3TP
{
    public partial class Form1 : Form
    {
        string acceptedSumbols = "-+*/.()^!%";
        string vyrazhenie;
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            char number = e.KeyChar;
            if (!Char.IsDigit(number) && !(acceptedSumbols.Contains(number)) && !(number == '\b'))
            {
                e.Handled = true;
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {

            vyrazhenie = textBox1.Text;
            List<string> tokens = Tokenize(vyrazhenie);
            Queue<string> output = ShuntingYard(tokens);
            textBox2.Text = string.Join(" ", output);
            double result = EvaluateRPN(output);
            textBox3.Text = "" + result;

        }
        private List<string> Tokenize(string expression)
        {
            List<string> tokens = new List<string>();
            string number = "";

            foreach (char c in expression)
            {
                if (char.IsDigit(c) || c == '.') // накапливаем число
                {
                    number += c;
                }
                else
                {
                    if (number != "") // добавляем накопленное число
                    {
                        tokens.Add(number);
                        number = "";
                    }

                    if (acceptedSumbols.Contains(c))
                    {
                        tokens.Add(c.ToString());
                    }
                }
            }

            if (number != "")
            {
                tokens.Add(number); // добавляем последнее число
            }

            return tokens;
        }
        private Queue<string> ShuntingYard(List<string> tokens)
        {
            Stack<string> operatorStack = new Stack<string>();
            Queue<string> outputQueue = new Queue<string>();

            foreach (string token in tokens)
            {
                if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
                {
                    outputQueue.Enqueue(token); // число
                }
                else if (IsFunction(token))
                {
                    operatorStack.Push(token);
                }
                else if (IsOperator(token))
                {
                    while (operatorStack.Count > 0 && IsOperator(operatorStack.Peek()) &&
                           ((GetPrecedence(operatorStack.Peek()) > GetPrecedence(token)) ||
                            (GetPrecedence(operatorStack.Peek()) == GetPrecedence(token) && IsLeftAssociative(token))))
                    {
                        outputQueue.Enqueue(operatorStack.Pop());
                    }

                    operatorStack.Push(token);
                }
                else if (token == "(")
                {
                    operatorStack.Push(token);
                }
                else if (token == ")")
                {
                    while (operatorStack.Count > 0 && operatorStack.Peek() != "(")
                    {
                        outputQueue.Enqueue(operatorStack.Pop());
                    }
                    operatorStack.Pop(); // удалить "("
                }
            }

            while (operatorStack.Count > 0)
            {
                outputQueue.Enqueue(operatorStack.Pop());
            }

            return outputQueue;
        }

        private double EvaluateRPN(Queue<string> outputQueue)
        {
            Stack<double> valueStack = new Stack<double>();

            while (outputQueue.Count > 0)
            {
                string token = outputQueue.Dequeue();

                if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                {
                    valueStack.Push(number);
                }
                else if (token == "!")
                {
                    if (valueStack.Count < 1)
                        throw new InvalidOperationException("Недостаточно операндов для факториала");

                    double a = valueStack.Pop();

                    if (a < 0 || a != Math.Floor(a))
                        throw new InvalidOperationException("Факториал определён только для неотрицательных целых чисел");

                    valueStack.Push(Factorial((int)a));
                }
                else if (token == "%")
                {
                    if (valueStack.Count < 1)
                        throw new InvalidOperationException("Недостаточно операндов для процента");

                    double a = valueStack.Pop();
                    valueStack.Push(a / 100.0);
                }

                else if (IsOperator(token))
                {
                    if (valueStack.Count < 2)
                        throw new InvalidOperationException("Недостаточно операндов");

                    double b = valueStack.Pop();
                    double a = valueStack.Pop();
                    double result = 0;

                    switch (token)
                    {
                        case "+": result = a + b; break;
                        case "-": result = a - b; break;
                        case "*": result = a * b; break;
                        case "/": result = a / b; break;
                        case "^": result = Math.Pow(a, b); break;
                    }

                    valueStack.Push(result);
                }

            }

            if (valueStack.Count != 1)
                throw new InvalidOperationException("Ошибка вычисления выражения");

            return valueStack.Pop();
        }

        private bool IsOperator(string token)
        {
            return "+-*/^!%".Contains(token);
        }

        private bool IsFunction(string token)
        {
            return token == "sin" || token == "cos" || token == "tan"; // если будешь добавлять функции
        }

        private int GetPrecedence(string op)
        {
            switch (op)
            {
                case "+": case "-": return 1;
                case "*": case "/": return 2;
                case "^": return 3;
                case "!": case "%": return 4;
                default: return 0;
            }
        }

        private bool IsLeftAssociative(string op)
        {
            return op != "^" && op != "!" && op != "%"; // "^" — правоассоциативный
        }

        private double Factorial(int n)
        {
            if (n == 0 || n == 1) return 1;
            double result = 1;
            for (int i = 2; i <= n; i++) result *= i;
            return result;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text += "-";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text += "/";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text += "!";
        }

        private void button21_Click(object sender, EventArgs e)
        {
            textBox1.Text += "(";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Text += "+";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text += "*";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text += "%";
        }

        private void button22_Click(object sender, EventArgs e)
        {
            textBox1.Text += ")";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
        }

        private void button19_Click(object sender, EventArgs e)
        {
            textBox1.Text += ".";
        }

        private void button23_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
        }

        private void button20_Click(object sender, EventArgs e)
        {
            textBox1.Text += "^";
        }
        private void button17_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }
        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3.141592";
        }
        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button23_Click(sender, e);
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void помощьToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Программа разработана в 2025 году. Все права защищены.\nЕсли вы обнаружили ошибку в работе программы, пожалуйста, сообщите об этом по адресу: bazuevaas@std.mininuniver.ru.\r\nРазработчик: Базуева Александра", "О Программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
