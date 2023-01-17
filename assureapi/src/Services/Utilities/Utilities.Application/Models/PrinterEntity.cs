namespace Utilities.Application.Models
{
    public class PrinterEntity
    {
        public PrinterEntity(float size, string columnValue, bool isContinueLine = true, bool isBold = false, float fontSize = 7)
        {
            Size = size;
            ColumnValue = columnValue;
            IsContinueLine = isContinueLine;
            IsBold = isBold;
            FontSize = fontSize;
        }

        /// <summary>
        /// Gets or sets size of the cell.
        /// </summary>
        public float Size { get; set; }

        /// <summary>
        /// Gets or sets column value.
        /// </summary>
        public string ColumnValue { get; set; }

        /// <summary>
        /// Gets or sets continue line.
        /// </summary>
        public bool IsContinueLine { get; set; }

        /// <summary>
        /// Gets or sets font type .
        /// </summary>
        public bool IsBold { get; set; }

        /// <summary>
        /// Gets or sets font size.
        /// </summary>
        public float FontSize { get; set; }
    }
}