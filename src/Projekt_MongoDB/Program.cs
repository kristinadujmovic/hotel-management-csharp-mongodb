using DotNetOpenAuth.OpenId;
using MongoDB.Bson;
using MongoDB.Driver;
using Projekt_MongoDB;

#region POVEZIVANJE S BAZOM
// SPAJANJE NA BAZU PODATAKA 
// use hotel_projekt 
MongoClient client = new MongoClient("mongodb://localhost:27017");
var database = client.GetDatabase("hotel_projekt");
#endregion

#region KOLEKCIJE
// DOHVAĆANJE KOLEKCIJHA
IMongoCollection<Usluga> col_usluga = database.GetCollection<Usluga>("usluga");
IMongoCollection<Rezervacija> col_rezervacija = database.GetCollection<Rezervacija>("rezervacija");
IMongoCollection<Telefon> col_telefon = database.GetCollection<Telefon>("telefon");
IMongoCollection<Gost> col_gost = database.GetCollection<Gost>("gost");
IMongoCollection<Zaposlenik> col_zaposlenik = database.GetCollection<Zaposlenik>("zaposlenik");
IMongoCollection<Racun> col_racun = database.GetCollection<Racun>("racun");
IMongoCollection<DodatnaProstorija> col_dodatnaprostorija = database.GetCollection<DodatnaProstorija>("dodatnaprostorija");
IMongoCollection<Hotel> col_hotel= database.GetCollection<Hotel>("hotel");
IMongoCollection<Soba> col_soba = database.GetCollection<Soba>("soba");
IMongoCollection<Pozivi> col_pozivi = database.GetCollection<Pozivi>("poziv"); //Koristi se po potrebi u jednom primjeru
#endregion



#region USLUGA - CRUD
// UPITI

//-------------------------------------- KOLEKCIJA USLUGA --------------------------------------


// CREATE - dokumenata u kolekciju "usluga"
//IEnumerable<Usluga> newUsluga = Usluga.GetUsluge(); // lista objekata (dokumenata) koje želimo insertirati
//IMongoCollection<Usluga> inscol = database.GetCollection<Usluga>("usluga"); // kolekcija u koju želimo insertirati
//inscol.InsertMany(newUsluga);


//// READ - ispis svih usluga iz baze podataka  
//col_usluga.Find(x => 1 == 1)
//    .SortByDescending(x => x.CijenaUsluge)
//    .ForEachAsync<Usluga>(x => Console.WriteLine(" ISPIS USLUGA : \n{0} {1} {2} {3}",
//            x.ID_usluga, x.NazivUsluge, x.OpisUsluge, x.CijenaUsluge));


// UPDATE - dokumentu u kojem je cijena 60 staviti na 65 
//var update = Builders<Usluga>.Update
//    .Set(x => x.NazivUsluge, "Jedan obrok - DORUČAK")
//    .Set(x => x.CijenaUsluge, 65);
//var result = col_usluga.FindOneAndUpdate<Usluga>(x => x.CijenaUsluge == 60, update); // traženje starog dokumenta i provođenje promjene
//if (result != null)
//{
//    Console.WriteLine(result.ToString());
//    Console.WriteLine("UPDATE uspješno izvršen!");
//}
//else
//{
//    Console.WriteLine("Ne postoji traženi dokument za update.");
//}


// DELETE - više dokumenata koji prolaze filter
//var del = col_usluga.DeleteMany<Usluga>(x => x.CijenaUsluge == 65);

//-------------------------------------- KOLEKCIJA USLUGA --------------------------------------
#endregion



#region REZERVACIJA i USLUGA - REFERENCA 
//-------------------------------------- KOLEKCIJA REZERVACIJA I USLUGA --------------------------------------

// REFERENCA - povezivanje 2 kolekcije "rezervacija" i "usluga"


// READ - ispis svih rezervacija iz baze podataka  
//col_rezervacija.Find(x => 1 == 1)
//    .SortByDescending(x => x.sifra)
//    .ForEachAsync<Rezervacija>(x => Console.WriteLine(" ISPIS rezervacija : \n{0} {1} ",
//            x.ID_rezervacija, x.sifra));


// READ - REFERENCA - Ispis svih rezervacija i ispis svih usluga koje pojedina rezervacija sadrzi 
//var result = col_rezervacija.Find(x => 1 == 1)
// .SortBy(x => x.ID_rezervacija);
//List<Rezervacija> list = result.ToList<Rezervacija>();

