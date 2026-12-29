using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session01
{
    internal class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrEmpty(destinationCountry))
                {
                    destinationCountry = value;
                }
            }
        }
        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (customsFee >= 0)
                {
                    customsFee = value;
                }
            }
        }
        public override decimal EstimatedCost
        {
            get { return (Weight * 5m) + DeliveryFee + CustomsFee; }
        }
        public InternationalShipment(string trackingCode, string description, decimal weight,

            decimal deliveryFee, DeliveryAddress? destination,string destinationCountry,decimal customsFee):base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public override void printShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}\nDescription: {Description}\nWeight: {Weight}\nDelivery Fee: {DeliveryFee}\nEstimated Cost: {EstimatedCost}\nDestination: {Destination.GetFullAddress}\nDestination Country: {DestinationCountry}\nCustoms Fee: {CustomsFee}");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for Shipment {TrackingCode}:\nDestination Country: {DestinationCountry}\nCustoms Fee: {CustomsFee}");
        }
    }
}
