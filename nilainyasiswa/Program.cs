int nilai;
string nama;

Console.WriteLine("Aplikasi Nilai Siswa");
Console.Write("Nama Siswa");

Console.Write("Nilai");
nilai = int.Parse(Console.ReadLine());

if (nilai >= 75)
{
    Console.WriteLine("Selamat Kamu Lulus");
}
else
{
    Console.WriteLine("Maaf Kamu Belum Lulus");
}