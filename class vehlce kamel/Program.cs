using System;

class Vehicle
{
    protected string model;
    protected string company;
    protected int pYear;

    public Vehicle(string model, string co, int year)
    {
        this.model = model;
        company = co;
        pYear = year;
    }

    public Vehicle()
    {
        model = "unknown";
        company = "unknown";
        pYear = 0;
    }

    public void setVal(string md, string co, int year)
    {
        model = md;
        company = co;
        pYear = year;
    }

    public virtual void print()
    {

        Console.WriteLine("Car Model: " + model);
        Console.WriteLine("Company: " + company);
        Console.WriteLine("Production Year: " + pYear);
    }
}

class Car : Vehicle
{
    private string fueltype;
    private string carClass;
    private int enginepower;

    public Car()
    {
        fueltype = "unknown";
        carClass = "unknown";
        enginepower = 0;
    }
    public Car(string md, string co, int year, string ftype, string cClass, int engpower) : base(md, co, year)
    {
        fueltype = ftype;
        carClass = cClass;
        enginepower = engpower;
    }
    public void setValues(string ftype, string cClass, int engpower)
    {
        fueltype = ftype;
        carClass = cClass;
        enginepower = engpower;

    }
    public override void print()
    {
        base.print();
        Console.WriteLine("derived Class  ");
        Console.WriteLine("fueltype: " + fueltype);
        Console.WriteLine("carClass:" + carClass);
        Console.WriteLine("engine power: " + enginepower);
    }
}

class MOTOR : Vehicle
{
    private string fueltype;
    private string motorClass;
    private int shetab;

    public MOTOR()
    {
        fueltype = "unknown";
        motorClass = "unknown";
        shetab = 0;
    }
    public MOTOR(string md, string co, int year, string ftype, string mClass, int Shetab) : base(md, co, year)
    {
        fueltype = ftype;
        motorClass = mClass;
        shetab = Shetab;
    }
    public void setValues(string ftype, string mClass, int Shetab)
    {
        fueltype = ftype;
        motorClass = mClass;
        shetab = Shetab;

    }
    public override void print()
    {
        base.print();
        Console.WriteLine("derived Class  ");
        Console.WriteLine("fueltype: " + fueltype);
        Console.WriteLine("motorClass:" + motorClass);
        Console.WriteLine("shetab: " + shetab);
    }
}

class Plane : Vehicle
{
    private string type;
    private int capacity;
    public Plane() : base()
    {
        type = "mil";
        capacity = 100;
    }
    public Plane(string md, string co, int year,string type,int capacity) : base(md, co, year)
    {
        this.type = type;
        this.capacity = capacity;
    }
    public Plane(string type,int capacity) : base()
    {
        this.type=type;
        this.capacity = capacity;
    }
    public void SetComponents()
    {
        Console.WriteLine("Enter airplane properties including model,company,year,type,capacity");
        model=Console.ReadLine();
        company=Console.ReadLine();
        pYear=int.Parse(Console.ReadLine());
        type=Console.ReadLine();
        capacity=int.Parse(Console.ReadLine());
    }
    public override void print()
    {
        base.print();
        Console.WriteLine("plane type : " + type);
        Console.WriteLine("capacity:  " + capacity);
    }
}

class Program
{
    public static void Main(string[] args)
    {
        Vehicle vehicle = new Vehicle("Model S", "Tesla", 2022);
        Console.WriteLine("vehlase information: ");
        vehicle.print();
        Console.WriteLine();

        Car car = new Car("mustang", "Ford", 2023, "gasoline", "sports", 450);
        car.print();
        Console.WriteLine();

        MOTOR mOTOR = new MOTOR("hyonda", "honda", 2022, "benzin", "rocky", 300);
        mOTOR.print();
        Console.WriteLine();

        Plane plane = new Plane();
        plane.SetComponents();
        plane.print();
        Console.WriteLine();
        gfjkfjgklfjgklfjdkgjdfkjgfdfgkjdfhj
    }
}
