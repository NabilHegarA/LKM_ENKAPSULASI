using System;

class Mahasiswa
{
    private string nama;
    private int umur;

    public string Nama
    {
        get { return nama; }
        set { nama = value; }
    }

    public int Umur
    {
        get { return umur; }
        set
        {
            umur = value; 

            if (value < 17 || value > 30)
            {
                Console.WriteLine("[Peringatan!] \n Umur harus berada di antara 17 sampai 30 tahun!");
            }
        }
    }

    public void TampilkanInfo()
    {
        Console.WriteLine("Nama Mahasiswa: " + Nama);
        Console.WriteLine("Umur Mahasiswa: " + Umur);
    }
}

//---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

class AkunBank
{
    private string _nomorAkun;
    private double _saldo;

    public AkunBank(string nomorAkun, double saldoAwal)
    {
        if (nomorAkun.Length == 6 && long.TryParse(nomorAkun, out _))
        {
            _nomorAkun = nomorAkun;
        }
        else
        {
            Console.WriteLine("Nomor akun harus 6 digit angka!");
            _nomorAkun = "000000";
        }

        if (saldoAwal >= 0)
        {
            _saldo = saldoAwal;
        }
        else
        {
            Console.WriteLine("Saldo awal tidak boleh negatif!");
            _saldo = 0;
        }
    }

    public string NomorAkun
    {
        get { return _nomorAkun; }
    }

    public double Saldo
    {
        get { return _saldo; }
    }

    public void Deposit(double jumlah)
    {
        if (jumlah > 0)
        {
            _saldo += jumlah;
            Console.WriteLine("Berhasil deposit Rp" + jumlah);
        }
        else
        {
            Console.WriteLine("Jumlah deposit harus lebih dari 0!");
        }
    }

    public void Withdraw(double jumlah)
    {
        if (jumlah > 0 && _saldo - jumlah >= 0)
        {
            _saldo -= jumlah;
            Console.WriteLine("Berhasil tarik Rp" + jumlah);
        }
        else
        {
            Console.WriteLine("Saldo tidak cukup atau jumlah tidak valid!");
        }
    }

    public void TampilkanInfo()
    {
        Console.WriteLine("Nomor Akun: " + NomorAkun);
        Console.WriteLine("Saldo: Rp" + Saldo);
    }
}

//---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

class Buku
{
    private string _judul;
    private double _harga;

    public string Judul
    {
        get { return _judul; }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                _judul = value;
            }
            else
            {
                Console.WriteLine("Judul buku tidak boleh kosong!");
            }
        }
    }

    public double Harga
    {
        get { return _harga; }
        set
        {
            if (value >= 0)
            {
                _harga = value;
            }
            else
            {
                Console.WriteLine("Harga buku tidak boleh kurang dari 0!");
            }
        }
    }
}

//---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

class Motor
{
    private string _merk = "Tidak diketahui";
    private int _cc = 0;
    private string _platNomor = "XXXXXXX";

    public Motor(string merk, int cc, string platNomor)
    {
        Merk = merk;
        CC = cc;
        PlatNomor = platNomor;
    }

    public string Merk
    {
        get { return _merk; }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                _merk = value;
            }
            else
            {
                Console.WriteLine("Merk motor tidak boleh kosong!");
            }
        }
    }

    public int CC
    {
        get { return _cc; }
        set
        {
            if (value >= 100 && value <= 2500)
            {
                _cc = value;
            }
            else
            {
                Console.WriteLine("CC motor harus antara 100 sampai 2500!");
            }
        }
    }

    public string PlatNomor
    {
        get { return _platNomor; }
        set
        {
            bool valid = true;

            if (value.Length < 5 || value.Length > 10)
            {
                valid = false;
            }
            else
            {
                foreach (char c in value)
                {
                    if (!char.IsLetterOrDigit(c) && c != ' ')
                    {
                        valid = false;
                        break;
                    }
                }
            }

            if (valid)
            {
                _platNomor = value;
            }
            else
            {
                Console.WriteLine("Plat nomor harus 5–10 karakter dan tidak boleh mengandung simbol khusus!");
            }
        }
    }
}


//---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

class Tiket
{
    private double HargaDasar;
    private int Jumlah;

    public double TotalHarga
    {
        get
        {
            double total = HargaDasar * Jumlah;

            if (Jumlah > 5)
            {
                total = total - (total * 0.10);
            }

            return total;
        }
    }

    public void Pesan(double harga, int jumlah)
    {
        HargaDasar = harga;

        if (jumlah < 0)
        {
            Console.WriteLine("Jumlah tiket tidak boleh negatif!");
            Jumlah = 0;
        }
        else
        {
            Jumlah = jumlah;
        }
    }

