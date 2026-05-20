using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetInterfacesProject
{
    /*
 Interfaces:
    Method /abstract, default/    
    Properties / abstract /
    Indexators
    Events
    Static & Const
*/

    interface IMovable
    {
        static int minSpeed = 0;
        const int maxSpeed = 100;
        void Move();
        string Label { get; set; }
        int this[int key] { set; get; }

        event Action<string> MoveEvent;
    }

    class Car : IMovable
    {
        public int this[int key]
        {
            get => throw new NotImplementedException();
            set => throw new NotImplementedException();
        }

        public string Label { get; set; }

        public event Action<string> MoveEvent;

        public void Move()
        {
            Console.WriteLine("Car moved");
        }
    }

    interface IPrintable
    {
        void Print();

        void Setting()
        {
            Console.WriteLine("Settings of printer");
        }
    }

    class Document : IPrintable, ICloneable
    {
        public object Clone()
        {
            throw new NotImplementedException();
        }

        public void Print()
        {
            Console.WriteLine("Document printed");
        }
    }

    class Person : ISchool, IUniversity
    {
        void ISchool.Study()
        {
            Console.WriteLine("Person study in school.");
        }

        void IUniversity.Study()
        {
            Console.WriteLine("Person study in universitet");
        }

        public void Exam()
        {
            Console.WriteLine("Person exam at school");
        }


        public void Diplom()
        {
            Console.WriteLine("Person diplom at universitet");
        }
    }

    interface ISchool
    {
        void Study();
        void Exam();
    }

    interface IUniversity
    {
        void Study();
        void Diplom();
    }

    interface IAction
    {
        void Action();
    }

    interface IRunAction : IAction
    {
        void Run();
    }


    interface ILiken<T>
    {
        int Like(T other);
    }


    abstract class Base : IAction
    {
        public abstract void Action();

    }

    class Derived : Base
    {
        public override void Action()
        {
            Console.WriteLine("Derived action");
        }
    }

    //

    class BaseAction : IAction
    {
        public virtual void Action() => Console.WriteLine("Base Action");
    }

    class DerivedAction : BaseAction
    {
        public override void Action() => Console.WriteLine("Derive Action");

    }

    class Vector<T> : ILiken<T>
    {
        public int Like(T other)
        {
            return 0;
        }
    }

    class Employee : ILiken<Employee>
    {
        public string Name { get; set; }
        public int Like(Employee other)
        {
            return this.Name.CompareTo(other.Name);
        }
    }

    interface IPrintable<in T>
    {
        void Print(T message);
    }

    class BasePrinter : IPrintable<Message>
    {
        public void Print(Message message)
            => Console.WriteLine(message.Text);
    }

    class Message
    {
        public string Text { get; set; }
        public Message(string text) => Text = text;
        public virtual void Send()
            => Console.WriteLine($"Send message {Text}");
    }

    class EmailMessage : Message
    {
        public EmailMessage(string text) : base(text) { }

        public override void Send()
            => Console.WriteLine($"Send email {Text}");
    }

    interface IMessanger<out T>
    {
        T MessageCreate(string text);
    }

    class EmailMessanger : IMessanger<EmailMessage>
    {
        public EmailMessage MessageCreate(string text)
        {
            return new EmailMessage($"Email: {text}");
        }
    }


    class Address : ICloneable
    {
        public string City { get; set; }

        public object Clone()
            => new Address() { City = this.City };

        public override string ToString()
            => $"City: {City}";
    }

    class Company1 : ICloneable
    {
        public string Title { get; set; }
        public Address Address { get; set; }

        public object Clone()
            => new Company1()
            {
                Title = this.Title,
                Address = this.Address.Clone() as Address
            };

        public override string ToString()
            => $"Title: {Title}, Address: {Address}";
    }

    class Employee1 : ICloneable
    {
        public string Name { get; set; }
        public Company1 Company { get; set; }

        public object Clone()
        {
            return new Employee1()
            {
                Name = this.Name,
                Company = this.Company.Clone() as Company1
            };
        }

        public override string ToString()
            => $"Name: {Name}, Company: {Company}";
    }
    static class Examples
    {
        public static void InterfacesExample()
        {
            Document document = new Document();
            document.Print();
            (document as IPrintable).Setting();
        }

        public static void ImplementsExample()
        {
            Person person = new Person();
            person.Exam();
            person.Diplom();
            (person as ISchool).Study();
            (person as IUniversity).Study();
        }

        public static void GenericsExample()
        {
            IAction action = new BaseAction();
            action.Action();

            action = new DerivedAction();
            action.Action();
        }

        public static void CovarContrvarExample()
        {
            // Covar
            IMessanger<Message> outlook = new EmailMessanger();
            Message message = outlook.MessageCreate("Hello world");
            message.Send();

            IMessanger<EmailMessage> emailClient = new EmailMessanger();
            outlook = emailClient;
            message = outlook.MessageCreate("Good by world");
            message.Send();


            // Contrvar
            IPrintable<EmailMessage> printer = new BasePrinter();
            printer.Print(new EmailMessage("Welcome!"));

            IPrintable<Message> basePrinter = new BasePrinter();
            printer = basePrinter;
            basePrinter.Print(new Message(""));
            printer.Print(new EmailMessage(""));
        }

        public static void IClonableExample()
        {
            Employee1 bob = new()
            {
                Name = "Bobby",
                Company = new Company1()
                {
                    Title = "Yandex",
                    Address = new()
                    {
                        City = "Moscow"
                    }
                }
            };

            Employee1 tom = (Employee1)bob.Clone();

            Console.WriteLine(bob);
            Console.WriteLine(tom);
            Console.WriteLine();

            tom.Name = "Tommy";

            Console.WriteLine(bob);
            Console.WriteLine(tom);
            Console.WriteLine();

            tom.Company.Title = "Mail Group";

            Console.WriteLine(bob);
            Console.WriteLine(tom);
            Console.WriteLine();

            tom.Company.Address.City = "St Petersburg";
            Console.WriteLine(bob);
            Console.WriteLine(tom);
            Console.WriteLine();
        }
    }
}
