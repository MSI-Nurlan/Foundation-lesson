using System;

class program
{
   static string Mysubstring(string s, int start, int length)
   {
      string result = "";
      for (int i=start;i<s.Length;i++)
      {
         result += s[i];
      }

      return result;
   }
   static void Main()
   {
      Console.WriteLine(Mysubstring("hello world", 6, 5));
   }

}
