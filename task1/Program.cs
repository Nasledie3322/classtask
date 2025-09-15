
Console.WriteLine("Nomi hudro vorid kuned:");
string firstName = Console.ReadLine();
Console.WriteLine("Familiai hudro vorid kuned:");
string lastName = Console.ReadLine();
Console.WriteLine("Soli shumo:");
int age = Convert.ToInt32(Console.ReadLine());
Person person = new Person(firstName, lastName, age);
Console.WriteLine(person.GetInfo());