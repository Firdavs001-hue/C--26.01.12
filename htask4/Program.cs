using htask4;

Country country1 = new Country();

country1._name = "Tajikistan";
country1.SetCapital("Dushanbe");
country1.SetOfficialLenguage("tajik");
country1.SetPopulation(10000000);

Console.WriteLine($"{country1.GetCapital()}. {country1.GetPopulation()}. {country1.GetOfficialLenguage()}");
country1.GetCapital();
country1.GetPopulation();
country1.GetOfficialLenguage();

