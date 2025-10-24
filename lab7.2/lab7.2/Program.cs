using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public abstract class Beverage
{
    public void PrepareRecipe()
    {
        BoilWater();
        Brew();
        PourInCup();
        AddCondiments();
    }
    private void BoilWater()
    {
        Console.WriteLine("Boiling water");
    }
    public abstract void Brew();    
    private void PourInCup()
    {
        Console.WriteLine("");
    }
    public abstract void AddCondiments();
}
public class Tea : Beverage
{
    public override void Brew()
    {
        Console.WriteLine("Brewing Tea");
    }
    public override void AddCondiments()
    {
        Console.WriteLine("Adding Lemon");
    }
}
public class Coffee : Beverage
{
    public override void Brew()
    {
        Console.WriteLine("Brewing Coffee");
    }
    public override void AddCondiments()
    {
        Console.WriteLine("Adding sugar");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Beverage tea = new Tea();
        tea.PrepareRecipe();
        Beverage coffee = new Coffee();
        coffee.PrepareRecipe();
    }
}