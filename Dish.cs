

namespace SinifTask3;

public class Dish
{
    public int Id {  get; set; }
    public string Name { get; set; }

    public double Price { get; set;}

    public Category category { get; set; }

    public Dish(int id, string name, double price, Category category)
    {
        Id = id;
        Name = name;
        Price = price;
        this.category= category;
    }

    
    public void FindDIshesByCategory(Dish[] dishes , Category category)
    {
        for (int i = 0; i < dishes.Length; i++) 
        {
            if (dishes[i].category == category)
            {
                Console.WriteLine($" Dish name is :{dishes[i]}");
            }
        }
    }


}
