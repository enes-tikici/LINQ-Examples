
  Random random = new Random();
//listemizin içerisinde 10 adet rastgele sayı olacak
List<int> numbers = new List<int>();


for (int i=0; i<10; i++) 
{
    // -100 ile 100 arasında rastgele bir sayı üret
    int randomNumber = random.Next(-100, 100);
    // üretilen sayıyı listeye ekle
    numbers.Add(randomNumber);
}

//koşulumuza göre filtreleme işlemi
var evenNumbers = numbers.Where(numbers => numbers % 2 == 0);
// filtrelenmiş sayıları ekrana yazdırma
foreach (var number in evenNumbers)
{
    Console.WriteLine(number);
}

Console.WriteLine("-------------------------------");
// Tek sayıları filtreleme
var oddNumbers = numbers.Where(number => number % 2 == 1);
// Tek sayıları ekrana yazdırma
foreach (var number in oddNumbers)
{
       Console.WriteLine(number);
}

Console.WriteLine("-------------------------------");
// Pozitif sayıları filtreleme
var positiveNumbers = numbers.Where(number => number > 0);
// Pozitif sayıları ekrana yazdırma
foreach (var number in positiveNumbers)
{
    Console.WriteLine(number);
}

Console.WriteLine("-------------------------------");
// Negatif sayıları filtreleme
var negativeNumbers = numbers.Where(number => number < 0);
// Negatif sayıları ekrana yazdırma
foreach (var number in negativeNumbers)
{
    Console.WriteLine(number);
}

Console.WriteLine("-------------------------------");

// 15'tan büyük, 22 den küçük sayıları filtreleme
var filtiredNumbers = numbers.Where(number => number > 15 && number < 22);

// Filtrelenmiş sayıları ekrana yazdırma
foreach (var number in filtiredNumbers)
{
    Console.WriteLine(number);
}

Console.WriteLine("-------------------------------");

//listedeki sayıların karesini alma
var squaredNumbers = numbers.Select(number => number * number);

// Kare alınmış sayıları ekrana yazdırma
foreach (var number in squaredNumbers)
{
    Console.WriteLine(number);
}