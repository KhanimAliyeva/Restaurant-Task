namespace SinifTask3;

public class Program
{
    static void Main(string[] args)
    {

        Category category1 = new Category(1,"Salat");
        Category category2 = new Category(2, "Sup");
        Category category3 = new Category(3, "Isti yemek");

        Order order = new Order(1);

        Dish dish = new Dish(1, "Sezar", 5.5, category1);

        Dish dish1 = new Dish(1, "Sezar", 5.5, category1);
        Dish dish2 = new Dish(2, "Merci supu", 3, category2);
        Dish dish3 = new Dish(3, "Kabab", 8, category3);


        Restaurant restaurant = new Restaurant("Sky Cafe","Mardakan Street");
        restaurant.AddDish(dish1);

        Console.WriteLine();
        restaurant.AddDish(dish2);

        Console.WriteLine();
        
        restaurant.AddDish(dish3);



        Console.WriteLine();
        Console.WriteLine();

        restaurant.ShowMenu();

        Console.WriteLine();

        Order order1 = new Order(1);
        Order order2 = new Order(2);

        
        
        Console.WriteLine();

        restaurant.Order= new Order[] { order1, order2 };
        restaurant.PlaceOrder(order1, restaurant.Order);
        restaurant.PlaceOrder(order2, restaurant.Order);
  



        Console.WriteLine();

        restaurant.GetOrderId(1);





    }
}
