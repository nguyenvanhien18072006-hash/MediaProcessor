using System;

namespace MediaProcessor
{
    class Program
    {
        static string[] tenFile = new string[10];
        static string[] dinhDang = new string[10];
        static double[] dungLuong = new double[10];
        static int soFile = 0;

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("=== HE THONG QUAN LY FILE MEDIA ===");
                Console.WriteLine("1. Them file vao hang doi");
                Console.WriteLine("2. Xem danh sach file");
                Console.WriteLine("3. Xu ly file (Nen + Chuyen doi)");
                Console.WriteLine("4. Thoat");

                Console.Write("\nChon chuc nang (1-4): ");
                string luaChon = Console.ReadLine();

                switch (luaChon)
                {
                    case "1":
                        ThemFile();
                        break;

                    case "2":
                        HienThiFile();
                        break;

                    case "3":
                        XuLyFile();
                        break;

                    case "4":
                        Console.WriteLine("Thoat chuong trinh...");
                        return;

                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        Pause();
                        break;
                }
            }
        }

        // THEM FILE
        static void ThemFile()
        {
            if (soFile >= 10)
            {
                Console.WriteLine("Bo nho day!");
                Pause();
                return;
            }

            Console.Write("Nhap ten file: ");
            string ten = Console.ReadLine();

            Console.Write("Nhap dinh dang (.mp4, .mp3...): ");
            string ext = Console.ReadLine();

            if (!KiemTraDinhDang(ext))
            {
                Console.WriteLine("Dinh dang khong hop le!");
                Pause();
                return;
            }

            Console.Write("Nhap dung luong (MB): ");
            double size = double.Parse(Console.ReadLine());

            tenFile[soFile] = ten;
            dinhDang[soFile] = ext;
            dungLuong[soFile] = size;

            soFile++;

            Console.WriteLine("Them file thanh cong!");
            Pause();
        }

        // HIEN THI FILE 
        static void HienThiFile()
        {
            if (soFile == 0)
            {
                Console.WriteLine("Chua co file nao!");
                Pause();
                return;
            }

            Console.WriteLine("\nDANH SACH FILE:");

            for (int i = 0; i < soFile; i++)
            {
                Console.WriteLine($"{i + 1}. {tenFile[i]}{dinhDang[i]} - {dungLuong[i]}MB");
            }

            Pause();
        }

        // XU LY FILE
        static void XuLyFile()
        {
            if (soFile == 0)
            {
                Console.WriteLine("Khong co file de xu ly!");
                Pause();
                return;
            }

            Console.WriteLine("\nDANG XU LY FILE...\n");

            for (int i = 0; i < soFile; i++)
            {
                Console.WriteLine($"Dang xu ly: {tenFile[i]}{dinhDang[i]}");

                double dungLuongMoi = NenFile(dungLuong[i]);

                Console.WriteLine("- Convert xong");
                Console.WriteLine($"- Compress: {dungLuong[i]}MB -> {dungLuongMoi:F2}MB\n");
            }

            Console.WriteLine("HOAN TAT!");
            Pause();
        }

        // KIEM TRA DINH DANG 
        static bool KiemTraDinhDang(string ext)
        {
            string[] hopLe = { ".mp4", ".avi", ".mp3", ".wav" };

            for (int i = 0; i < hopLe.Length; i++)
            {
                if (ext == hopLe[i])
                    return true;
            }

            return false;
        }

        //NEN FILE
        static double NenFile(double sizeHienTai)
        {
            Random rd = new Random();
            double phanTram = rd.Next(10, 41); // 10% - 40%

            return sizeHienTai - (sizeHienTai * phanTram / 100);
        }

        // PAUSE
        static void Pause()
        {
            Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
            Console.ReadKey();
        }
    }
}//