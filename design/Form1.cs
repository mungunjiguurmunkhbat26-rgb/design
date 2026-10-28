using System;
using System.Globalization;
using System.Windows.Forms;

namespace design
{
    public partial class Form1 : Form
    {
        // button1  = display (0)
        // button2  = MC,  button3 = MR,  button4 = MS,  button5 = M+
        // button6  = %,   button7 = CE,  button8 = C,   button9 = <-
        // button10 = 1/x, button11 = x^2, button12 = sqrt, button13 = /
        // button14 = 7,  button15 = 8,  button16 = 9,  button17 = *
        // button18 = 4,  button19 = 5,  button20 = 6,  button21 = -
        // button22 = 1,  button23 = 2,  button24 = 3,  button25 = +
        // button26 = +/-, button27 = 0, button28 = ., button29 = =

        string cur = "0";      // odoo haragdaj bui too
        double prev = 0;       // ehnii operand
        string op = null;      // "+", "-", "*", "/"
        bool fresh = true;     // daraagiin too shine too ehlene
        double mem = 0;        // memory
        bool error = false;

        public Form1()
        {
            InitializeComponent();
            WireButtons();
            ShowDisplay();
        }

        // ---------- Designer-ийн үүсгэсэн хоосон event-үүд ----------
        // (Form1.Designer.cs эдгээрийг хайдаг. Жинхэнэ логик нь WireButtons() доторх.)
        private void Form1_Load(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e) { }
        private void button13_Click(object sender, EventArgs e) { }
        private void button20_Click(object sender, EventArgs e) { }
        private void button21_Click(object sender, EventArgs e) { }
        private void button26_Click(object sender, EventArgs e) { }
        private void button28_Click(object sender, EventArgs e) { }
        private void button29_Click(object sender, EventArgs e) { }

        // ---------- Button-uudiig Click event-d holbono ----------
        void WireButtons()
        {
            // Toonuud
            button27.Click += (s, e) => Digit("0");
            button22.Click += (s, e) => Digit("1");
            button23.Click += (s, e) => Digit("2");
            button24.Click += (s, e) => Digit("3");
            button18.Click += (s, e) => Digit("4");
            button19.Click += (s, e) => Digit("5");
            button20.Click += (s, e) => Digit("6");
            button14.Click += (s, e) => Digit("7");
            button15.Click += (s, e) => Digit("8");
            button16.Click += (s, e) => Digit("9");
            button28.Click += (s, e) => Dot();

            // Operatoruud
            button25.Click += (s, e) => Operator("+");
            button21.Click += (s, e) => Operator("-");
            button17.Click += (s, e) => Operator("*");
            button13.Click += (s, e) => Operator("/");
            button29.Click += (s, e) => DoEquals();

            // Tusgai tovchuud
            button6.Click += (s, e) => Percent();
            button7.Click += (s, e) => ClearEntry();
            button8.Click += (s, e) => ClearAll();
            button9.Click += (s, e) => Backspace();
            button10.Click += (s, e) => Unary(x => x == 0 ? double.NaN : 1 / x, "Cannot divide by zero");
            button11.Click += (s, e) => Unary(x => x * x, "Overflow");
            button12.Click += (s, e) => Unary(x => x < 0 ? double.NaN : Math.Sqrt(x), "Invalid input");
            button26.Click += (s, e) => Negate();

            // Memory
            button2.Click += (s, e) => { mem = 0; };                                   // MC
            button3.Click += (s, e) => { ResetError(); cur = Fmt(mem); fresh = true; ShowDisplay(); }; // MR
            button4.Click += (s, e) => { mem = Val(); fresh = true; };                 // MS
            button5.Click += (s, e) => { mem += Val(); fresh = true; };                // M+
        }

        // ---------- Tuslah function-uud ----------
        double Val()
        {
            return double.Parse(cur, CultureInfo.InvariantCulture);
        }

        string Fmt(double n)
        {
            return n.ToString("G12", CultureInfo.InvariantCulture);
        }

        void ShowDisplay()
        {
            button1.Text = cur;
        }

        void Fail(string msg)
        {
            cur = msg;
            error = true;
            op = null;
            prev = 0;
            fresh = true;
            ShowDisplay();
        }

        void ResetError()
        {
            if (error)
            {
                error = false;
                cur = "0";
            }
        }

        double Calc(double a, string o, double b)
        {
            switch (o)
            {
                case "+": return a + b;
                case "-": return a - b;
                case "*": return a * b;
                case "/": return b == 0 ? double.NaN : a / b;
            }
            return b;
        }

        // ---------- Uildluud ----------
        void Digit(string d)
        {
            ResetError();
            if (fresh)
            {
                cur = d;
                fresh = false;
            }
            else if (cur.Replace("-", "").Replace(".", "").Length < 16)
            {
                cur = (cur == "0") ? d : cur + d;
            }
            ShowDisplay();
        }

        void Dot()
        {
            ResetError();
            if (fresh)
            {
                cur = "0.";
                fresh = false;
            }
            else if (!cur.Contains("."))
            {
                cur += ".";
            }
            ShowDisplay();
        }

        void Operator(string o)
        {
            ResetError();
            if (op != null && !fresh)
            {
                double r = Calc(prev, op, Val());
                if (double.IsNaN(r) || double.IsInfinity(r)) { Fail("Cannot divide by zero"); return; }
                prev = r;
                cur = Fmt(r);
            }
            else
            {
                prev = Val();
            }
            op = o;
            fresh = true;
            ShowDisplay();
        }

        void DoEquals()
        {
            if (op == null) return;
            double r = Calc(prev, op, Val());
            if (double.IsNaN(r) || double.IsInfinity(r)) { Fail("Cannot divide by zero"); return; }
            cur = Fmt(r);
            op = null;
            prev = 0;
            fresh = true;
            ShowDisplay();
        }

        void Percent()
        {
            ResetError();
            double x = Val();
            double r = (op != null) ? prev * x / 100 : x / 100;
            cur = Fmt(r);
            fresh = true;
            ShowDisplay();
        }

        void Unary(Func<double, double> f, string errMsg)
        {
            ResetError();
            double r = f(Val());
            if (double.IsNaN(r) || double.IsInfinity(r)) { Fail(errMsg); return; }
            cur = Fmt(r);
            fresh = true;
            ShowDisplay();
        }

        void Negate()
        {
            ResetError();
            if (cur == "0") return;
            cur = cur.StartsWith("-") ? cur.Substring(1) : "-" + cur;
            ShowDisplay();
        }

        void ClearEntry()
        {
            ResetError();
            cur = "0";
            fresh = true;
            ShowDisplay();
        }

        void ClearAll()
        {
            cur = "0";
            prev = 0;
            op = null;
            fresh = true;
            error = false;
            ShowDisplay();
        }

        void Backspace()
        {
            ResetError();
            if (fresh) return;
            cur = cur.Substring(0, cur.Length - 1);
            if (cur == "" || cur == "-") cur = "0";
            ShowDisplay();
        }
    }
}
