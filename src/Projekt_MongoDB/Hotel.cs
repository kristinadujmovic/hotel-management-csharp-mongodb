using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MongoDB.Bson;
using MongoDB.Driver;


namespace Projekt_MongoDB
{
    internal class Hotel
    {
        public ObjectId _id { set; get; }
        public int ID_hotel { set; get; }
        public string Naziv { get; set; }
        public string Adresa { get; set; }
        public int Zvjezdice { get; set; }
        public KontaktHotel kontakt {get; set;}
        //public ParkingtHotel parking { get; set; }
        // dodati ugradene dokumente kontakt i parking 
    }

    public class KontaktHotel
    {
        public string telefon { get; set; }
        public string mail { get; set; }
    }

    //public class ParkingHotel
    //{
    //    public string oznaka { get; set; }
    //    public int broj_mjesta { get; set; }
    //}
}
