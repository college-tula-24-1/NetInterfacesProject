int[] array = new int[10];
Random random = new Random();
for(int i = 0; i < array.Length; i++)
    array[i] = random.Next(0, 99);

ArrayPrint(array);
Array.Sort(array);
ArrayPrint(array);


User[] users = new User[]
{
    new(){ Name = "Jimmy", Age = 37 },
    new(){ Name = "Poppy", Age = 22 },
    new(){ Name = "Sammy", Age = 41 },
    new(){ Name = "Bobby", Age = 29 },
    new(){ Name = "Lenny", Age = 31 },
};

ArrayPrint(users);
Array.Sort(users, new UserAgeComparer());
ArrayPrint(users);


void ArrayPrint<T>(T[] array)
{
    for(int i = 0; i < array.Length; i++)
        Console.Write($"{array[i]} ");
    Console.WriteLine();
}

class User : IComparable<User>
{
    public string Name { get; set; }
    public int Age { get; set; }

    public int CompareTo(User? other)
    {
        return this.Name.CompareTo(other.Name);
    }

    public override string ToString()
        => $"Name: {Name}, Age: {Age}";
}

class UserAgeComparer : IComparer<User>
{
    public int Compare(User? x, User? y)
    {
        return x.Age - y.Age;
    }
}

