namespace Csorth.src.CsorthExceptions
{
    internal class CsorthBufferException : ApplicationException
    {
        public CsorthBufferException() { }

        public CsorthBufferException(string message)
            : base(message) { }

        public CsorthBufferException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
