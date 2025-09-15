


class Employee
{
    public string FirstName;
    public string LastName;
    public int Age;
    public string Position;
    public decimal Salary;

    public void SetSalary(decimal salary)
    {
        Salary = salary;
    }
    public decimal GetSalary()
    {
        return Salary;
    }
    public string GetInfo()
    {
        return $"name: {FirstName} {LastName}, age: {Age}, position: {Position}, salry: {Salary}";
    }
}