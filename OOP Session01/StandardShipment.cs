using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session01
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight,

            decimal deliveryFee, DeliveryAddress? destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }
        public override decimal EstimatedCost
        {
            get { return (Weight * 5m) + DeliveryFee; }
        }
        public override void printShipment()
        {
            base.printShipment();
        }

    }
}
