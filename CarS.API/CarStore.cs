namespace CarS.API;

public static class CarStore
{
    private static readonly List<Car> Cars =
    [
        new Car
        {
            Id = 1,
            Make = "BMW",
            Model = "M3",
            Year = 2023,
            Price = 70000,
            Color = "Black"
        },

        new Car
        {
            Id = 2,
            Make = "Audi",
            Model = "RS6",
            Year = 2024,
            Price = 120000,
            Color = "Gray"
        }
    ];

    public static IEnumerable<Car> GetAll()
        => Cars;

    public static Car? GetById(int id)
        => Cars.FirstOrDefault(c => c.Id == id);

    public static Car Add(Car car)
    {
        car.Id = Random.Shared.Next(1000,9999);

        Cars.Add(car);

        return car;
    }

    public static bool Update(int id, Car car)
    {
        var existing = GetById(id);

        if(existing is null)
            return false;

        existing.Make = car.Make;
        existing.Model = car.Model;
        existing.Year = car.Year;
        existing.Price = car.Price;
        existing.Color = car.Color;

        return true;
    }

    public static bool Delete(int id)
    {
        var existing = GetById(id);

        if(existing is null)
            return false;

        Cars.Remove(existing);

        return true;
    }
}