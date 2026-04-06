// ============================================================
// Form1.Designer.cs — Auto-Generated UI Layout
// Defines all controls, sizes, colours, and layout anchors.
// ============================================================

namespace CalculatorApp;

partial class Form1
{
    /// <summary>Required designer variable.</summary>
    private System.ComponentModel.IContainer components = null!;

    // ── Control Declarations ──────────────────────────────────

    // Display
    private System.Windows.Forms.Label txtDisplay  = null!;
    private System.Windows.Forms.Label lblExpression = null!;

    // Digit buttons
    private System.Windows.Forms.Button btn0 = null!, btn1 = null!, btn2 = null!;
    private System.Windows.Forms.Button btn3 = null!, btn4 = null!, btn5 = null!;
    private System.Windows.Forms.Button btn6 = null!, btn7 = null!, btn8 = null!;
    private System.Windows.Forms.Button btn9 = null!;

    // Operator buttons
    private System.Windows.Forms.Button btnAdd      = null!;
    private System.Windows.Forms.Button btnSubtract = null!;
    private System.Windows.Forms.Button btnMultiply = null!;
    private System.Windows.Forms.Button btnDivide   = null!;
    private System.Windows.Forms.Button btnEquals   = null!;

    // Function buttons
    private System.Windows.Forms.Button btnClear      = null!;
    private System.Windows.Forms.Button btnBackspace  = null!;
    private System.Windows.Forms.Button btnDecimal    = null!;
    private System.Windows.Forms.Button btnToggleSign = null!;
    private System.Windows.Forms.Button btnPercent    = null!;

    // Layout panel
    private System.Windows.Forms.TableLayoutPanel tableLayout = null!;
    private System.Windows.Forms.Panel displayPanel = null!;

    // ── Dispose ───────────────────────────────────────────────

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    // ── InitializeComponent ───────────────────────────────────

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        // ── Instantiate All Controls ──────────────────────────
        displayPanel  = new System.Windows.Forms.Panel();
        txtDisplay    = new System.Windows.Forms.Label();
        lblExpression = new System.Windows.Forms.Label();
        tableLayout   = new System.Windows.Forms.TableLayoutPanel();

        btn0 = CreateButton("0"); btn1 = CreateButton("1");
        btn2 = CreateButton("2"); btn3 = CreateButton("3");
        btn4 = CreateButton("4"); btn5 = CreateButton("5");
        btn6 = CreateButton("6"); btn7 = CreateButton("7");
        btn8 = CreateButton("8"); btn9 = CreateButton("9");

        btnAdd      = CreateButton("+",  ButtonType.Operator);
        btnSubtract = CreateButton("−",  ButtonType.Operator);
        btnMultiply = CreateButton("×",  ButtonType.Operator);
        btnDivide   = CreateButton("÷",  ButtonType.Operator);
        btnEquals   = CreateButton("=",  ButtonType.Equals);

        btnClear      = CreateButton("C",   ButtonType.Function);
        btnBackspace  = CreateButton("⌫",   ButtonType.Function);
        btnDecimal    = CreateButton(".",   ButtonType.Digit);
        btnToggleSign = CreateButton("+/−", ButtonType.Function);
        btnPercent    = CreateButton("%",   ButtonType.Function);

        // ── Form Properties ───────────────────────────────────
        SuspendLayout();

        Text            = "Calculator";
        MinimumSize     = new Size(340, 560);
        Size            = new Size(380, 620);
        BackColor       = Color.FromArgb(28, 28, 30);         // Dark background
        FormBorderStyle = FormBorderStyle.Sizable;
        StartPosition   = FormStartPosition.CenterScreen;
        Font            = new Font("Segoe UI", 13f, FontStyle.Regular);
        AutoScaleMode   = System.Windows.Forms.AutoScaleMode.Font;

        // ── Display Panel ─────────────────────────────────────
        displayPanel.Dock      = DockStyle.Top;
        displayPanel.Height    = 140;
        displayPanel.BackColor = Color.FromArgb(28, 28, 30);
        displayPanel.Padding   = new Padding(16, 10, 16, 0);

        // Expression label (shows e.g. "12 +")
        lblExpression.Dock      = DockStyle.Top;
        lblExpression.Height    = 28;
        lblExpression.TextAlign = ContentAlignment.MiddleRight;
        lblExpression.ForeColor = Color.FromArgb(130, 130, 135);
        lblExpression.Font      = new Font("Segoe UI", 12f, FontStyle.Regular);
        lblExpression.Text      = "";

        // Main display label
        txtDisplay.Dock      = DockStyle.Fill;
        txtDisplay.Text      = "0";
        txtDisplay.TextAlign = ContentAlignment.MiddleRight;
        txtDisplay.ForeColor = Color.White;
        txtDisplay.Font      = new Font("Segoe UI", 36f, FontStyle.Bold);
        txtDisplay.Padding   = new Padding(0, 0, 4, 0);

        displayPanel.Controls.Add(txtDisplay);
        displayPanel.Controls.Add(lblExpression);

        // ── Table Layout (Button Grid) ─────────────────────────
        // 5 rows × 4 columns of buttons
        tableLayout.Dock        = DockStyle.Fill;
        tableLayout.BackColor   = Color.FromArgb(28, 28, 30);
        tableLayout.ColumnCount = 4;
        tableLayout.RowCount    = 5;
        tableLayout.Padding     = new Padding(8);
        tableLayout.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;

