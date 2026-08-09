using System.Collections.Generic;
using EcoWarga.Models;

namespace EcoWarga.Interfaces
{
    public interface ILaporan
    {
        void CetakLaporanRingkas(List<LayananSampah> daftarLayanan);
    }
}
