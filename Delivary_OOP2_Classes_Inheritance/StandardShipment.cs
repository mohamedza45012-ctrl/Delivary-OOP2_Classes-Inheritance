using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Delivary_OOP2_Classes_Inheritance
{
    public class StandardShipment : Shipment
    {
      public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
      : base(trackingCode, description, weight, deliveryFee, destination)
      {
      }
    }
}