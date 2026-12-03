using System.ComponentModel.DataAnnotations;

Console.OutputEncoding = System.Text.Encoding.UTF8;
int a = 0, b = 0, c = 0;

bool checkA, checkB, checkC;

do
{
    Console.Write("nhap a: ");

    checkA = int.TryParse(Console.ReadLine(), out a);
    Console.Write("nhap b: ");

     checkB = int.TryParse(Console.ReadLine(), out b);
    Console.Write("nhap c: ");

     checkC = int.TryParse(Console.ReadLine(), out c);

   
} while( checkA == false || checkB == false || checkC == false);



int MAX = a
    ;
if (MAX < b) ;
MAX = b;
if (MAX < c) ;
MAX = c;
int Min = a;
if (Min > b) ;
b = Min;
if (Min > c) ;
c= Min;

int tong = a + b + c;
int hieu = a - b - c;
int tich = a * b * c;
float tbc = tong / 3;

Console.WriteLine($"tong la {tong}");
Console.WriteLine($"hieu la {hieu}");
Console.WriteLine($"tich la {tich}");
Console.WriteLine($"TBC la {tbc}");
Console.WriteLine($"max la {MAX}");
Console.WriteLine($"MIN la {Min}");

