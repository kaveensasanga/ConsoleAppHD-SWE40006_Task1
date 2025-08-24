using System;
using System.Globalization;
using System.Windows.Forms;

namespace CalculatorHD
{
    public partial class Form1 : Form
    {
        private double _acc = 0;              // accumulator
        private string _op = null;            // pending operator: "+", "-", "×", "÷"
        private bool _startNew = true;        // start a new number on next digit

        public Form1()
        {
            InitializeComponent();
            txtDisplay.Text = "0";
        }

        private void DigitClick(object sender, EventArgs e)
        {
            var b = (Button)sender;
            var digit = b.Text;

            if (_startNew || txtDisplay.Text == "0")
            {
                txtDisplay.Text = (digit == ".") ? "0." : digit;
                _startNew = false;
            }
            else
            {
                if (digit == "." && txtDisplay.Text.Contains(".")) return;
                txtDisplay.Text += digit;
            }
        }

        private void OpClick(object sender, EventArgs e)
        {
            var b = (Button)sender;
            CommitPending();
            _op = b.Text;             // "+", "-", "×", "÷"
            _startNew = true;
        }

        private void EqualsClick(object sender, EventArgs e)
        {
            CommitPending();
            _op = null;
            _startNew = true;
        }

        private void ClearClick(object sender, EventArgs e)
        {
            _acc = 0;
            _op = null;
            _startNew = true;
            txtDisplay.Text = "0";
        }

        private void CommitPending()
        {
            // parse current display
            if (!double.TryParse(txtDisplay.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var cur))
            {
                MessageBox.Show("Invalid number");
                return;
            }

            if (_op == null)
            {
                // no pending operator: move display into accumulator
                _acc = cur;
            }
            else
            {
                switch (_op)
                {
                    case "+": _acc += cur; break;
                    case "−": _acc -= cur; break;
                    case "×": _acc *= cur; break;
                    case "÷":
                        if (cur == 0)
                        {
                            MessageBox.Show("Cannot divide by zero");
                            return;
                        }
                        _acc /= cur; break;
                }
            }

            txtDisplay.Text = _acc.ToString(CultureInfo.InvariantCulture);
        }
    }
}
