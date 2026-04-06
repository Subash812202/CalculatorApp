// ============================================================
// CalculatorLogic.cs — Core Calculator Business Logic
// Separated from UI for testability and clean architecture.
// ============================================================

namespace CalculatorApp;

/// <summary>
/// Represents the result of a calculator operation.
/// Encapsulates both the computed value and any error message.
/// </summary>
public record CalculatorResult(double Value, bool IsError = false, string ErrorMessage = "");

/// <summary>
/// Encapsulates all calculator state and arithmetic logic.
/// This class is completely independent of any UI framework.
/// </summary>
public class CalculatorLogic
{
    // ── Internal State ────────────────────────────────────────
    private double _firstOperand = 0;       // Left-hand side of the operation
    private double _secondOperand = 0;      // Right-hand side of the operation
    private string _pendingOperator = "";   // Operator waiting to be applied (+, -, *, /)
    private bool _isNewEntry = true;        // True when the next digit starts a fresh number
    private bool _justCalculated = false;   // True immediately after pressing '='
    private string _currentInput = "0";    // Raw string currently shown on display

    // ── Public Read-Only State ────────────────────────────────

    /// <summary>The string currently shown on the calculator display.</summary>
    public string CurrentDisplay => _currentInput;

    /// <summary>The pending operator (e.g., "+"), or empty string if none.</summary>
    public string PendingOperator => _pendingOperator;

    // ── Digit / Decimal Input ─────────────────────────────────

    /// <summary>
    /// Appends a digit character ('0'–'9') to the current input.
    /// Handles leading-zero suppression and max digit length.
    /// </summary>
    /// <param name="digit">Single digit character to append.</param>
    /// <returns>The updated display string.</returns>
    public string AppendDigit(char digit)
    {
        const int MaxDigits = 15; // Limit to avoid floating-point display issues

        if (_isNewEntry || _justCalculated)
        {
            // Start fresh with the new digit
            _currentInput = digit == '0' ? "0" : digit.ToString();
            _isNewEntry = false;
            _justCalculated = false;
        }
        else
        {
            // Guard against excessive length
            if (_currentInput.Replace("-", "").Replace(".", "").Length >= MaxDigits)
                return _currentInput;

            // Suppress multiple leading zeros (e.g., "00" → "0")
            if (_currentInput == "0" && digit != '.')
                _currentInput = digit.ToString();
            else
                _currentInput += digit;
        }

        return _currentInput;
    }

    /// <summary>
    /// Appends a decimal point to the current input.
    /// Ensures only one decimal point is allowed per number.
    /// </summary>
    /// <returns>The updated display string.</returns>
    public string AppendDecimal()
    {
        if (_isNewEntry || _justCalculated)
        {
            _currentInput = "0.";
            _isNewEntry = false;
            _justCalculated = false;
            return _currentInput;
        }

        // Prevent duplicate decimal points
        if (!_currentInput.Contains('.'))
            _currentInput += '.';

        return _currentInput;
    }

    // ── Operator Handling ─────────────────────────────────────

    /// <summary>
    /// Stores the current input as the first operand and records the operator.
    /// If an operator is already pending, performs the chained calculation first.
    /// </summary>
    /// <param name="op">Operator symbol: "+", "-", "*", or "/".</param>
    /// <returns>A CalculatorResult with the displayed value (or error).</returns>
    public CalculatorResult SetOperator(string op)
    {
        // If there's already a pending operation and fresh data, chain it
        if (!string.IsNullOrEmpty(_pendingOperator) && !_isNewEntry)
        {
            var chainResult = Calculate();
            if (chainResult.IsError)
                return chainResult;

            _firstOperand = chainResult.Value;
            _currentInput = FormatNumber(_firstOperand);
        }
        else
        {
            // Parse current input as first operand
            if (!double.TryParse(_currentInput, out _firstOperand))
                return Error("Invalid number");
        }

        _pendingOperator = op;
        _isNewEntry = true;      // Next digit starts the second operand
        _justCalculated = false;

        return new CalculatorResult(_firstOperand);
    }

    // ── Calculation ───────────────────────────────────────────

