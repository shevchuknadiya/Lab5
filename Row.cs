// Row.cs
using System;

namespace Laba5
{
    /// <summary>
    /// Базовий клас "Рядок"
    /// </summary>
    public class Row
    {
        protected string value;

        public Row()
        {
            value = string.Empty;
        }

        public Row(string value)
        {
            this.value = value ?? string.Empty;
        }

        /// <summary>
        /// Віртуальна функція обчислення довжини рядка
        /// </summary>
        public virtual int GetLength()
        {
            return value.Length;
        }

        /// <summary>
        /// Віртуальна функція зменшення рядка (видалення останнього символу)
        /// </summary>
        public virtual void Reduce()
        {
            if (value.Length > 0)
            {
                value = value.Substring(0, value.Length - 1);
            }
        }

        /// <summary>
        /// Повернення значення рядка
        /// </summary>
        public string GetValue() => value;

        public override string ToString()
        {
            return $"Рядок: \"{value}\", довжина = {GetLength()}";
        }
    }
}
