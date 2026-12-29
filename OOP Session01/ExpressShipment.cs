using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session01
{
    internal class ExpressShipment: Shipment
    {
        private decimal extraFee;

        public  decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (extraFee >= 0)
                {
                    ExtraFee = extraFee;
                }

            }
        }
        public override decimal EstimatedCost
        {
            get { return (Weight * 5m) + DeliveryFee + ExtraFee; }
        }
        public ExpressShipment(string trackingCode, string description, decimal weight,

            decimal deliveryFee, DeliveryAddress? destination, decimal extraFee):base(trackingCode, description, weight, deliveryFee, destination)
        {
           ExtraFee=extraFee;     
        }
        public override void printShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}\nDescription: {Description}\nWeight: {Weight}\nDelivery Fee: {DeliveryFee}\nEstimated Cost: {EstimatedCost}\nDestination: {Destination.GetFullAddress}\nExtra Fee: {ExtraFee}");

        }
    }
}
