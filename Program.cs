namespace Assignment5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q3  
            //DeliveryAddress deliveryAddress = new DeliveryAddress()
            //{
            //    BuildingNumber = 1,
            //    Street = "ElTnani",
            //    City = "Imbaba"
            //};
            //DeliveryAddress address1 = deliveryAddress;
            //Console.WriteLine(deliveryAddress.GetFullAddress());
            //Console.WriteLine(address1.GetFullAddress());
            //Console.WriteLine("------------");
            //address1.BuildingNumber = 2;
            //address1.City = "Eldoki";
            //address1.Street = "Al-Tahrir";
            //Console.WriteLine(deliveryAddress.GetFullAddress());
            //Console.WriteLine(address1.GetFullAddress());
            #endregion

            #region Q7
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Add shipment{i + 1}: ");

                Console.WriteLine("Tracking code: ");
                string trackingCode = Console.ReadLine();

                Console.WriteLine("Description: ");
                string description = Console.ReadLine();

                Console.WriteLine("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.WriteLine("Delivery fee: ");
                decimal fee = decimal.Parse(Console.ReadLine());

                Console.WriteLine("City: ");
                string city = Console.ReadLine();

                Console.WriteLine("Street: ");
                string street = Console.ReadLine();

                Console.WriteLine("Building number: ");
                int building = int.Parse(Console.ReadLine());

                DeliveryAddress deliveryAddress = new DeliveryAddress(city, street, building);

                Shipment shipment = new Shipment(trackingCode, description, weight, fee, deliveryAddress);

                deliveryCenter.AddShipment(shipment);


            }
            Console.Clear();
            for (int i = 0; i < 3; i++)
            {
                deliveryCenter[i].PrintShipment();
                Console.WriteLine("--------------------------");


            }
            Console.WriteLine("Enter a trackingcode to search:");
            string search = Console.ReadLine();

            Shipment result = deliveryCenter[search];

            if (result != null)
            {
                result.PrintShipment();
            }
            else Console.WriteLine("Shipment not found.");

            DeliveryAddress adress = new DeliveryAddress("Imbaba", "Cairo", 15);
            DeliveryAddress copyAdress = adress;
            Console.WriteLine(copyAdress.GetFullAddress());
            Console.WriteLine(adress.GetFullAddress());
            copyAdress.BuildingNumber = 43;
            copyAdress.City = "Giza";
            copyAdress.Street = "El-threr";
            Console.WriteLine("------------------");
            Console.WriteLine(copyAdress.GetFullAddress());
            Console.WriteLine(adress.GetFullAddress());
            #endregion


        }
    }
    #region Q1
    //public struct DeliveryAddress
    //{
    //    //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
    //    //b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
    //    public string City;
    //    public string Street;


    //}
    //public class Customer
    //{
    //    public string Name;
    //}
    //a-the value won't change because it passes a copy of the value nott the refrence
    //B- it will change because it passes the refrence Therefore the value will change

    #endregion
    #region Q2
    public class Q2Shipment
    {
        public string Description;
        public double Weight;
        public decimal DeliveryFee;
        //A-1- you can add negative weight 
        //2- you add negative fee
        //3- description can be null or whitespace 
        //-------------------------------------
        //B-private fields and public properties can improve the security no one can able to edit it outside the class
        //if we want to add or change things we can to inside the class without affect the other classes
        //we can add validation to prevent wrong values
        //we can change the type of data like from int to double
    }
    #endregion
}
