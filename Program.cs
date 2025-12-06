// Task 1: Expression Bodied Members
Console.WriteLine("=== Task 1: Expression Bodied Members ===\n");

Rectangle rect = new Rectangle();
rect.Length = 10;
rect.Breadth = 5;

Console.WriteLine(rect.ShowDetails());
Console.WriteLine("Area: " + rect.GetArea());
Console.WriteLine("Perimeter: " + rect.GetPerimeter());

// Task 2: Custom Delegate
Console.WriteLine("=== Task 2: Custom Delegate ===\n");

Calculate calc = DelegateOperations.Add;
Console.WriteLine("Add(10, 5) = " + calc(10, 5));

calc = DelegateOperations.Subtract;
Console.WriteLine("Subtract(10, 5) = " + calc(10, 5));

Console.WriteLine();
DiscountStrategy discount = DelegateOperations.FestivalDiscount;
Console.WriteLine("Festival Discount: $" + discount(1000));

discount = DelegateOperations.SeasonalDiscount;
Console.WriteLine("Seasonal Discount: $" + discount(1000));

// Task 2.1 & 2.2
Console.WriteLine("\n=== Task 2.1 & 2.2 ===");
Console.WriteLine("Festival: $" + DelegateOperations.CalculateFinalPrice(1000, DelegateOperations.FestivalDiscount));
Console.WriteLine("Seasonal: $" + DelegateOperations.CalculateFinalPrice(1000, DelegateOperations.SeasonalDiscount));

// Task 2.3: Lambda
Console.WriteLine("\n=== Task 2.3: Lambda (30% off) ===");
Console.WriteLine("30% Discount: $" + DelegateOperations.CalculateFinalPrice(1000, p => p * 0.70));

// Task 3: Built-in Delegate
Console.WriteLine("\n=== Task 3: Built-in Delegate ===");
int[] numbers = { 1, 5, 8, 12, 15, 20, 7, 11, 3 };

Console.WriteLine("Even Numbers:");
Task3.ProcessNumbers(numbers, n => n % 2 == 0);

Console.WriteLine("\nNumbers > 10:");
Task3.ProcessNumbers(numbers, n => n > 10);

// Task 4: LINQ
Console.WriteLine("\n=== Task 4: LINQ ===");

// 1. Select
List<int> nums = new List<int> { 1, 2, 3, 4, 5 };
var squared = nums.Select(n => n * n).ToList();
Console.WriteLine("\nSquared: " + string.Join(", ", squared));

// 2. Where
List<Book> books = new List<Book>
{
    new Book { Title = "C# Programming", Price = 800 },
    new Book { Title = "Advanced .NET", Price = 1200 },
    new Book { Title = "LINQ Mastery", Price = 1500 },
    new Book { Title = "Basics of C#", Price = 600 }
};

var premium = books.Where(b => b.Price > 1000).ToList();
Console.WriteLine("\nPremium Books:");
foreach (var b in premium)
    Console.WriteLine("  " + b.Title + " - Rs." + b.Price);

// 3. OrderBy
List<Student> students = new List<Student>
{
    new Student { Name = "Sita" },
    new Student { Name = "Ram" },
    new Student { Name = "Hari" },
    new Student { Name = "Gita" },
    new Student { Name = "Krishna" },
    new Student { Name = "Binod" },
    new Student { Name = "Anita" },
    new Student { Name = "Rajesh" },
    new Student { Name = "Deepak" },
    new Student { Name = "Mina" }
};

var sorted = students.OrderBy(s => s.Name).ToList();
Console.WriteLine("\nSorted Students:");
foreach (var s in sorted)
    Console.WriteLine("  " + s.Name);

// Task 5: LINQ Continued
Console.WriteLine("\n=== Task 5: LINQ Continued ===");

// 1. Aggregation
Console.WriteLine("\n1. Aggregation Operator");
List<CashierSales> sales = new List<CashierSales>
{
    new CashierSales { CashierNumber = 1, Sales = 5000 },
    new CashierSales { CashierNumber = 2, Sales = 7500 },
    new CashierSales { CashierNumber = 3, Sales = 3200 },
    new CashierSales { CashierNumber = 4, Sales = 9800 },
    new CashierSales { CashierNumber = 5, Sales = 4500 }
};

int totalCashiers = sales.Count();
double totalSales = sales.Sum(s => s.Sales);
double highestSales = sales.Max(s => s.Sales);
double lowestSales = sales.Min(s => s.Sales);
double avgSales = sales.Average(s => s.Sales);

Console.WriteLine("Total Cashiers: " + totalCashiers);
Console.WriteLine("Total Sales: Rs." + totalSales);
Console.WriteLine("Highest Sales: Rs." + highestSales);
Console.WriteLine("Lowest Sales: Rs." + lowestSales);
Console.WriteLine("Average Sales: Rs." + avgSales);

