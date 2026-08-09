using EcoWarga.Exceptions;

namespace EcoWarga.Models
{
    public class PenjemputanRumah : LayananSampah
    {
        public const double BeratMinimumKg = 2.0;
        public const double BiayaLayanan = 5000;

        public PenjemputanRumah(string idTransaksi, Nasabah nasabah, JenisSampah jenisSampah, double berat)
            : base(idTransaksi, nasabah, jenisSampah, berat)
        {
            if (berat < BeratMinimumKg)
            {
                throw new MinimumPenjemputanException(
                    $"Penjemputan rumah membutuhkan berat minimum {BeratMinimumKg} kg. " +
                    $"Berat yang diajukan: {berat} kg.");
            }
        }

        public override double HitungInsentif()
        {
            double bruto = Berat * HargaDasarPerKg;
            double bersih = bruto - BiayaLayanan;
            return bersih > 0 ? bersih : 0;
        }

        public override string GetTipeLayanan() => "Penjemputan Rumah";
    }
}
