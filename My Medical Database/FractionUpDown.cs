using System.ComponentModel;
using System.Globalization;

namespace My_Medical_Database
{
    /// <summary>
    /// A number box for tablet counts that shows halves and quarters as fractions ("1/2", "1 1/2")
    /// and accepts them when typed, as well as decimals ("0.5") and the ½ ¼ ¾ characters.
    /// The arrows step by a half.
    /// </summary>
    [DesignerCategory("Code")]
    public class FractionUpDown : NumericUpDown
    {
        public FractionUpDown()
        {
            DecimalPlaces = 2;                 // keeps quarters; the text is drawn by UpdateEditText
            Increment = 0.5m;
            Minimum = 0.25m;
            Maximum = 100m;
            Value = 1m;
        }

        /// <summary>"1/2", "1 1/2", "2"; anything that isn't a quarter step is shown as a decimal.</summary>
        public static string Format(decimal value)
        {
            decimal whole = Math.Floor(value);
            string? frac = (value - whole) switch
            {
                0m => "",
                0.25m => "1/4",
                0.5m => "1/2",
                0.75m => "3/4",
                _ => null,
            };
            if (frac == null) return value.ToString("0.##", CultureInfo.CurrentCulture);
            if (whole == 0 && frac != "") return frac;
            return frac == "" ? whole.ToString("0", CultureInfo.CurrentCulture) : $"{whole:0} {frac}";
        }

        /// <summary>Reads "1/2", "1 1/2", "1½", "0.5" and the like. False if it isn't a number.</summary>
        public static bool TryParse(string? text, out decimal value)
        {
            value = 0;
            string s = (text ?? "").Trim()
                .Replace("½", " 1/2").Replace("¼", " 1/4").Replace("¾", " 3/4").Trim();
            if (s.Length == 0) return false;

            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.CurrentCulture, out value)) return true;

            string[] parts = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            decimal whole = 0;
            string fraction = parts[^1];
            if (parts.Length == 2)
            {
                if (!decimal.TryParse(parts[0], NumberStyles.Number, CultureInfo.CurrentCulture, out whole)) return false;
            }
            else if (parts.Length != 1) return false;

            string[] nd = fraction.Split('/');
            if (nd.Length != 2 ||
                !decimal.TryParse(nd[0], NumberStyles.Number, CultureInfo.CurrentCulture, out decimal num) ||
                !decimal.TryParse(nd[1], NumberStyles.Number, CultureInfo.CurrentCulture, out decimal den) ||
                den == 0)
                return false;

            value = whole + num / den;
            return true;
        }

        protected override void UpdateEditText()
        {
            Text = Format(Value);
        }

        protected override void ValidateEditText()
        {
            if (TryParse(Text, out decimal typed))
                Value = Math.Clamp(Math.Round(typed, 2), Minimum, Maximum);
            UserEdit = false;
            UpdateEditText();
        }

        protected override void OnTextBoxKeyPress(object? source, KeyPressEventArgs e)
        {
            // NumericUpDown only lets digits through; also allow the characters of a fraction.
            if (e.KeyChar is '/' or ' ' or '½' or '¼' or '¾') return;
            base.OnTextBoxKeyPress(source, e);
        }
    }
}
