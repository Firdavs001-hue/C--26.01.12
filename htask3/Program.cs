using htask3;

User user1 = new User("Firdavs", "Khudoyorov", "firdavs2000", "fed2026!");

user1.Login("firdavs2000", "fed2026!");

string s = user1.GetFullInfo();
Console.Write(s);