// Symbol.cs
using System;

namespace Laba5
{
    /// <summary>
    /// Похідний клас "Символ"
    /// </summary>
    public class Symbol : Row
    {
        public Symbol(string symbol) : base(symbol)
        {
            if (symbol.Length > 1)
                value = symbol.Substring(0, 1);
        }

        public override int GetLength() => 1;

        public override void Reduce()
        {
            value = string.Empty;
        }

        /// <summary>
        /// Видалення символу, який стоїть на непарному місці
        /// </summary>
        public void RemoveOddPositionSymbol()
        {
            Console.WriteLine("Операція видалення символу на непарному місці для класу Symbol не застосовується.");
        }

        public override string ToString()
        {
            return $"Символ: '{value}', довжина = {GetLength()}";
        }
    }
}