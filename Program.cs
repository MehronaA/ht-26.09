using System.ComponentModel;
using System.Runtime.CompilerServices;
using home26;
//Task1
/*var numbers = new List<int> { 7, 2, 10, 4 };
var sorted = numbers.OrderBy(n => n).ToList();
int count = sorted.Count;
if (count % 2 == 0) Console.WriteLine(sorted[count / 2]);
else Console.WriteLine(sorted[(count / 2) - 1]);*/

//Task2
/*var list1 = new List<int> { 1, 2, 3, 4, 5 };
var list2 = new List<int> { 3, 4, 5, 6, 7 };
var list3 = new List<int> { 5, 6, 7, 8, 9 };

var join = list1.Union(list2).Union(list3).ToList();

Console.WriteLine(string.Join(", ", join));*/

//Task3
/*var a = new List<int> { 10, 9, 2, 5, 3, 7, 101, 18 };

var */

//Task4

/*var items = new List<string>
{
    "apple", "banana", "apple", "orange", "banana", "apple", "kiwi", "banana"
};
int n = 3;
var topN = items
    .GroupBy(x => x)                          
    .Select(g => new { Value = g.Key, Count = g.Count() })
    .OrderByDescending(x => x.Count)          
    .ThenBy(x => x.Value)                     
    .Take(n)                                 
    .ToList();

foreach (var x in topN)
{
    Console.WriteLine($"{x.Value}: {x.Count}");
}*/

//Task5


/*var books = new List<Book>
{
    new Book { Title = "Book A", Author = "Author 1" },
    new Book { Title = "Book B", Author = "Author 2" },
    new Book { Title = "Book A", Author = "Author 1" },
    new Book { Title = "Book C", Author = "Author 3" },
    new Book { Title = "Book B", Author = "Author 2" }
};

var uniqueBooks = books
    .DistinctBy(b => new { b.Title, b.Author })
    .ToList();
foreach (var b in uniqueBooks)
{
    Console.WriteLine($"{b.Title} - {b.Author}");
}*/

//Task6

/*var numbers = new List<int> { 1, 5, 8, 12, 20, 25, 30 };
Console.Write("Enter min value: ");
int min = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter max value: ");

int max = Convert.ToInt32(Console.ReadLine());

var renge = numbers
    .Where(n => n >= min && n <= max)   
    .ToList();

Console.WriteLine(string.Join(", ", renge));*/


//Task7
/*var students = new List<Student>
{
    new Student { Name = "Alice", Age = 20 },
    new Student { Name = "Bob", Age = 25 },
    new Student { Name = "Charlie", Age = 18 },
    new Student { Name = "Diana", Age = 22 },
    new Student { Name = "Ethan", Age = 19 }
};

Console.Write("Enter the age: ");
int age= Convert.ToInt32(Console.ReadLine());

var older = students
    .Where(s => s.Age > age)
    .ToList();

var youngerOrEqual = students
    .Where(s => s.Age <= age)
    .ToList();

Console.WriteLine("Older:");
foreach (var s in older) 
{
    Console.WriteLine($"{s.Name} - {s.Age}");
}

Console.WriteLine("Young or equal: ");
foreach (var s in youngerOrEqual)
{
    Console.WriteLine($"{s.Name} - {s.Age}");
}*/

//Task8

/*var numbers = new List<int> { 1, 2, 2, 3, 4, 4, 4, 5, 6, 6, 7 };
Console.Write("Enter number: ");
int n =Convert.ToInt32(Console.ReadLine());

var result = numbers
    .GroupBy(n => n)                
    .Where(g => g.Count() == n)     
    .Select(g => g.Key)            
    .ToList();

Console.WriteLine(string.Join(", ", result));*/

//Task9

/*var words = new List<string> { "apple", "strawberry", "kiwi", "banana", "grapefruit" };

var longestWord = words.OrderByDescending(w => w.Length).FirstOrDefault();                       

Console.WriteLine(longestWord);*/

//Task10
var numbers = new List<int> { 123, 56, 99, 502, 77 };

int result = numbers
    .OrderByDescending(n => DigitSum(n))
    .First();

Console.WriteLine( result);


int DigitSum(int number)
{
    int sum = 0;
    for (int i= number; i > 0; i /= 10) 
    {
        sum += i % 10;          
    }
    return sum;
}




