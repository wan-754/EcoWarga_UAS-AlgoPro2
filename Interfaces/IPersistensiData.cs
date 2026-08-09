using System.Collections.Generic;
using EcoWarga.Models;

namespace EcoWarga.Interfaces
{
    public interface IPersistensiData
    {
        void SimpanData(List<LayananSampah> daftarLayanan, string pathFile);

        List<string> BacaData(string pathFile);
    }
}
