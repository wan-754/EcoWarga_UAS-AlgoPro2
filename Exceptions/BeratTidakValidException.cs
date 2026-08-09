using System;

namespace EcoWarga.Exceptions
{
    public class BeratTidakValidException : Exception
    {
        public BeratTidakValidException() : base("Berat sampah tidak valid.")
        {
        }

        public BeratTidakValidException(string message) : base(message)
        {
        }

        public BeratTidakValidException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
