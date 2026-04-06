// ============================================================
// Form1.cs — Main Calculator Form (UI Logic)
// All UI event handlers and keyboard routing live here.
// Pure calculation logic is delegated to CalculatorLogic.
// ============================================================

using System.Drawing;
using System.Windows.Forms;

namespace CalculatorApp;

/// <summary>
/// The main calculator window.
/// Handles all user interaction (mouse clicks + keyboard) and
/// delegates arithmetic to <see cref="CalculatorLogic"/>.
/// </summary>
public partial class Form1 : Form
{
    // ── Fields ────────────────────────────────────────────────

    /// <summary>Encapsulates all calculator state and math.</summary>
    private readonly CalculatorLogic _calculator = new();

    /// <summary>Tracks whether the display is currently showing an error.</summary>
    private bool _isError = false;

    // ── Constructor ───────────────────────────────────────────

    public Form1()
    {
        InitializeComponent();

        // Enable keyboard input for the form
        KeyPreview = true;

        // Wire up keyboard handler
        KeyDown += Form1_KeyDown;

        // Set initial display value
        UpdateDisplay("0");

        // Subscribe all digit buttons to the shared digit handler
        WireDigitButtons();

        // Subscribe all operator buttons to the shared operator handler
        WireOperatorButtons();
    }

    // ── Button Wiring ─────────────────────────────────────────

    /// <summary>
    /// Connects each digit button's Click event to the shared digit handler.
    /// The button's Text property determines which digit was pressed.
    /// </summary>
    private void WireDigitButtons()
    {
        Button[] digitButtons =
        [
            btn0, btn1, btn2, btn3, btn4,
            btn5, btn6, btn7, btn8, btn9
        ];

        foreach (var btn in digitButtons)
            btn.Click += BtnDigit_Click;
    }

    /// <summary>
    /// Connects each operator button's Click event to the shared operator handler.
    /// </summary>
    private void WireOperatorButtons()
    {
        btnAdd.Click      += BtnOperator_Click;
        btnSubtract.Click += BtnOperator_Click;
        btnMultiply.Click += BtnOperator_Click;
        btnDivide.Click   += BtnOperator_Click;
    }

    // ── Digit & Decimal Handlers ──────────────────────────────

    /// <summary>Handles any digit button (0–9) click.</summary>
    private void BtnDigit_Click(object? sender, EventArgs e)
    {
        if (_isError) return;
        if (sender is not Button btn) return;

        char digit = btn.Text[0];
        string display = _calculator.AppendDigit(digit);
        UpdateDisplay(display);
    }

    /// <summary>Handles the decimal point button.</summary>
    private void BtnDecimal_Click(object sender, EventArgs e)
    {
        if (_isError) return;
        string display = _calculator.AppendDecimal();
        UpdateDisplay(display);
    }

    // ── Operator Handlers ─────────────────────────────────────

    /// <summary>Handles +, -, *, / operator button clicks.</summary>
    private void BtnOperator_Click(object? sender, EventArgs e)
    {
        if (_isError) return;
        if (sender is not Button btn) return;

        // Map button text to the internal operator symbol
        string op = btn.Text switch
        {
            "+" => "+",
            "−" => "-",   // Note: UI uses '−' (minus sign), logic uses '-'
            "×" => "*",
            "÷" => "/",
            _   => btn.Text
        };

        var result = _calculator.SetOperator(op);
        HandleResult(result);

        // Visually highlight the active operator
        HighlightOperatorButton(btn);
    }

    // ── Equals ────────────────────────────────────────────────

    /// <summary>Evaluates the pending operation and shows the result.</summary>
    private void BtnEquals_Click(object sender, EventArgs e)
    {
        if (_isError) return;

        var result = _calculator.Calculate();
        HandleResult(result);

        // Deselect any highlighted operator button
        ClearOperatorHighlights();
    }

    // ── Clear & Backspace ─────────────────────────────────────

    /// <summary>Clears all state and resets the display to 0.</summary>
    private void BtnClear_Click(object sender, EventArgs e)
    {
        _isError = false;
        string display = _calculator.Clear();
        UpdateDisplay(display);
        ClearOperatorHighlights();
        lblExpression.Text = "";
    }

    /// <summary>Removes the last entered digit (Backspace).</summary>
    private void BtnBackspace_Click(object sender, EventArgs e)
    {
        if (_isError) return;
        string display = _calculator.Backspace();
        UpdateDisplay(display);
    }

    /// <summary>Toggles sign of current number (+/-).</summary>
    private void BtnToggleSign_Click(object sender, EventArgs e)
    {
        if (_isError) return;
        string display = _calculator.ToggleSign();
        UpdateDisplay(display);
    }

    /// <summary>Converts current number to percentage (÷ 100).</summary>
    private void BtnPercent_Click(object sender, EventArgs e)
    {
        if (_isError) return;
        string display = _calculator.Percentage();
        UpdateDisplay(display);
    }

    // ── Keyboard Support ──────────────────────────────────────

    /// <summary>
    /// Maps physical keyboard keys to calculator actions.
    /// Provides full keyboard operability without needing the mouse.
    /// </summary>
    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            // Shift+8 = * on standard keyboards
            case Keys.D8 when e.Shift:
                SimulateOperator("*");
                break;

