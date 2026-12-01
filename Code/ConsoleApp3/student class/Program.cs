using System;

class student
{
    public string name = "Revan";
    public int age = 19;
    public int groupno = 672;
    public string gender = "Kisi";
    public double ortalama = 75.6;
    

}

class Program{
  static void Main()
  {
      student t = new student();
      Console.WriteLine("AD:" + t.name);
      Console.WriteLine("Yas:" + t.age);
      Console.WriteLine("Grup nomresi:" + t.groupno);
      Console.WriteLine("Cinsi:" + t.gender);
      Console.WriteLine("Telebe ortalamasi:" + t.ortalama);
     
      birth b = new birth();
      b.Getbirthyear();
  }}

class birth
{
    public int Getbirthyear()
    {
        var birth = new DateTime(2007,06,30);
        Console.WriteLine("Dogum tarixi:" + birth);
        return birth.Year;
    }
   
}
    
