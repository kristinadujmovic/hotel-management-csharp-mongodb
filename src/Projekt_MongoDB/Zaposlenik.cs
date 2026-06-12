using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MongoDB.Bson;
using MongoDB.Driver;

namespace Projekt_MongoDB
{
    //kako da imam 2 vrste ugradenog dokumenta 
    internal class Zaposlenik
    {
        public ObjectId _id { get; set; }
        public int ID_zaposlenik { set; get; }
        public int ID_hotel { get; set; }
        public string ime { get; set; }
        public string prezime { get; set; }
        public long OIB { get; set; }
        public Kontakt kontakt { get; set; }
        // public Mjesto mjesto { get; set; }
        //public Povijest_Rada povijest_rada { get; set; }
        
    }

    public class Kontakt
    {
        public string telefon { get; set; }
        public string mail { get; set; }
    }

    //public class Mjesto
    //{
    //    public string grad { get; set; }
    //    public string drzava { get; set; }
    //}

    //public class Povijest_Rada
    //{
    //    public DateTime datum_od { get; set; }
    //    public DateTime datum_do { get; set; }
    //}

}
