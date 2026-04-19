// Digit.cs
using System;

namespace Laba5
{
    /// <summary>
    /// Похідний клас "Цифра"
    /// </summary>
    public class Digit : Row
    {
        public Digit(char digit) : base(digit.ToString())
        {
            if (!char.IsDigit(digit))
                throw new ArgumentException("Значення має бути цифрою від 0 до 9");
        }

        public Digit(string digitStr) : base(digitStr)
        {
            if (digitStr.Length != 1 || !char.IsDigit(digitStr[0]))
                throw new ArgumentException("Значення має бути однією цифрою від 0 до 9");
        }

        public override int GetLength() => 1;

        public override void Reduce()
        {
            value = string.Empty;
        }

        public override string ToString()
        {
            return $"Цифра: '{value}', довжина = {GetLength()}";
        }
    }
}