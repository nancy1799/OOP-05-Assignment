using OOP03;

namespace OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 theoritcal

            #region Q1 object copying
            //a) What happens when you assign one object variable to another object variable?
            //both variables refer to the same object in memory(heap) no new obj will be created only the reference is copied.

            //b) Does assigning one object to another create a new object? Explain.
            //no new object will be created as only the refernence is copied not the object itself both variables refer the same object.

            //c) What is the difference between copying an object and copying its reference?
            //copying an object means two different objects , any changes in one of them will not affect the other this means every object have sn independent data.
            //copying an reference no differenet obh will be created, any changes in one of them will affect the other this means that they have shared data.





            #endregion

            #region Q2 Shallow Copy vs Deep Copy
            //a) What is a Shallow Copy ?
            //creation of new object and copies of all value type fields for reference type only references(links)are copied both objects point the same nested object.

            //b) What is a Deep Copy ?
            //creation of a new object and copy all nested objects the original and the copy are completely independent.

            //c) What happens to reference-type members when a Shallow Copy is created?
            //reference type are copied as a new references not as anew objects therefor the original obg and the copied one point to the same nested object in memory.

            //d) What happens to reference-type members when a Deep Copy is created?
            //reference type are copied as a new object , so the original object and the copied one are totaly inpendent.

            //e) Give one situation where Deep Copy would be safer than Shallow Copy.
            //Example: Copying a Student object that contains an Address object. With Deep Copy, changing the student's address in the original object will not affect the copied student's address.




            #endregion

            #region Q3 Static Members

            //a) What is a static field, and how is it different from an instance field?
            //static field: its an avariable belongs to the class it self not to an a specific object(instance)
            //its different as a static field one copy shared by all objects but each instance has its own copy,
            //static field have long lifetime as long as the application exists but an instance exists as long as the object exist
            //static field cannot access an object but an object can access a static field
            //static field created once but an instance member created for each obj.


            //b) What is a static method? Can a static method directly access instance members?
            // method belongs to the class itself it can be called by using a class name not by the object of the reference
            //static method dont have a direct accesss to an instance members.

            //c) What is a static constructor, and when is it executed?
            //its a ctor that doesnt have access modifiers,
            //no parameters,
            //its used only for initilization of static fields,
            //only one ctor per class,
            //will be executed only one time per lifetime before the usage of the class.


            //d) What is a static class? Can you create an object from a static class?
            //its only a container for static members(prop,ctor,fields,methods and constants, which cannot be inherited.
            //No we cannot craate an obj from static class.
            #endregion


            #region Q4 Extension methods
            //a) What is an Extension Method?
            //method let u add a new methods to an existing type without modifying the original type or adding a derived tpe.

            //b) What keyword must be used in the first parameter of an extension method?
            //This.

            //c) Where must an extension method be declared?
            //in a static class.

            //d) Can an extension method access private members of the class it extends?
            //No cannot access private members.



            #endregion

            #region Q5 Partial Keyword
            //a) What is a Partial Class?
            //allows you to split the defention of class into multiple files.all parts are combined by the compiler into a single class.

            //b) Why would a developer split one class into multiple files?
            //when there are a team members work on the same class so each member can have a file so when modifying any file the original will not be affected.
            //to organize large data.
            //for seperation of auto-generated code from custom code.
            //for improving maintainablity and readabilty.


            //c) What is a Partial Method?
            //its an a method declartion in a class , it can be optionally implemented in the other part.

            //d) What happens if a declared partial method has no implementation?
            //if u dont implement it the call to the method will be removed by the compiler.

            #endregion

            #endregion

            #region Part02 Practical

            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine("Smart Delivery Management System");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Shipments initilized...");

            DeliveryUtilities.PrintSeparator();

            Shipment shipment1 = new StandardShipment("W123", "Laptop", 4, 5, new DeliveryAddress("cairo", "maadi", 15));

            Shipment shipment2 = shipment1.ShallowCopy();

            Console.WriteLine(shipment1.Destination.GetFullAddress());
            Console.WriteLine(shipment2.Destination.GetFullAddress());

            shipment2.Destination.city = "sohag";
            Console.WriteLine("=========after changing==========");

            Console.WriteLine(shipment1.Destination.GetFullAddress());
            Console.WriteLine(shipment2.Destination.GetFullAddress());
            //MemberwiseClone() creates a copy of the object itself by copying all its fields individually.
            //-Value types are copied by value.
            //- Reference types are copied by reference, meaning both objects point to the same referenced object.


            Shipment shipment3 = new StandardShipment("W123", "TV", 5, 6, new DeliveryAddress("damnhour", "hour", 16));
            Shipment shipmen4 = shipment3.DeepCopy();
            Console.WriteLine("=========Deep copy==========");

            Console.WriteLine(shipment3.Destination.GetFullAddress());
            Console.WriteLine(shipmen4.Destination.GetFullAddress());
            shipmen4.Destination.city = "berlin";
            Console.WriteLine("=========after changing==========");

            Console.WriteLine(shipment3.Destination.GetFullAddress());
            Console.WriteLine(shipmen4.Destination.GetFullAddress());

            Console.WriteLine("==========Totalcount==========");
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");


            Console.WriteLine("Shipment Extensions");
            DeliveryUtilities.PrintSeparator();

            shipment3.UpdateTrackingStatus("Deliverd");
            shipmen4.UpdateTrackingStatus("on way");

            Console.WriteLine(shipment3.GetSummary());
            Console.WriteLine(shipmen4.GetSummary());

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine($"shipment1 is deliverd: {shipment1.IsDelivered()}");
            Console.WriteLine($"shipment4 is deliverd: {shipmen4.IsDelivered()}");












            #endregion


















        }
    }
}
