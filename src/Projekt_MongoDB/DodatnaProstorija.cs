using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MongoDB.Bson;
using MongoDB.Driver;

namespace Projekt_MongoDB
{
    internal class DodatnaProstorija
    {
        public ObjectId _id { set; get; }
        public int ID_dodatnaprostorija { set; get; }
        public string NazivDodatneProstorije { get; set; }
        public int CijenaDodatneProstorije { get; set; }
        public int KatDodatneProstorije { get; set; }
        public int[]  ID_rezervacija { get; set; }
    }
}
