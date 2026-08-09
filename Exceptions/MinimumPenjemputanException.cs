using System;

namespace EcoWarga.Exceptions
{
    public class MinimumPenjemputanException : Exception
    {
        public MinimumPenjemputanException() : base("Berat tidak memenuhi minimum penjemputan rumah.")
        {
        }

        public MinimumPenjemputanException(string message) : base(message)
        {
        }

        public MinimumPenjemputanException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
