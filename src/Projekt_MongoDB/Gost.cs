using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MongoDB.Bson;
using MongoDB.Driver;

namespace Projekt_MongoDB
{
    internal class Gost
    {
        public ObjectId _id { set; get; }
        public int ID_gost { set; get; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public int ID_rezervacija { get; set; }
        public KontaktGost kontakt { get; set; }

        //dodati ugradene dokumente KONTAKT I MJESTO 
    }

    public class KontaktGost
    {
        public string telefon { get; set; }
        public string mail { get; set; }
    }

    //public class MjestoGost 
    //{
    //    public string grad { get; set; }
    //    public string drzava { get; set; }
    //}
}