// 2. Quantifier Operators
Console.WriteLine("\n2. Quantifier Operators (Any/All)");
List<Applicant> applicants = new List<Applicant>
{
    new Applicant { Name = "Ramesh", Age = 17 },
    new Applicant { Name = "Sita", Age = 22 },
    new Applicant { Name = "Hari", Age = 19 },
    new Applicant { Name = "Gita", Age = 16 },
    new Applicant { Name = "Krishna", Age = 20 }
};

bool anyUnder18 = applicants.Any(a => a.Age < 18);
bool allAbove16 = applicants.All(a => a.Age > 16);

Console.WriteLine("Any applicant under 18? " + anyUnder18);
Console.WriteLine("All applicants above 16? " + allAbove16);

// 3. Element Operators
Console.WriteLine("\n3. Element Operators (First, Last, FirstOrDefault)");
List<Music> songs = new List<Music>
{
    new Music { Title = "Song A", DurationInSeconds = 180 },
    new Music { Title = "Song B", DurationInSeconds = 240 },
    new Music { Title = "Song C", DurationInSeconds = 300 },
    new Music { Title = "Song D", DurationInSeconds = 150 },
    new Music { Title = "Song E", DurationInSeconds = 420 }
};

var firstSong = songs.First();
var lastSong = songs.Last();
Console.WriteLine("First Song: " + firstSong.Title + " (" + firstSong.DurationInSeconds + "s)");
Console.WriteLine("Last Song: " + lastSong.Title + " (" + lastSong.DurationInSeconds + "s)");

var firstLongSong = songs.First(s => s.DurationInSeconds > 240);
Console.WriteLine("First song above 4 minutes: " + firstLongSong.Title + " (" + firstLongSong.DurationInSeconds + "s)");

var safeSong = songs.FirstOrDefault(s => s.DurationInSeconds > 600);
if (safeSong != null)
    Console.WriteLine("First song > 10 minutes: " + safeSong.Title);
else
    Console.WriteLine("No song longer than 10 minutes found");

// Task 6: LINQ Continued
Console.WriteLine("\n=== Task 6: LINQ Continued ===");

List<TourBooking> bookings = new List<TourBooking>
{
    new TourBooking { CustomerName = "Ram", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
    new TourBooking { CustomerName = "Sita", Destination = "Thailand", Price = 45000, DurationInDay = 7, IsInternational = true },
    new TourBooking { CustomerName = "Hari", Destination = "Lumbini", Price = 6000, DurationInDay = 2, IsInternational = false },
    new TourBooking { CustomerName = "Gita", Destination = "India", Price = 25000, DurationInDay = 5, IsInternational = true },
    new TourBooking { CustomerName = "Krishna", Destination = "Mustang", Price = 15000, DurationInDay = 6, IsInternational = false },
    new TourBooking { CustomerName = "Binod", Destination = "Dubai", Price = 80000, DurationInDay = 4, IsInternational = true },
    new TourBooking { CustomerName = "Anita", Destination = "Chitwan", Price = 9000, DurationInDay = 3, IsInternational = false }
};

Console.WriteLine("\nAll Tour Bookings:");
foreach (var b in bookings)
{
    Console.WriteLine($"  {b.CustomerName} - {b.Destination} (Rs.{b.Price}, {b.DurationInDay} days)");
}

// Filter 1: Tours above Rs. 10,000
Console.WriteLine("\nFilter 1: Tours above Rs. 10,000");
var expensiveTours = bookings.Where(b => b.Price > 10000).ToList();
foreach (var t in expensiveTours)
{
    Console.WriteLine($"  {t.CustomerName} - {t.Destination} - Rs.{t.Price}");
}

// Filter 2: Tour duration more than 4 days
Console.WriteLine("\nFilter 2: Tour duration more than 4 days");
var longTours = bookings.Where(b => b.DurationInDay > 4).ToList();
foreach (var t in longTours)
{
    Console.WriteLine($"  {t.CustomerName} - {t.Destination} - {t.DurationInDay} days");
}

// Transform: Project filtered list
Console.WriteLine("\nTransform (Project) filtered list:");
List<TourReport> reportList = new List<TourReport>();

foreach (var b in bookings)
{
    if (b.Price > 10000 && b.DurationInDay > 4)
    {
        TourReport report = new TourReport();
        report.CustomName = b.CustomerName;
        report.Destination = b.Destination;
        report.Price = b.Price;
        
        if (b.IsInternational)
            report.Category = "International";
        else
            report.Category = "Domestic";
        
        reportList.Add(report);
    }
}

// Sort by Category first, then by Price
var domesticList = reportList.Where(r => r.Category == "Domestic").OrderBy(r => r.Price).ToList();
var internationalList = reportList.Where(r => r.Category == "International").OrderBy(r => r.Price).ToList();

foreach (var tour in domesticList)
{
    Console.WriteLine("  " + tour.CustomName + " - " + tour.Destination + " - " + tour.Category);
}
foreach (var tour in internationalList)
{
    Console.WriteLine("  " + tour.CustomName + " - " + tour.Destination + " - " + tour.Category);
}
