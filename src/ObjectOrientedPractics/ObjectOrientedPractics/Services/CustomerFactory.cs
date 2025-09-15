using ObjectOrientedPractics.Model;
using System.Text.Json;

namespace ObjectOrientedPractics.Services;

public class CustomerFactory
{
    private static readonly List<Customer> _customers;

    public static Customer GetRandomCustomer()
    {
        Random rand = new();
        Customer customer = _customers[rand.Next(0, _customers.Count)];
        return new Customer
        {
            FullName = customer.FullName,
            Address = customer.Address,
        };
    }

    static CustomerFactory()
    {
        using FileStream fs = new("data\\random_customers.json", FileMode.Open);
        _customers = JsonSerializer.Deserialize<List<Customer>>(fs) ??
            throw new JsonException("JSON с вариантами покупателей для создания был считан неправильно");
    }
}
