using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

namespace Projekt_MongoDB
{
    internal class Rezervacija
    {
        public ObjectId _id { get; set; }
        public int ID_rezervacija { get; set; }
        public string sifra { get; set; }

        //[BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        //public DateTime datum_rezervacije { get; set; }
        //public BsonDateTime datum_od{ get; set; }
        //public BsonDateTime datum_do { get; set; }
        public int[] ID_soba { get; set; }
        public int[] ID_dp { get; set; }
        public int[] ID_usluga { get; set; }

    }
}

