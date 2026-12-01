Console.WriteLine("Hello, World!");


var user = new User("Alice", 30);

// check password
Console.WriteLine("Enter password: ");
var pass = Console.ReadLine();
if (user.CheckPassword(pass))
{
    Console.WriteLine("Password is correct");
}else
{
    Console.WriteLine("Password is incorrect");
}

Console.WriteLine("Hello, " + user.Name + " Age " + user.Age);





class User
{
    public User()
    {
        Name = "John";
        Age = 20;
        _password = "456789";
    }

    public User(string name, int age)
    {
        Name = name;
        Age = age;
    }


    public string Name { get; set; }
    public int Age { get; set; }
    
    private string _password = "123456";
    
    
    public bool CheckPassword(string password)
    {
        return _password == password;
    }
    
    
    
    
    public int Total(int a, int b)
    {
        return a + b;
    }
   
    public double Total(double a, double b)
    {
        return a + b;
    }
   
   
    public double Total(double a, double b, double c)
    {
        return a + b + c;
    }

}















 object sd = 45;
 object rd = "Hello";
 object tr = new
 {
     SomeProperty = "SomeValue",
     sd = 45,
     FD = 56
 };



 WiteObject(tr);


 void WiteObject(object obj)
 {
     Console.WriteLine(obj.ToString());
 }