//foreach (var item in list)
//{
//    Console.WriteLine("\nREZERVACIJA : {0} {1} ", item.ID_rezervacija, item.sifra);
//    Console.WriteLine("sadrži usluge: ");
//    foreach (int id in item.ID_usluga)
//    {
//        Console.WriteLine(Usluga.GetUslugaFromRezervacija(id, col_usluga));
//    }
//}


// READ - REFERENCA - Ispis svih rezerviranih soba koje sadrzi rezervacija koju trazimo pomocu sifre rezervacije  
//var result = col_rezervacija.Find(x => x.sifra == "cetvrta rezervacija")
// .SortBy(x => x.ID_rezervacija);
//List<Rezervacija> list = result.ToList<Rezervacija>();

//foreach (var item in list)
//{
//    Console.WriteLine("\nREZERVACIJA : {0} {1} ", item.ID_rezervacija, item.sifra);
//    Console.WriteLine("rezervirala je sobe: ");
//    foreach (int id in item.ID_soba)
//    {
//        Console.WriteLine(Soba.GetSobaFromRezervacija(id, col_soba));
//    }
//}

//-------------------------------------- KOLEKCIJA REZERVACIJA I USLUGA --------------------------------------
#endregion



#region TELEFON - UGRAĐENI DOKUMENT
//-------------------------------------- KOLEKCIJA TELEFON --------------------------------------

//// READ - ispis svih telefona iz baze podataka  
//col_telefon.Find(x => 1 == 1)
//    .SortBy(x => x.ID_telefon)
//    .ForEachAsync<Telefon>(x => Console.WriteLine(" ISPIS telefona : \nID: {0} Broj telefona: {1} Pozvao je broj: {2} Duljina poziva: {3}",
//            x.ID_telefon, x.BrojTelefona, x.Pozivi.PozvaniBroj, x.Pozivi.DuljinaPoziva));


// CREATE - EMBEDDED  DOCUMENT

//// 1.NACIN : Ugrađivanje dokumenata 


//Pozivi p1 = new Pozivi() // Create  poziv
//{
//    PozvaniBroj = "022-222-333",
//    DuljinaPoziva = 5,
//};
//Pozivi p2 = new Pozivi() // Create  poziv
//{
//    PozvaniBroj = "022-777-333",
//    DuljinaPoziva = 7,
//};
//col_pozivi.InsertOne(p1);
//col_pozivi.InsertOne(p2);


//var telefon1 = new Telefon() // Create telefon
//{
//    ID_telefon = 5,
//    BrojTelefona = "091-222-001",
//    Pozivi = p1 // Embed the poziv Object
//};
//var telefon2 = new Telefon() // Create telefon
//{
//    ID_telefon = 6,
//    BrojTelefona = "021-456-789",
//    Pozivi = p2 // Embed the poziv Object
//};

//col_telefon.InsertOne(telefon1);
//col_telefon.InsertOne(telefon2);


//// 1.NACIN : Ugrađivanje dokumenata 

//Pozivi p3 = new Pozivi() // Create  poziv
//{
//    PozvaniBroj = "022-222-333",
//    DuljinaPoziva = 17,
//};
//Pozivi p4 = new Pozivi() // Create  poziv
//{
//    PozvaniBroj = "022-777-333",
//    DuljinaPoziva = 12,
//};


//var telefon3 = new Telefon() // Create telefon
//{
//    ID_telefon = 7,
//    BrojTelefona = "095-888-444",
//    Pozivi = p4 // Embed poziv Object
//};
//var telefon4 = new Telefon() // Create telefon
//{
//    ID_telefon = 8,
//    BrojTelefona = "021-111-333",
//    Pozivi = p3 // Embed poziv Object
//};

//col_telefon.InsertOne(telefon3);
//col_telefon.InsertOne(telefon4);


//// 2.NACIN 
//var telefonZaInsert = new Telefon
//{
//    ID_telefon = 10,
//    BrojTelefona = "123-444-444",
//    Pozivi = new Pozivi
//    {
//        PozvaniBroj = "123-111-111",
//        DuljinaPoziva = 5
//    }
//};
//col_telefon.InsertOne(telefonZaInsert);


