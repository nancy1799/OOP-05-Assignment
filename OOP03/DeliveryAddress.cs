using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    internal class DeliveryAddress
    {

        #region fields


        public string city;

        public string street;
        public int BuildingNumber;
        #endregion

        #region ctor

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            this.BuildingNumber = buildingNumber;
        }
        #endregion

        #region methods
        public string GetFullAddress()
        {
            return $"  {city}  {street}, {BuildingNumber}";
        }
        #endregion
    }
}
