using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MongoDB.Bson;
using MongoDB.Driver;

namespace Projekt_MongoDB
{
    internal class Racun
    {
        public ObjectId _id { set; get; }
        public int ID_racun { set; get; }
        public int ID_zaposlenik { set; get; }
        public int ID_rezervacija { set; get; }
        public string Sifra { get; set; }
        public int Depozit { get; set; }
        public string VrstaPlacanja { get; set; }
        // dodati datum izdavanja racuna ISODate 
    }
}
