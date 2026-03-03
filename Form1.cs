using System;
using System.Windows.Forms;

namespace SDC_B_2_SciCalc
{
    public partial class Form1 : Form
    {
        private bool newEntry = true;

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true; // Keyboard support
            txtDisplay.GotFocus += (s, e) => { this.ActiveControl = null; };
            foreach (Control c in tableLayoutPanel1.Controls)
            {
                if (c is Button btn)
                    btn.Click += (s, e) => { this.ActiveControl = null; };
            }
        }

        // ── Helpers ──────────────────────────────────────────────

        private void Append(string value)
        {
            txtDisplay.ForeColor = System.Drawing.Color.White;  // ← back to white on input
            if (newEntry)
            {
                txtDisplay.Text = value;
                newEntry = false;
            }
            else
            {
                txtDisplay.Text += value;
            }
        }

        private void AppendOperator(string op)
        {
            txtDisplay.ForeColor = System.Drawing.Color.White;
            // If newEntry is true, a result is on screen — carry it forward
            if (newEntry)
            {
                newEntry = false;
            }
            txtDisplay.Text += op;
        }

        private double CurrentValue()
            => double.TryParse(txtDisplay.Text, out double v) ? v : 0;

        private void ShowResult(double result)
        {
            double rounded = Math.Round(result, 10);
            if (double.IsNaN(rounded) || double.IsInfinity(rounded))
            {
                txtDisplay.Text = "Error";
                txtDisplay.ForeColor = System.Drawing.Color.Red;    // ← red for error
            }
            else
            {
                txtDisplay.Text = rounded.ToString("G10");
                txtDisplay.ForeColor = System.Drawing.Color.Lime;   // ← green for result
            }
            newEntry = true;
        }

        // ── Digit & Dot Buttons ───────────────────────────────────

        private void btn0_Click(object sender, EventArgs e) => Append("0");
        private void btn1_Click(object sender, EventArgs e) => Append("1");
        private void btn2_Click(object sender, EventArgs e) => Append("2");
        private void btn3_Click(object sender, EventArgs e) => Append("3");
        private void btn4_Click(object sender, EventArgs e) => Append("4");
        private void btn5_Click(object sender, EventArgs e) => Append("5");
        private void btn6_Click(object sender, EventArgs e) => Append("6");
        private void btn7_Click(object sender, EventArgs e) => Append("7");
        private void btn8_Click(object sender, EventArgs e) => Append("8");
        private void btn9_Click(object sender, EventArgs e) => Append("9");

        private void btnDot_Click(object sender, EventArgs e)
        {
            txtDisplay.ForeColor = System.Drawing.Color.White;
            if (newEntry)
            {
                txtDisplay.Text = "0.";
                newEntry = false;
                return;
            }

            // Find the last number segment and check if it already has a dot
            string text = txtDisplay.Text;
            int lastOpPos = -1;
            for (int i = text.Length - 1; i >= 0; i--)
            {
                if (text[i] == '+' || text[i] == '-' ||
                    text[i] == '*' || text[i] == '/' ||
                    text[i] == '(')
                {
                    lastOpPos = i;
                    break;
                }
            }

            string lastSegment = text.Substring(lastOpPos + 1);
            if (!lastSegment.Contains("."))
                txtDisplay.Text += ".";
        }

        // ── +/- and % ─────────────────────────────────────────────

        private void btnNegate_Click(object sender, EventArgs e)
        {
            txtDisplay.ForeColor = System.Drawing.Color.White;
            if (txtDisplay.Text.StartsWith("-"))
                txtDisplay.Text = txtDisplay.Text.Substring(1);
            else
                txtDisplay.Text = "-" + txtDisplay.Text;
        }

        private void btnPercent_Click(object sender, EventArgs e)
        {
            try
            {
                double result = ExpressionParser.Evaluate(txtDisplay.Text) / 100;
                ShowResult(result);
            }
            catch
            {
                txtDisplay.Text = "Error";
            }
        }

        // ── Parentheses ───────────────────────────────────────────

        private void btnOpenParen_Click(object sender, EventArgs e)
        {
            txtDisplay.ForeColor = System.Drawing.Color.White;
            Append("(");
        }

        private void btnCloseParen_Click(object sender, EventArgs e)
        {
            txtDisplay.ForeColor = System.Drawing.Color.White;
            Append(")");
        }

        // ── Basic Operators ───────────────────────────────────────

        private void btnAdd_Click(object sender, EventArgs e) => AppendOperator("+");
        private void btnSubtract_Click(object sender, EventArgs e) => AppendOperator("-");
        private void btnMultiply_Click(object sender, EventArgs e) => AppendOperator("*");
        private void btnDivide_Click(object sender, EventArgs e) => AppendOperator("/");
        private void btnPower_Click(object sender, EventArgs e) => AppendOperator("^");