// CRUD - telefona koji je imao duljinu poziva od 5 minuta (preko ugnježđenog dokumenta )
//var builder = Builders<Telefon>.Filter;
//var telefonFilter = builder.Eq(u => u.Pozivi.DuljinaPoziva, 5);
//// COUNT - Koliko ima takvih telefona
//var zeljeni_telefon = col_telefon.Find(telefonFilter);
//Console.WriteLine("Broj telefona koji su imali duljinu poziva od 5 minuta: {0}", zeljeni_telefon.ToList().Count());
//// Ispis detalja filtriranog telefona 
//col_telefon.Find(telefonFilter)
//   .ForEachAsync(document =>
//   Console.WriteLine("Telefon koji je imao duljinu poziva od 5 minuta: \nID: {0} \nBroj telefona: {1} \nPozvani broj: {2} \n",
//   document.ID_telefon, document.BrojTelefona, document.Pozivi.PozvaniBroj));
//// DELETE - jedan telefon koji prolazi filter 
////col_telefon.DeleteOne(telefonFilter);

//-------------------------------------- KOLEKCIJA TELEFON --------------------------------------
#endregion



#region ZAPOSLENIK - CRUD
//-------------------------------------- KOLEKCIJA ZAPOSLENIK --------------------------------------

// READ - ispis svih zaposlenika iz baze podataka  
//col_zaposlenik.Find(x => 1 == 1)
//    .SortByDescending(x => x.ID_zaposlenik)
//    .ForEachAsync<Zaposlenik>(x => Console.WriteLine(" ISPIS ZAPOSLENIKA : \n{0} {1} {2} {3}",
//            x.ID_zaposlenik, x.ime, x.prezime, x.kontakt.mail));

//-------------------------------------- KOLEKCIJA ZAPOSLENIK --------------------------------------
#endregion



#region SOBA 
//-------------------------------------- KOLEKCIJA SOBA --------------------------------------

// READ - ispis svih soba iz baze podataka  
//col_soba.Find(x => 1 == 1)
//    .SortByDescending(x => x.ID_soba)
//    .ForEachAsync<Soba>(x => Console.WriteLine(" ISPIS SOBA : \nID: {0} Kat: {1} Broj sobe: {2} Cijena sobe: {3}",
//            x.ID_soba, x.kat, x.broj_sobe, x.cijena_sobe));


// UPDATE - pronaći prvu sobu koja je na 1.katu i njen broj postaviti na 10 , a kat a 5
//var update = Builders<Soba>.Update
//    .Set(x => x.broj_sobe, 10)
//    .Set(x => x.kat, 5);
//var result = col_soba.FindOneAndUpdate<Soba>(x => x.kat == 1, update);
//if (result != null)
//{
//    Console.WriteLine(result.ToString());
//    Console.WriteLine("UPDATE uspješno izvršen!");
//}
//else
//{
//    Console.WriteLine("Ne postoji traženi dokument za update.");
//}


// UPDATE - Svaka soba je dobila jacuzzi - u niz svojstvo dodati novo svojstvo 
//var builder1 = Builders<Soba>.Filter;
//var builder = Builders<Soba>.Update;
//var filter_empty = builder1.Empty; //dohvaća sve sobe
//var push = builder.Push(u => u.svojstvo, "Jacuzzi"); //dodaje novo svojstvo u niz svojstvo
//var cursor = col_soba.UpdateMany(filter_empty, push);


// UPDATE - Svaka soba na 2.katu ima balkon s pogledom na more - u niz svojstvo dodati novo svojstvo 
var builder1 = Builders<Soba>.Filter;
var builder = Builders<Soba>.Update;
var filter_sobe_2kat = builder1.Eq(u => u.kat, 2); //dohvaća sobe na 2.katu 
var push = builder.Push(u => u.svojstvo, "Balkon s pogledom na more"); //dodaje novo svojstvo u niz svojstvo
var cursor = col_soba.UpdateMany(filter_sobe_2kat, push);

// 

//-------------------------------------- KOLEKCIJA ZAPOSLENIK --------------------------------------
#endregion



#region HOTEL
//-------------------------------------- KOLEKCIJA HOTEL --------------------------------------

// READ - detalji o hotelu - ZASTO NE RADI ???
//col_hotel.Find(x => 1 == 1)
//    .ForEachAsync<Hotel>(x => Console.WriteLine("Detalji o hotelu : \nNaziv: {0} \nZvjezdice: {1} \nAdresa: {2} \nE-mail: {3}",
//            x.Naziv, x.Zvjezdice, x.Adresa, x.kontakt.mail));

//-------------------------------------- KOLEKCIJA HOTEL --------------------------------------
#endregion



#region DROP
//Console.WriteLine(">>> Brisanje kolekcije pozivi");
//database.DropCollection("pozivi");
#endregion

Console.WriteLine("<ENTER> za kraj");
Console.ReadLine();
