using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MongoDB.Bson;
using MongoDB.Driver;

namespace Projekt_MongoDB
{
    internal class Telefon
    {
        public ObjectId _id { get; set; }
        public int ID_telefon { get; set; }
        public string BrojTelefona { get; set; }
        public Pozivi Pozivi { get; set; }
    }

    public class Pozivi
    {
        public int DuljinaPoziva { get; set; }
        //public DateTime DatumPoziva { get; set; }
        public string PozvaniBroj { get; set; }
    }

}

