using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MongoDB.Bson;
using MongoDB.Driver;

namespace Projekt_MongoDB
{
    internal class Usluga
    {
        public ObjectId _id { set; get; }
        public int ID_usluga { set; get; }
        public string NazivUsluge { get; set; }
        public string OpisUsluge { get; set; }
        public int CijenaUsluge { get; set; }

        //Za pronalazak usluga iz kolekcije usluge
        public static IEnumerable<Usluga> GetUsluge()
        {
            List<Usluga> list = new List<Usluga>();
            Usluga entity = new Usluga
            {
                ID_usluga = 1,
                NazivUsluge = "Puni pansion",
                OpisUsluge = "Uključuje doručak, ručak i večeru.",
                CijenaUsluge = 400,
            };
            list.Add(entity);

            entity = new Usluga
            {
                ID_usluga = 2,
                NazivUsluge = "Polupansion",
                OpisUsluge = "Uključuje doručak i večeru.",
                CijenaUsluge = 250,
            };
            list.Add(entity);

            entity = new Usluga();
            entity.ID_usluga = 3; 
            entity.NazivUsluge = "Doručak";
            entity.OpisUsluge = "Uključuje samo doručak.";
            entity.CijenaUsluge = 60;
            list.Add(entity);

            return list;
        }


        //metoda za rad s referencama prema kolekciji rezervacija
        public static string GetUslugaFromRezervacija(int ID_usluga, IMongoCollection<Usluga> usluge)
        {
            var entity = usluge.Find(x => x.ID_usluga == ID_usluga)
                .SingleOrDefault();
            if (entity != null)
            {
                StringBuilder sb = new StringBuilder();
                //sb.AppendFormat("\nISPIS IZ REFERENCE: ");
                sb.AppendFormat("\nNaziv usluge: {0} ", entity.NazivUsluge);
                sb.AppendFormat("\nOpis usluge: {0} ", entity.OpisUsluge);
                sb.AppendFormat("\nCijena usluge: {0} ", entity.CijenaUsluge);
                sb.AppendFormat("\nID usluge: {0}", entity.ID_usluga);
                return sb.ToString();
            }
            return "Nema";
        }
    }
}
