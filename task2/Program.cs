using task2;

// post 1
Console.WriteLine("==========post 1=========");
Post post1 = new Post();
post1.Text = "my first post";
post1.AddLike();
post1.AddLike();
post1.AddComment("You are the best");
post1.AddComment("Lev");
post1.AddComment("Hahaha");
post1.GetInfo();

// post 2
Console.WriteLine("==========post 2=========");
Post post2 = new Post();
post2.Text = "football";
post2.AddLike();
post2.AddLike();
post2.AddLike();
post2.AddLike();
post2.AddLike();
post2.AddLike();
post2.AddLike();
post2.GetInfo();