

Employee employee = new Employee();

        Console.Write("Enter employee FirstName: ");
        employee.FirstName = Console.ReadLine();
        Console.Write("Enter employee LastName: ");
        employee.LastName = Console.ReadLine();
        Console.Write("Enter employe Age: ");
        employee.Age = int.Parse(Console.ReadLine());
        Console.Write("Enter employee Position: ");
        employee.Position = Console.ReadLine();
        Console.Write("Enter employee salay: ");
        decimal initialSalary = decimal.Parse(Console.ReadLine());
        employee.SetSalary(initialSalary);
        Console.WriteLine(employee.GetInfo());
        Console.Write("\nset a new Slary: ");
        decimal newSalary = decimal.Parse(Console.ReadLine());
        employee.SetSalary(newSalary);
        Console.WriteLine("\nfinal Outut\n");
        Console.WriteLine(employee.GetInfo());