    public void TampilkanInfo(bool diskon)
    {
        Console.WriteLine("Harga Dasar : Rp" + HargaDasar);
        Console.WriteLine("Jumlah Tiket : " + Jumlah);

        if (diskon && Jumlah > 5)
        {
            Console.WriteLine("Diskon : 10%");
            Console.WriteLine("Harga per tiket : Rp" + HargaDasar);
        }

        Console.WriteLine("Total Harga : Rp" + TotalHarga);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("NO. 2\n");
        Mahasiswa mhs1 = new Mahasiswa();
        mhs1.Nama = "Nabil";
        mhs1.Umur = 19;
        mhs1.TampilkanInfo();
        Console.WriteLine();

        Mahasiswa mhs2 = new Mahasiswa();
        mhs2.Nama = "Hegar";
        mhs2.Umur = 2;
        mhs2.TampilkanInfo();
        Console.WriteLine();

        Console.WriteLine("\nNO. 3\n");

        // ===== DATA AKUN 1 (Transaksi Berhasil) =====
        Console.WriteLine("=== DATA AKUN 1 ===");
        AkunBank akun1 = new AkunBank("123456", 10000);
        akun1.TampilkanInfo();
        Console.WriteLine("-----------------------------");
        Console.WriteLine("Melakukan transaksi...");
        Console.WriteLine("Deposit : Rp10000");
        akun1.Deposit(10000);
        Console.WriteLine("Withdraw : Rp15000");
        akun1.Withdraw(15000);
        Console.WriteLine("-----------------------------");
        Console.WriteLine("Saldo: Rp" + akun1.Saldo);

        // ===== DATA AKUN 1 (Withdraw Gagal) =====
        Console.WriteLine("\n=== DATA AKUN 1 ===");
        akun1.TampilkanInfo();
        Console.WriteLine("-----------------------------");
        Console.WriteLine("Melakukan transaksi...");
        Console.WriteLine("Withdraw : Rp10000");
        akun1.Withdraw(10000);
        Console.WriteLine("-----------------------------");
        Console.WriteLine("Saldo: Rp" + akun1.Saldo);

        // ===== DATA AKUN 2 (Data Tidak Valid) =====
        Console.WriteLine("\n=== DATA AKUN 2 ===");
        AkunBank akun2 = new AkunBank("12AB", -5000);
        Console.WriteLine("-----------------------------");
        akun2.TampilkanInfo();

        Console.WriteLine("\nNO. 4\n");

        Buku buku1 = new Buku();
        Console.WriteLine("DATA BUKU 1");
        buku1.Judul = "Bumi";
        buku1.Harga = 125000;
        Console.WriteLine("Judul : " + buku1.Judul);
        Console.WriteLine("Harga : Rp" + buku1.Harga);

        Console.WriteLine();

        Buku buku2 = new Buku();

        Console.WriteLine("DATA BUKU 2");
        buku2.Judul = "";
        buku2.Harga = -1000;
        Console.WriteLine("Judul : " + buku2.Judul);
        Console.WriteLine("Harga : Rp" + buku2.Harga);

        Console.WriteLine("\nNO. 5\n");

        Console.WriteLine("DATA MOTOR 1");
        Motor motor1 = new Motor("Honda", 150, "B1234CD");
        Console.WriteLine("Merk       : " + motor1.Merk);
        Console.WriteLine("CC         : " + motor1.CC);
        Console.WriteLine("Plat Nomor : " + motor1.PlatNomor);

        Console.WriteLine();

        Console.WriteLine("DATA MOTOR 2");
        Motor motor2 = new Motor("", 50, "B@12!");
        Console.WriteLine("Merk       : " + motor2.Merk);
        Console.WriteLine("CC         : " + motor2.CC);
        Console.WriteLine("Plat Nomor : " + motor2.PlatNomor);

        Console.WriteLine("\nNO. 6\n");

        Console.WriteLine("PESANAN 1");
        Tiket t1 = new Tiket();
        t1.Pesan(50000, 3);
        t1.TampilkanInfo(false);

        Console.WriteLine("\n");

        Console.WriteLine("PESANAN 2");
        Tiket t2 = new Tiket();
        t2.Pesan(50000, 7);
        t2.TampilkanInfo(true);

        Console.WriteLine("\n");

        Console.WriteLine("PESANAN 3");
        Tiket t3 = new Tiket();
        t3.Pesan(50000, -2);
        t3.TampilkanInfo(false);
    }
}