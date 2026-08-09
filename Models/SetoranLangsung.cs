namespace EcoWarga.Models
{
    public class SetoranLangsung : LayananSampah
    {
        public SetoranLangsung(string idTransaksi, Nasabah nasabah, JenisSampah jenisSampah, double berat)
            : base(idTransaksi, nasabah, jenisSampah, berat)
        {
        }

        public override double HitungInsentif()
        {
            return Berat * HargaDasarPerKg;
        }

        public override string GetTipeLayanan() => "Setoran Langsung";
    }
}
