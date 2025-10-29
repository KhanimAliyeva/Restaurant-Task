using System.ComponentModel.Design;

namespace SinifTask3;

public class Restaurant
{
    public string Name {  get; set; }

    public string Adress { get; set; }

    public Dish[] Menu { get; set; }

    public Order[] Order { get; set; }

    public Restaurant(string name,string adress)
    {
        Name=name;
        Adress=adress;
        Menu=new Dish[0];
        Order=new Order[0];

    }

    public void AddDish(Dish dish)
    {
        int newsize = Menu.Length + 1;
        Dish[] newDishes = new Dish[newsize];

        for (int i = 0; i < Menu.Length; i++)
        {
            newDishes[i] = Menu[i];
        }
        newDishes[newsize - 1] = dish;

        Menu = newDishes;

        Console.WriteLine($"{dish.Name} succesfully added to the Menu.");
        
    }


    public void PlaceOrder(Order order, Order[] newOrder)
    {
        int newsize = Order.Length + 1;
        Order[] NewOrder = new Order[newsize];

        for (int i = 0; i < Order.Length; i++)
        {
            NewOrder[i] = Order[i];
        }
        NewOrder[newsize - 1] = order;
        Order = newOrder;

        Console.WriteLine($" order {order.Id} succesfully added to the orders.");
    }

    public void GetOrderId(int id)
    {
        for(int i=0; i<Order.Length; i++)
        {
            if (Order[i].Id == id)
            {
                Console.WriteLine($"{Order[i].Id} ye sahib order tapildi.");
                break;
            }
            else
            {
                Console.WriteLine("Idye sahib order tapilmadi.");
            }
        }
    }

    public void ShowMenu()
    {
        for (int i = 0; i < Menu.Length; i++)
        {
            Console.WriteLine($"   {Menu[i].Name}   ,     {Menu[i].Price} manat   ,     {Menu[i].category.Name}");
        }
    }

}