    /// <summary>
    /// Performs the pending operation using both operands.
    /// Updates internal state and returns the result.
    /// </summary>
    /// <returns>A CalculatorResult with the computed value (or error).</returns>
    public CalculatorResult Calculate()
    {
        // Nothing to calculate if no operator has been set
        if (string.IsNullOrEmpty(_pendingOperator))
            return new CalculatorResult(double.TryParse(_currentInput, out double current) ? current : 0);

        // Parse the second operand from the current display
        if (!double.TryParse(_currentInput, out _secondOperand))
            return Error("Invalid number");

        double result;

        switch (_pendingOperator)
        {
            case "+":
                result = _firstOperand + _secondOperand;
                break;
            case "-":
                result = _firstOperand - _secondOperand;
                break;
            case "*":
                result = _firstOperand * _secondOperand;
                break;
            case "/":
                // Guard against division by zero
                if (_secondOperand == 0)
                    return Error("Cannot divide by zero");
                result = _firstOperand / _secondOperand;
                break;
            default:
                return Error($"Unknown operator: {_pendingOperator}");
        }

        // Check for mathematical overflow / undefined results
        if (double.IsInfinity(result) || double.IsNaN(result))
            return Error("Math error");

        // Update state for potential chained operations
        _firstOperand = result;
        _currentInput = FormatNumber(result);
        _pendingOperator = "";
        _isNewEntry = true;
        _justCalculated = true;

        return new CalculatorResult(result);
    }

    // ── Editing ───────────────────────────────────────────────

    /// <summary>
    /// Removes the last character from the current input (Backspace behaviour).
    /// Resets to "0" if the input becomes empty or is a single digit.
    /// </summary>
    /// <returns>The updated display string.</returns>
    public string Backspace()
    {
        // Don't allow backspace immediately after a completed calculation
        if (_justCalculated || _isNewEntry)
            return _currentInput;

        if (_currentInput.Length <= 1 || (_currentInput.Length == 2 && _currentInput.StartsWith('-')))
            _currentInput = "0";
        else
            _currentInput = _currentInput[..^1]; // Remove last character

        // Remove trailing decimal point for cleanliness
        if (_currentInput.EndsWith('.'))
            _currentInput = _currentInput[..^1];

        return _currentInput;
    }

    /// <summary>
    /// Resets the calculator to its initial state (equivalent to pressing C/AC).
    /// </summary>
    /// <returns>The reset display string "0".</returns>
    public string Clear()
    {
        _firstOperand = 0;
        _secondOperand = 0;
        _pendingOperator = "";
        _currentInput = "0";
        _isNewEntry = true;
        _justCalculated = false;

        return _currentInput;
    }

    /// <summary>
    /// Toggles the sign of the current number (positive ↔ negative).
    /// </summary>
    /// <returns>The updated display string.</returns>
    public string ToggleSign()
    {
        if (!double.TryParse(_currentInput, out double value))
            return _currentInput;

        value = -value;
        _currentInput = FormatNumber(value);
        return _currentInput;
    }

    /// <summary>
    /// Calculates the percentage value of the current number (÷ 100).
    /// </summary>
    /// <returns>The updated display string.</returns>
    public string Percentage()
    {
        if (!double.TryParse(_currentInput, out double value))
            return _currentInput;

        value /= 100;
        _currentInput = FormatNumber(value);
        _justCalculated = true;
        return _currentInput;
    }

    // ── Helpers ───────────────────────────────────────────────

    /// <summary>
    /// Formats a double into a clean display string.
    /// Uses up to 10 significant digits and strips trailing zeros.
    /// </summary>
    private static string FormatNumber(double number)
    {
        // Handle very large or very small numbers with scientific notation
        if (Math.Abs(number) >= 1e15 || (Math.Abs(number) < 1e-9 && number != 0))
            return number.ToString("G10");

        // Format with up to 10 decimal places, then strip trailing zeros
        string formatted = number.ToString("G10");
        return formatted;
    }

    /// <summary>Convenience factory for error results.</summary>
    private static CalculatorResult Error(string message) =>
        new(0, IsError: true, ErrorMessage: message);
}
