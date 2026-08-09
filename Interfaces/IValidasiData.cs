using EcoWarga.Models;

namespace EcoWarga.Interfaces
{
    public interface IValidasiData
    {
        bool ValidasiBerat(double berat, out string pesanKesalahan);

        bool ValidasiNasabah(string idNasabah, string nama, string alamat, out string pesanKesalahan);

        bool ValidasiIdTransaksiUnik(string idTransaksi);
    }
}
