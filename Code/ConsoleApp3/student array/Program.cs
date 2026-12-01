using System;

class Program
{
 static void Main(string[] args)
 {
  string[] names = { "Anar", "Ayxan", "Nermin", "Aygun", "Banu", "Cemil", "Revan" };
  string[] genders = { "Kisi", "Kisi", "Qadin", "Qadin", "Qadin", "Kisi", "Kisi" };
  int[] age = { 20, 19, 21, 19, 22, 19, 20 };
  double[] averages = { 85.5, 78.0, 92.3, 88.7, 75.4, 81.0, 90.1 };

  student[] students = new student[names.Length];
  for (int i = 0; i < names.Length; i++)
  {
   students[i] = new student(names[i], genders[i], age[i], averages[i]);
  }
 

 Console.WriteLine("Telebe nomresini sec:");
  int choice =int.Parse(Console.ReadLine());

  switch (choice)
  {
   case 1:
    students[0].ShowInfo();
    break;
   case 2:
    students[1] .ShowInfo();
    break;
   case 3:
    students[2] . ShowInfo();
    break;
   case 4:
    students[3]  .ShowInfo();
    break;
   case 5:
    students[4] . ShowInfo();
    break;
   case 6:
    students[5] . ShowInfo();
    break;
   case 7:
    students[6] . ShowInfo();
    break;
    
    default:
    Console.WriteLine("Yanlis secim");
     break;
  
     
  }
  GroupMenu.Run(students);  //classimi burda cagirdim cunki mainimin icinde ne varsa o birinci icra olunur

 }
}



public class student
{
 public string name{get; set;}
 public string gender{get; set;}
 public int age{get; set;}
 public double average{get; set;}

 public student(string name, string gender, int age, double average)
 {
  this.name = name;
  this.gender = gender;
  this.age = age;
  this.average = average;
 }

 public void ShowInfo()
 {
  Console.WriteLine($"Ad: {name}, Cins: {gender}, Yaş: {age}, Ortalama: {average}");
 }
 
 
}

#region Grup
public class Group 
{
  public string groupname{get; set;}
  public student[] members{get; set;}
  
  public Group(string groupname, student[] members){
  this.groupname = groupname;
  this.members = members;
  
  }

  public void ShowStudents()
  {
   Console.WriteLine($"Ad: {groupname}, members: {members.Length}");

   foreach (student s in members) //umumi gotursun
   {
    s.ShowInfo();
   }
  }



}

//Run metodum işlekdir

public class GroupMenu
{
 public static void Run(student[] students)
 {
  Group[] groups = new Group[]
  {
   new Group("672", new student[] { students[0], students[1] }),
   new Group("692", new student[] { students[2], students[3], students[4] }),
   new Group("655", new student[] { students[5], students[6] })
  };

  Console.WriteLine("Qrup nomresini daxil et:");
  string groupInput = Console.ReadLine();

  switch (groupInput)
  {
   case "672":
    groups[0].ShowStudents();
    break;
   case "692":
    groups[1].ShowStudents();
    break;
   case "655":
    groups[2].ShowStudents();
    break;
   default:
    Console.WriteLine("Yanlis qrup");
    break;
  }
 }
}

#endregion