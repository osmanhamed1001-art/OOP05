namespace oop05
{
    #region Part  02

    //namespace ConsoleApp14
    //{


    //    public struct DeliveryAddress
    //    {
    //        public string City;
    //        public string Street;
    //        public int BuildingNumber;

    //        public DeliveryAddress(string city, string street, int buildingNumber)
    //        {
    //            City = city;
    //            Street = street;
    //            BuildingNumber = buildingNumber;
    //        }

    //        public string GetFullAddress()
    //        {
    //            return $"{City}, {Street}, Building {BuildingNumber}";
    //        }
    //    }




    //    //--------------------------------------------------------
    //    abstract class Shipment
    //    {
    //        private string trackingCode;
    //        private string description;
    //        private decimal weight;
    //        private decimal deliveryFee;
    //        private decimal estimatedCost;
    //        private DeliveryAddress destination;

    //        public Shipment ShallowCopy()
    //        {
    //            return (Shipment)this.MemberwiseClone();
    //        }


    //        public string TrackingCode
    //        {
    //            get { return trackingCode; }
    //            set
    //            {
    //                if (!string.IsNullOrWhiteSpace(value))
    //                {
    //                    trackingCode = value;
    //                }

    //            }
    //        }
    //        public string Description
    //        {
    //            get
    //            {
    //                return description;
    //            }
    //            set
    //            {
    //                if (!string.IsNullOrWhiteSpace(value))
    //                {
    //                    description = value;
    //                }
    //            }

    //        }
    //        public decimal Weight
    //        {
    //            get
    //            {
    //                return weight;
    //            }
    //            set
    //            {
    //                if (value > 0)
    //                {
    //                    weight = value;
    //                }
    //            }

    //        }

    //        public void UpdateWeight(decimal weight)
    //        {
    //            Weight = weight;
    //        }
    //        public void UpdateWeight(decimal weight, decimal packingWeight)
    //        {
    //            Weight = weight + packingWeight;
    //            Console.WriteLine(Weight);
    //        }
    //        public decimal DeliveryFee
    //        {
    //            get { return deliveryFee; }
    //            set
    //            {
    //                if (value > 0)
    //                    deliveryFee = value;
    //            }
    //        }

    //        public abstract decimal EstimatedCost { get; }


    //        public DeliveryAddress Destination
    //        {
    //            get

    //            { return destination; }
    //            set
    //            {
    //                destination = value;
    //            }
    //        }
    //        public void UpdateDeliveryFee(decimal newdeliveryFee)
    //        {
    //            if (newdeliveryFee > 0)
    //            {
    //                deliveryFee = newdeliveryFee;
    //            }

    //        }
    //        public abstract void PrintShipment();



    //        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
    //        {
    //            TrackingCode = trackingCode;
    //            Description = description;
    //            Weight = weight;
    //            DeliveryFee = deliveryFee;

    //        }
    //        public virtual void GeneratecustomsRepost()
    //        {
    //            Console.WriteLine("Customs Report");
    //        }
    //    }


    //    //-------------------------------------------------------------

    //    class StandardShipment : Shipment, ITrackable, IInsurable

    //    {
    //        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee) : base(trackingCode, description, weight, deliveryFee)
    //        {

    //        }

    //        public override decimal EstimatedCost
    //        {

    //            get
    //            {
    //                return Weight * 5 + DeliveryFee;
    //            }

    //        }



    //        public override void PrintShipment()
    //        {
    //            Console.WriteLine(TrackingCode);
    //            Console.WriteLine(Description);
    //            Console.WriteLine($"{Weight}  kg");
    //            Console.WriteLine($"{DeliveryFee}  EGP");
    //            Console.WriteLine($"{EstimatedCost} EGP");

    //        }

    //        decimal IInsurable.CalculateInsurance()
    //        {
    //            return EstimatedCost * 0.05m;
    //        }

    //        string ITrackable.GetTrackingStatus()
    //        {
    //            return "Shipment SH001 is Ready.";
    //        }
    //    }

    //    //-----------------------------------------------------------------
    //    class ExpressShipment : Shipment, ITrackable, IInsurable
    //    {
    //        private decimal extraFee;
    //        public decimal ExtraFee
    //        {
    //            get
    //            {
    //                return extraFee;

    //            }
    //            set
    //            {
    //                if (value > 0)
    //                {
    //                    extraFee = value;
    //                }

    //            }


    //        }

    //        public override decimal EstimatedCost
    //        {
    //            get
    //            {
    //                return DeliveryFee + (Weight * 5) + ExtraFee;

    //            }

    //        }
    //        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, decimal extraFee) : base(trackingCode, description, weight, deliveryFee)
    //        {
    //            ExtraFee = extraFee;

    //        }


    //        public override void PrintShipment()
    //        {
    //            Console.WriteLine(TrackingCode);
    //            Console.WriteLine(Description);
    //            Console.WriteLine($"{Weight}  kg");
    //            Console.WriteLine($"{DeliveryFee}  EGP");
    //            Console.WriteLine($"{ExtraFee}  EGY");
    //            Console.WriteLine($"{EstimatedCost} EGP");

    //        }

    //        string ITrackable.GetTrackingStatus()
    //        {
    //            return "Shipment SH002 is Out for Delivery.";
    //        }

    //        decimal IInsurable.CalculateInsurance()
    //        {
    //            return EstimatedCost * 0.08m;
    //        }
    //    }

    //    //---------------------------------------------------------------

    //    class InternationalShipment : Shipment, ITrackable, IInsurable
    //    {
    //        private string destinationCountry;
    //        public string DestinationCountry
    //        {
    //            get { return destinationCountry; }
    //            set
    //            {
    //                if (!string.IsNullOrWhiteSpace(value))
    //                {
    //                    destinationCountry = value;
    //                }
    //            }

    //        }
    //        private decimal customsfee;
    //        public decimal Customsfee
    //        {
    //            get { return customsfee; }
    //            set
    //            {
    //                if (value >= 0)
    //                    customsfee = value;
    //            }
    //        }


    //        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, decimal customsfee, string destinationCountry) : base(trackingCode, description, weight, deliveryFee)
    //        {
    //            Customsfee = customsfee;
    //            DestinationCountry = destinationCountry;
    //        }
    //        public override decimal EstimatedCost
    //        {
    //            get
    //            {
    //                return DeliveryFee + (Weight * 5) + Customsfee;

    //            }

    //        }

    //        public override void PrintShipment()
    //        {
    //            Console.WriteLine(TrackingCode);
    //            Console.WriteLine(Description);
    //            Console.WriteLine($"{Weight} kg");
    //            Console.WriteLine($"{DeliveryFee} EGP");
    //            Console.WriteLine(DestinationCountry);
    //            Console.WriteLine($"{Customsfee} EGY");
    //            Console.WriteLine($"{EstimatedCost} EGP");


    //        }

    //        string ITrackable.GetTrackingStatus()
    //        {
    //            return "Shipment SH003 has been Delivered.";
    //        }

    //        decimal IInsurable.CalculateInsurance()
    //        {
    //            return EstimatedCost * 0.012m;
    //        }
    //    }
    //    //-----------------------------------------------------------------

    //    class DeliveryReport
    //    {
    //        public void PrintShipment(ITrackable shipment)
    //        {
    //            Console.WriteLine(shipment.GetTrackingStatus());
    //        }

    //        public void PrintInsurance(IInsurable shipment)
    //        {
    //            Console.WriteLine(shipment.CalculateInsurance());
    //        }


    //    }

    //    //-----------------------------------------------------------------
    //    public interface ITrackable
    //    {
    //        string GetTrackingStatus();
    //    }
    //    //-----------------------------------------------------------------

    //    public interface IInsurable
    //    {
    //        decimal CalculateInsurance();
    //    }
    //    //-----------------------------------------------------------------
    //    class DeliveryCenter
    //    {

    //        public string CenterName { get; set; }

    //        private Shipment[] shipments;
    //        public DeliveryCenter()
    //        {
    //            shipments = new Shipment[10];
    //        }
    //        public Shipment this[int index]
    //        {
    //            get
    //            {
    //                if (index >= 0 && index < shipments.Length)
    //                {
    //                    return shipments[index];
    //                }
    //                return null;
    //            }
    //            set
    //            {
    //                if (index >= 0 && index < shipments.Length)
    //                {
    //                    shipments[index] = value;
    //                }

    //            }
    //        }
    //        public Shipment this[string trackingCode]
    //        {

    //            get
    //            {
    //                for (int i = 0; i < shipments.Length; i++)
    //                {
    //                    if (shipments != null)
    //                    {
    //                        shipments[i].TrackingCode = trackingCode;

    //                        return shipments[i];
    //                    }
    //                }
    //                return null;

    //            }
    //        }

    //        public bool AddShipment(Shipment shipment)
    //        {
    //            for (int i = 0; i < shipments.Length; i++)
    //            {
    //                if (shipments[i] == null)
    //                {
    //                    shipments[i] = shipment;
    //                    return true;
    //                }
    //            }

    //            return false;
    //        }

    //        public void PrintAllShipments()
    //        {
    //            for (int i = 0; i < shipments.Length; i++)
    //            {
    //                if (shipments[i] != null)
    //                    shipments[i].PrintShipment();
    //            }


    //        }

    //        public void PrintTrackingStatuses()
    //        {
    //            foreach (ITrackable t in shipments)
    //            {
    //                Console.WriteLine(t.GetTrackingStatus());
    //            }

    //        }
    //        public void PrintInsurableStatuses()
    //        {
    //            foreach (IInsurable i in shipments)
    //            {
    //                Console.WriteLine(i.CalculateInsurance());
    //            }

    //        }
    //    }

    //    //-----------------------------------------------------------------
    //    class PriorityInternationalShipment : InternationalShipment
    //    {

    //        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, decimal customsfees, string destinationCountry) : base(trackingCode, description, weight, deliveryFee, customsfees, destinationCountry)
    //        {

    //        }
    //        public sealed override void GeneratecustomsRepost()
    //        {
    //            Console.WriteLine(" Priority Customs Report");
    //        }
    //    }

    //    //-----------------------------------------------------------------

    //    sealed class CompletedShipment : Shipment
    //    {
    //        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee) : base(trackingCode, description, weight, deliveryFee)
    //        {

    //        }

    //        public override decimal EstimatedCost { get; }

    //        public override void PrintShipment()
    //        {
    //            throw new NotImplementedException();
    //        }
    //    }


    //    //-----------------------------------------------------------------




    //    class Driver
    //    {
    //        public int DriverId { get; set; }
    //        public string FullName { get; set; }
    //        public int PhoneNumber { get; set; }

    //        public Driver(int driverId, string fullName, int phoneNumber)
    //        {
    //            DriverId = driverId;
    //            FullName = fullName;
    //            PhoneNumber = phoneNumber;
    //        }

    //        public void PrintDriver()
    //        {
    //            Console.WriteLine($"{DriverId}\n {FullName}\n {PhoneNumber}");
    //        }

    //    }

    //    //-----------------------------------------------------------------
    //    internal class Program
    //    {
    //        static void Main(string[] args)
    //        {
    //            //a
    //            StandardShipment standard = new StandardShipment("sh001", "laptop", 3, 80);
    //            standard.UpdateWeight(3);
    //            standard.PrintShipment();


    //            Console.WriteLine("=======================================");
    //            //b
    //            ExpressShipment Expr = new ExpressShipment("SH002", "Mobile phone", 2, 60, 30);
    //            Expr.UpdateWeight(5);
    //            Expr.PrintShipment();


    //            Console.WriteLine("========================================");

    //            //c
    //            InternationalShipment international = new InternationalShipment("SH003", "Televation", 8, 120, 100, "Germany");
    //            international.UpdateWeight(5.5M);
    //            international.PrintShipment();

    //            Console.WriteLine("=======================================");
    //            //d
    //            DeliveryCenter center = new DeliveryCenter();
    //            center.AddShipment(standard);
    //            center.AddShipment(Expr);
    //            center.AddShipment(international);
    //            Console.WriteLine("=======================================");
    //            //e
    //            center.PrintAllShipments();

    //            Console.WriteLine("=======================================");
    //            //f
    //            center.PrintTrackingStatuses();

    //            Console.WriteLine("=======================================");
    //            //g
    //            center.PrintInsurableStatuses();


    //            Console.WriteLine("=======================================");
    //            //h
    //            ITrackable[] trackable =
    //                   {
    //            standard,
    //            Expr,
    //            international
    //        };

    //            foreach (ITrackable t in trackable)
    //            {
    //                Console.WriteLine(t.GetTrackingStatus());
    //            }


    //            // i
    //            IInsurable[] insurable =
    //            {
    //            standard,
    //            Expr,
    //            international
    //        };

    //            foreach (IInsurable i in insurable)
    //            {
    //                Console.WriteLine(i.CalculateInsurance());
    //            }



    //            Console.WriteLine("============================================");
    //            Console.WriteLine("============================================");
    //            Console.WriteLine("============================================");
    //            Console.WriteLine("============================================");




    //        }
    //    }
    //}
    #endregion


}
