using System;

namespace EcoWarga.Models
{
    public class Nasabah
    {
        private string _idNasabah = string.Empty;
        private string _nama = string.Empty;
        private string _alamat = string.Empty;

        public string IdNasabah
        {
            get => _idNasabah;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ID nasabah tidak boleh kosong.");
                _idNasabah = value.Trim();
            }
        }

        public string Nama
        {
            get => _nama;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama nasabah tidak boleh kosong.");
                _nama = value.Trim();
            }
        }

        public string Alamat
        {
            get => _alamat;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Alamat nasabah tidak boleh kosong.");
                _alamat = value.Trim();
            }
        }

        public int TotalPoin { get; set; }

        public Nasabah(string idNasabah, string nama, string alamat)
        {
            IdNasabah = idNasabah;
            Nama = nama;
            Alamat = alamat;
            TotalPoin = 0;
        }

        public override string ToString()
        {
            return $"{IdNasabah,-8} | {Nama,-20} | {Alamat,-25} | Total Poin: {TotalPoin}";
        }
    }
}
