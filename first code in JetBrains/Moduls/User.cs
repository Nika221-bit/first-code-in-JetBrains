namespace first_code_in_JetBrains.Moduls;

public class User
{
    
    public string Name { get; set; }
    public string Email { get; set; } 
    public string Password { get; set; } 
    public string Address { get; set; }
    
    public User(string name, string email, string password, string address)
    {
        Name = name;
        Email = email;
        Password = password;
        Address = address;
    }

    public void print()
    {
        Console.WriteLine($"name: {Name}");
        Console.WriteLine($"email: {Email}");
        Console.WriteLine($"password: {Password}");
        Console.WriteLine($"address: {Address}");
    }

    public static User CreateUser()
    {
        Console.WriteLine("sheiyvanet saxeli");
        string Name = Console.ReadLine();
        Console.WriteLine("sheiyvanet emaili");
        string Email = Console.ReadLine();
        Console.WriteLine("sheiyvanet paroli");
        string Password = Console.ReadLine();
        Console.WriteLine("sheiyvanet tqveni sacxovrebeli misamarti");
        string Address = Console.ReadLine();
        
        User newuser = new User(Name, Email, Password, Address);
        return newuser;
    }
}