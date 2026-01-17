using htask1;

Rectangle rectangle1 = new Rectangle();
Console.Write("Inter thr color of rectengle: ");
rectangle1.Color = Console.ReadLine();

Console.Write("Inter thr width of rectengle: ");
rectangle1.Width = Convert.ToDecimal(Console.ReadLine());

Console.Write("Inter thr height of rectengle: ");
rectangle1.Height = Convert.ToDecimal(Console.ReadLine());

rectangle1.GetPerimetr();
rectangle1.GetArea();


