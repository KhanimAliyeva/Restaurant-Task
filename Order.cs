namespace SinifTask3;

public class Order
{

    public int Id { get; set; }

    public Dish[] Dishes { get; set; }
    
    public static double TotalAmount { get; set; }
    public Order(int id) 
    { 
        Id = id;
        Dishes = new Dish[0];
    }



}
