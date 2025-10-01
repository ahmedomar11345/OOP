using Common;
namespace session01
{
    //what can we write inside namespace
    //1- class
    //2- enum
    //3- struct
    //4- interface

    //Access Modifiers allowed inside namespace
    //1-public
    //2-internal

    internal class Program
    {
        static void Main(string[] args)
        {
            //Person p1 = new Person();
            //p1.Id = 1;
            //p1.Name = "Ahmed";
            //p1.gender = Gender.Male;

            //Grades Grd0 = new Grades();
            //Grd0 = (Grades)1;
            //Console.WriteLine(Grd0);
            //if (Grd0==Grades.A || Grd0==Grades.B)
            //{
            //    Console.WriteLine("Bravo");
            //}
            //else
            //{
            //    Console.WriteLine(":(");
            //}

            //Student s1 = new Student()
            //{
            //    Id = 1,
            //    Name = "Ahmed",
            //    gender = Gender.Male,
            //    Grade = Grades.A,
            //    Branch = Branches.Alex
            //};

            //Student s02 = new Student();
            //Console.WriteLine("Please Enter Data Of Student");
            //bool isparsed;
            //int stdid;
            //do
            //{
            //    Console.Write("Id:");
            //   isparsed = int.TryParse(Console.ReadLine(), out stdid);

            //} while (!isparsed);

            //s02.Id = stdid;
            //Console.Write("Name:");
            //s02.Name = Console.ReadLine();
            //object stdgender;
            //do
            //{
            //    Console.Write("Gender: ");
            //    isparsed = Enum.TryParse(typeof(Gender), Console.ReadLine(), out stdgender);

            //} while (!isparsed || stdgender is null);
            //s02.gender = (Gender) stdgender;

            //Branches stdb;

            //do
            //{
            //    Console.Write("Branch: ");
            //    isparsed = Enum.TryParse<Branches>(Console.ReadLine(), out stdb);
            //} while (!isparsed);

            //s02.Branch = stdb;
            //Grades stdg;
            //do
            //{
            //    Console.Write("Grade: ");
            //    isparsed = Enum.TryParse<Grades>(Console.ReadLine(), out stdg);
            //} while (!isparsed);
            //s02.Grade = stdg;
            //Console.Clear();
            //Console.WriteLine("Data Of Student");
            //Console.WriteLine($"Id: {s02.Id}");
            //Console.WriteLine($"Name: {s02.Name}");
            //Console.WriteLine($"Gender: {s02.gender}");
            //Console.WriteLine($"Branch: {s02.Branch}");
            //Console.WriteLine($"Grade: {s02.Grade}");



            #region Permissions
            //User user1 = new User();
            //user1.Id = 10; //4byte
            //user1.Permission[0] = true; //write
            //user1.Permission[1] = false; //Read
            //user1.Permission[2] = true; //Exceute
            //user1.Permission[3] = false; //Delete

            ////Data for each user is 8 byte
            
            User user1 = new User();
            user1.Id = 10;
            user1.Permission = (Permissions)3;
            Console.WriteLine(user1.Permission); //Delete, Execute

            //user1.Permission = user1.Permission ^ Permissions.Read;
            //Console.WriteLine(user1.Permission); //Delete, Execute, Read

            //if((user1.Permission & Permissions.Execute)== Permissions.Execute)
            //{
            //    Console.WriteLine("User Can Execute");
            //}
            //else
            //{
            //    user1.Permission^= Permissions.Execute;

            //    bool hasexecute = user1.Permission.HasFlag(Permissions.Execute);
            //    if (hasexecute)
            //    {
            //        Console.WriteLine("User Can Execute");
            //    }
            //    else
            //    {
            //        user1.Permission ^= Permissions.Execute;

            //    }

            //user1.Permission = Permissions.Delete;
            //Console.WriteLine(user1.Permission); //Delete
            //user1.Permission = user1.Permission & Permissions.Delete;
            //Console.WriteLine(user1.Permission); //Delete

            //user1.Permission = user1.Permission | Permissions.Write;
            //Console.WriteLine(user1.Permission); //Delete, Execute, Write
            #endregion



        }
    }
}
