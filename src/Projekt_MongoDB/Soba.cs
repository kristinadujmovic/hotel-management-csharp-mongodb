using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MongoDB.Bson;
using MongoDB.Driver;

namespace Projekt_MongoDB
{

    public class Soba
    {
        public object _id { get; set; }
        public int ID_soba { get; set; }
        public int broj_sobe { get; set; }
        public int kat { get; set; }
        public int cijena_sobe { get; set; }
        public string[] svojstvo { get; set; }
        //public Tip_Kupaonice tip_kupaonice { get; set; }
        public Krevet krevet { get; set; }
        public int ID_telefon { get; set; }


        public static string GetSobaFromRezervacija(int ID_soba, IMongoCollection<Soba> sobe)
        {
            var entity = sobe.Find(x => x.ID_soba == ID_soba)
                .SingleOrDefault();
            if (entity != null)
            {
                StringBuilder sb = new StringBuilder();
                //sb.AppendFormat("\nISPIS IZ REFERENCE: ");
                sb.AppendFormat("\nBroj sobe: {0} ", entity.broj_sobe);
                sb.AppendFormat("\nKat: {0} ", entity.kat);
                sb.AppendFormat("\nCijena sobe: {0} ", entity.cijena_sobe);
                sb.AppendFormat("\nBroj kreveta u sobi: {0}", entity.krevet.broj_kreveta);
                return sb.ToString();
            }
            return "Nema";
        }
        
    }

    //public class Tip_Kupaonice
    //{
    //    public int kvadratura { get; set; }
    //}

    public class Krevet
    {
        public int broj_kreveta { get; set; }
        public string[] vrsta_kreveta { get; set; }
    }

}