        // All 4 columns equal width
        for (int c = 0; c < 4; c++)
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

        // All 5 rows equal height
        for (int r = 0; r < 5; r++)
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20f));

        // ── Place Buttons in Grid ─────────────────────────────
        // Row 0: C  +/−  %  ÷
        tableLayout.Controls.Add(btnClear,      0, 0);
        tableLayout.Controls.Add(btnToggleSign, 1, 0);
        tableLayout.Controls.Add(btnPercent,    2, 0);
        tableLayout.Controls.Add(btnDivide,     3, 0);

        // Row 1: 7  8  9  ×
        tableLayout.Controls.Add(btn7, 0, 1);
        tableLayout.Controls.Add(btn8, 1, 1);
        tableLayout.Controls.Add(btn9, 2, 1);
        tableLayout.Controls.Add(btnMultiply, 3, 1);

        // Row 2: 4  5  6  −
        tableLayout.Controls.Add(btn4, 0, 2);
        tableLayout.Controls.Add(btn5, 1, 2);
        tableLayout.Controls.Add(btn6, 2, 2);
        tableLayout.Controls.Add(btnSubtract, 3, 2);

        // Row 3: 1  2  3  +
        tableLayout.Controls.Add(btn1, 0, 3);
        tableLayout.Controls.Add(btn2, 1, 3);
        tableLayout.Controls.Add(btn3, 2, 3);
        tableLayout.Controls.Add(btnAdd, 3, 3);

        // Row 4: ⌫  0  .  =
        tableLayout.Controls.Add(btnBackspace, 0, 4);
        tableLayout.Controls.Add(btn0,         1, 4);
        tableLayout.Controls.Add(btnDecimal,   2, 4);
        tableLayout.Controls.Add(btnEquals,    3, 4);

        // ── Wire Event Handlers ───────────────────────────────
        btnEquals.Click   += BtnEquals_Click;
        btnClear.Click    += BtnClear_Click;
        btnBackspace.Click += BtnBackspace_Click;
        btnDecimal.Click  += BtnDecimal_Click;
        btnToggleSign.Click += BtnToggleSign_Click;
        btnPercent.Click  += BtnPercent_Click;

        // ── Assemble Form ─────────────────────────────────────
        Controls.Add(tableLayout);    // Fill — sits below display
        Controls.Add(displayPanel);   // Top — display area

        ResumeLayout(false);
        PerformLayout();
    }

    // ── Button Factory ────────────────────────────────────────

    private enum ButtonType { Digit, Operator, Equals, Function }

    /// <summary>
    /// Creates a styled calculator button.
    /// Each button type has a distinct background colour that matches
    /// the iOS-style calculator design language.
    /// </summary>
    private static System.Windows.Forms.Button CreateButton(string text, ButtonType type = ButtonType.Digit)
    {
        var btn = new System.Windows.Forms.Button
        {
            Text      = text,
            Dock      = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            Font      = new Font("Segoe UI", 16f, FontStyle.Regular),
            Cursor    = Cursors.Hand,
            Margin    = new Padding(4),
            UseVisualStyleBackColor = false,
            TabStop   = false,   // Prevent tab focus stealing keyboard from form
        };

        btn.FlatAppearance.BorderSize = 0;

        // Colour scheme by button type
        switch (type)
        {
            case ButtonType.Digit:
                btn.BackColor = Color.FromArgb(58, 58, 60);    // Dark grey
                btn.ForeColor = Color.White;
                break;

            case ButtonType.Function:
                btn.BackColor = Color.FromArgb(99, 99, 102);   // Medium grey
                btn.ForeColor = Color.White;
                break;

            case ButtonType.Operator:
                btn.BackColor = Color.FromArgb(255, 149, 0);   // Vibrant orange
                btn.ForeColor = Color.White;
                break;

            case ButtonType.Equals:
                btn.BackColor = Color.FromArgb(255, 149, 0);   // Same orange as operator
                btn.ForeColor = Color.White;
                break;
        }

        // Hover effect — slightly lighter shade on mouse-over
        Color hoverColor = LightenColor(btn.BackColor, 20);
        btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
        btn.MouseLeave += (s, e) => btn.BackColor = GetOriginalColor(type);

        // Press effect — slightly darker on mouse-down
        Color pressColor = DarkenColor(GetOriginalColor(type), 20);
        btn.MouseDown += (s, e) => btn.BackColor = pressColor;
        btn.MouseUp   += (s, e) => btn.BackColor = hoverColor;

        return btn;
    }

    // ── Color Helpers ─────────────────────────────────────────

    private static Color GetOriginalColor(ButtonType type) => type switch
    {
        ButtonType.Digit    => Color.FromArgb(58,  58,  60),
        ButtonType.Function => Color.FromArgb(99,  99,  102),
        ButtonType.Operator => Color.FromArgb(255, 149, 0),
        ButtonType.Equals   => Color.FromArgb(255, 149, 0),
        _                   => Color.Gray
    };

    private static Color LightenColor(Color color, int amount) =>
        Color.FromArgb(
            Math.Min(255, color.R + amount),
            Math.Min(255, color.G + amount),
            Math.Min(255, color.B + amount));

    private static Color DarkenColor(Color color, int amount) =>
        Color.FromArgb(
            Math.Max(0, color.R - amount),
            Math.Max(0, color.G - amount),
            Math.Max(0, color.B - amount));
}