            // Digit row & numpad digits
            case Keys.D0 or Keys.NumPad0: SimulateDigit('0'); break;
            case Keys.D1 or Keys.NumPad1: SimulateDigit('1'); break;
            case Keys.D2 or Keys.NumPad2: SimulateDigit('2'); break;
            case Keys.D3 or Keys.NumPad3: SimulateDigit('3'); break;
            case Keys.D4 or Keys.NumPad4: SimulateDigit('4'); break;
            case Keys.D5 or Keys.NumPad5: SimulateDigit('5'); break;
            case Keys.D6 or Keys.NumPad6: SimulateDigit('6'); break;
            case Keys.D7 or Keys.NumPad7: SimulateDigit('7'); break;
            case Keys.D8 or Keys.NumPad8: SimulateDigit('8'); break;
            case Keys.D9 or Keys.NumPad9: SimulateDigit('9'); break;

            // Decimal point
            case Keys.Decimal or Keys.OemPeriod:
                BtnDecimal_Click(this, EventArgs.Empty);
                break;

            // Arithmetic operators
            case Keys.Add or Keys.Oemplus when e.Shift:
                SimulateOperator("+");
                break;
            case Keys.Add:
                SimulateOperator("+");
                break;
            case Keys.Subtract or Keys.OemMinus:
                SimulateOperator("-");
                break;
            case Keys.Multiply:
                SimulateOperator("*");
                break;
            case Keys.Divide or Keys.OemQuestion:
                SimulateOperator("/");
                break;

            // Equals / Enter
            case Keys.Return or Keys.Enter:
                BtnEquals_Click(this, EventArgs.Empty);
                break;

            // Backspace
            case Keys.Back:
                BtnBackspace_Click(this, EventArgs.Empty);
                break;

            // Escape = Clear
            case Keys.Escape:
                BtnClear_Click(this, EventArgs.Empty);
                break;
        }

        // Prevent the key from doing anything else (e.g., beeping)
        e.Handled = true;
        e.SuppressKeyPress = true;
    }

    /// <summary>Simulates a digit button press from the keyboard.</summary>
    private void SimulateDigit(char digit)
    {
        if (_isError) return;
        string display = _calculator.AppendDigit(digit);
        UpdateDisplay(display);
    }

    /// <summary>Simulates an operator button press from the keyboard.</summary>
    private void SimulateOperator(string op)
    {
        if (_isError) return;
        var result = _calculator.SetOperator(op);
        HandleResult(result);

        // Highlight the corresponding UI button
        Button? btn = op switch
        {
            "+" => btnAdd,
            "-" => btnSubtract,
            "*" => btnMultiply,
            "/" => btnDivide,
            _   => null
        };
        if (btn != null) HighlightOperatorButton(btn);
    }

    // ── UI Helpers ────────────────────────────────────────────

    /// <summary>
    /// Updates the main display label with the given text.
    /// Adjusts font size dynamically to fit long numbers.
    /// </summary>
    private void UpdateDisplay(string value)
    {
        txtDisplay.Text = value;
        AdjustDisplayFontSize(value);
    }

    /// <summary>
    /// Handles a CalculatorResult: shows error message or numeric value.
    /// </summary>
    private void HandleResult(CalculatorResult result)
    {
        if (result.IsError)
        {
            ShowError(result.ErrorMessage);
        }
        else
        {
            UpdateDisplay(_calculator.CurrentDisplay);

            // Show the expression in the secondary label for context
            if (!string.IsNullOrEmpty(_calculator.PendingOperator))
                lblExpression.Text = $"{_calculator.CurrentDisplay} {GetOperatorSymbol(_calculator.PendingOperator)}";
            else
                lblExpression.Text = "";
        }
    }

    /// <summary>Displays an error message on the screen and sets error state.</summary>
    private void ShowError(string message)
    {
        _isError = true;
        txtDisplay.Text = message;
        txtDisplay.Font = new Font(txtDisplay.Font.FontFamily, 18f, FontStyle.Regular);
        lblExpression.Text = "";
    }

    /// <summary>
    /// Dynamically shrinks font size when the displayed number is too wide.
    /// </summary>
    private void AdjustDisplayFontSize(string value)
    {
        float fontSize = value.Length switch
        {
            <= 9  => 36f,
            <= 12 => 28f,
            <= 15 => 22f,
            _     => 16f
        };
        txtDisplay.Font = new Font(txtDisplay.Font.FontFamily, fontSize, FontStyle.Bold);
    }

    /// <summary>Visually highlights the active operator button.</summary>
    private void HighlightOperatorButton(Button activeBtn)
    {
        ClearOperatorHighlights();

        activeBtn.BackColor = Color.FromArgb(255, 149, 0);   // Orange highlight
        activeBtn.ForeColor = Color.White;
    }

    /// <summary>Resets all operator buttons to their default colour.</summary>
    private void ClearOperatorHighlights()
    {
        Button[] opButtons = [btnAdd, btnSubtract, btnMultiply, btnDivide];
        foreach (var btn in opButtons)
        {
            btn.BackColor = Color.FromArgb(255, 149, 0);
            btn.ForeColor = Color.White;
        }
    }

    /// <summary>Converts internal operator symbol to a display-friendly symbol.</summary>
    private static string GetOperatorSymbol(string op) => op switch
    {
        "+" => "+",
        "-" => "−",
        "*" => "×",
        "/" => "÷",
        _   => op
    };
}
