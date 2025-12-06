// Task 2

delegate int Calculate(int a, int b);
delegate double DiscountStrategy(double price);

class DelegateOperations
{
    public static int Add(int a, int b) => a + b;
    
    public static int Subtract(int a, int b) => a - b;

    public static double FestivalDiscount(double price) => price * 0.80;
    
    public static double SeasonalDiscount(double price) => price * 0.90;
    
    public static double NoDiscount(double price) => price;

    public static double CalculateFinalPrice(double price, DiscountStrategy strategy)
    {
        return strategy(price);
    }
}
