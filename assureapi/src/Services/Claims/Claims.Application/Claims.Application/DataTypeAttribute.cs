namespace Claims.Application
{
    using System;
    using System.ComponentModel.DataAnnotations;

    [AttributeUsage(AttributeTargets.Property, Inherited = false)]
    public class DataTypeAttribute : ValidationAttribute
    {
        public readonly DataType DataType;

        public DataTypeAttribute(DataType dataType)
        {
            DataType = dataType;
        }

        public override bool IsValid(object value)
        {
            if (string.IsNullOrEmpty(value?.ToString()))
            {
                return true;
            }

            if (DataType.Equals(DataType.Date) && !DateTime.TryParseExact(value.ToString(), "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime _))
            {
                return false;
            }

            if (DataType.Equals(DataType.DateTime) && !DateTime.TryParseExact(value.ToString(), "yyyyMMddHHmmss", null, System.Globalization.DateTimeStyles.None, out DateTime _))
            {
                return false;
            }

            return true;
        }
    }
}