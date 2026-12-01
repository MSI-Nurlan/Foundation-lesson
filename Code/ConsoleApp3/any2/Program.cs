using System;
using Lesson1.Students;


class Program
{
    static void Main(string[] args)
    {
        string x = "Hello World";
        
         int[] nums = [1, 2, 3, 4, 5 ];
         //int[] nums = new int[] { 1, 2, 3, 4, 5 };
         //int[] nums =  { 1, 2, 3, 4, 5 };
         
       
         int[] rm  = new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9,10 };
         
         string[] rv = new string[] { "Alice", "Bob", "Charlie", "David", "Eve" };
         string[] users = new string[] { "Alice", "Bob", "Charlie", "David", "Eve" };

         var index = 0;


         switch (users[0])
         {
             case "Alice":
                 Console.WriteLine("Hello Alice, How are you?");
                 break;
             case "Bob":
                 Console.WriteLine("Hello Bob, Do you want to play a game?");
                 break;
             case "Charlie":
                 Console.WriteLine("Hello Charlie, Are you ready for the challenge?");
                 break;
             default:
                 Console.WriteLine("Hello User, Welcome to the program!");
                 break;
         }
      
         
         
        if (users.Contains("Charlie"))
        {
            Console.WriteLine("Hello Charlie, How are you?");
        }
       
        if (users.Contains("Alice"))
        {
            Console.WriteLine("Hello Alice, Do you want to play a game?");
        }
       
         





          do
          {
                 string name = rv[index];
                 Console.WriteLine("Name: " + name);
                 index = index + 1;
              
          } while (6 < rv.Length);
         
          while (6 < rv.Length)
          {
              string name = rv[index];
              Console.WriteLine("Name: " + name);
              index = index + 1;
          }
         
          for (int i = 0; i < rv.Length; i++)
          {
              string name = rv[i];
              Console.WriteLine("Name: " + name);
          }

          foreach (string name in rv)
          {
              Console.WriteLine("Name: " + name);
          }


          var num = 4;
          var sd = "Hello";
          var isTrue = true;
         var rv2 = new string[] { "Alice", "Bob", "Charlie", "David", "Eve" };
          var s = Console.ReadLine();
         
        
          Console.WriteLine("Length 0 : " + rv[0]);
          Console.WriteLine("Length 0 : " + rv[1]);
          Console.WriteLine("Length 0 : " + rv[2]);
         
         Console.WriteLine("Length of rv: " + rv.Length);
         Console.WriteLine("Index of 'Charlie': " + Array.IndexOf(rv,"DD"));


        
        Console.WriteLine(x);
    }
    
}