        // ── Equals ────────────────────────────────────────────────

        private void btnEquals_Click(object sender, EventArgs e)
        {
            try
            {
                double result = ExpressionParser.Evaluate(txtDisplay.Text);
                ShowResult(result);
            }
            catch
            {
                txtDisplay.Text = "Error";
                newEntry = true;
            }
        }

        // ── Scientific Functions ──────────────────────────────────

        private void btnSin_Click(object sender, EventArgs e) => Append("sin(");
        private void btnCos_Click(object sender, EventArgs e) => Append("cos(");
        private void btnTan_Click(object sender, EventArgs e) => Append("tan(");
        private void btnLog_Click(object sender, EventArgs e) => Append("log(");
        private void btnLn_Click(object sender, EventArgs e) => Append("ln(");

        // ── Constants ─────────────────────────────────────────────

        private void btnPi_Click(object sender, EventArgs e) => Append("pi");
        private void btnE_Click(object sender, EventArgs e) => Append("e");

        // ── Backspace & Clear ─────────────────────────────────────

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            txtDisplay.ForeColor = System.Drawing.Color.White;
            string text = txtDisplay.Text;

            // If the display shows Error, clear to 0
            if (text == "Error")
            {
                txtDisplay.Text = "0";
                newEntry = true;
                return;
            }

            // If the text ends with a function name, remove the whole thing
            string[] functions = { "sin(", "cos(", "tan(", "log(", "ln(" };
            foreach (string fn in functions)
            {
                if (text.EndsWith(fn))
                {
                    txtDisplay.Text = text.Length > fn.Length
                        ? text.Substring(0, text.Length - fn.Length)
                        : "0";
                    return;
                }
            }

            // Otherwise delete one character at a time
            if (text.Length > 1)
                txtDisplay.Text = text.Substring(0, text.Length - 1);
            else
                txtDisplay.Text = "0";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.ForeColor = System.Drawing.Color.White;
            txtDisplay.Text = "0";
            newEntry = true;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            // Handle Shift combinations first
            if (e.Shift)
            {
                switch (e.KeyCode)
                {
                    case Keys.D5: btnPercent_Click(null, null); break;  // Shift+5 → %
                    case Keys.D6: AppendOperator("^"); break;           // Shift+6 → ^
                    case Keys.D8: AppendOperator("*"); break;           // Shift+8 → *
                    case Keys.D9: Append("("); break;                   // Shift+9 → (
                    case Keys.D0: Append(")"); break;                   // Shift+0 → )
                    case Keys.Oemplus: AppendOperator("+"); break;      // Shift+= → +
                }
                e.Handled = true;
                return;
            }

            // Handle non-shift keys
            switch (e.KeyCode)
            {
                // ── Digits ───────────────────────────────────────────
                case Keys.D0: case Keys.NumPad0: Append("0"); break;
                case Keys.D1: case Keys.NumPad1: Append("1"); break;
                case Keys.D2: case Keys.NumPad2: Append("2"); break;
                case Keys.D3: case Keys.NumPad3: Append("3"); break;
                case Keys.D4: case Keys.NumPad4: Append("4"); break;
                case Keys.D5: case Keys.NumPad5: Append("5"); break;
                case Keys.D6: case Keys.NumPad6: Append("6"); break;
                case Keys.D7: case Keys.NumPad7: Append("7"); break;
                case Keys.D8: case Keys.NumPad8: Append("8"); break;
                case Keys.D9: case Keys.NumPad9: Append("9"); break;

                // ── Operators ─────────────────────────────────────────
                case Keys.Add: AppendOperator("+"); break;
                case Keys.Subtract: case Keys.OemMinus: AppendOperator("-"); break;
                case Keys.Multiply: AppendOperator("*"); break;
                case Keys.Divide: AppendOperator("/"); break;

                // ── Dot ───────────────────────────────────────────────
                case Keys.OemPeriod: case Keys.Decimal: btnDot_Click(null, null); break;

                // ── Equals & Enter ────────────────────────────────────
                case Keys.Enter: btnEquals_Click(null, null); break;
                case Keys.Oemplus: btnEquals_Click(null, null); break;

                // ── Backspace ─────────────────────────────────────────
                case Keys.Back: btnBackspace_Click(null, null); break;

                // ── Clear ─────────────────────────────────────────────
                case Keys.Escape: case Keys.Delete: btnClear_Click(null, null); break;

                // ── Negate ────────────────────────────────────────────
                case Keys.F1: btnNegate_Click(null, null); break;
            }

            e.Handled = true;
        }
    }
}