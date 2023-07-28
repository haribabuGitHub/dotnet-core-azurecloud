namespace Claims.Infrastructure
{
    public enum BusinessAdaptorErrorType : byte
    {
        SystemError = 1,
        Error = 2,
        Warning = 3,
        Message = 4,
        PopupMessage = 5,
        IgnoreErrorMessage = 6,
        RecordNotFound = 7
    }
}