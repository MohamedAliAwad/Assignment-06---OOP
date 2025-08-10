using Assignment_06___OOP.Ex01;
using Assignment_06___OOP.Ex02;
using Assignment_06___OOP.Ex03;

#region First Project
//Console.WriteLine("Enter the coordinates for Point 1 (X Y Z):");
//int x;
//int y;
//int z;
//int.TryParse(Console.ReadLine(), out x);
//int.TryParse(Console.ReadLine(), out y);
//int.TryParse(Console.ReadLine(), out z);
//_3DPoint? point1 = new _3DPoint(x, y, z);
//Console.WriteLine("Enter the coordinates for Point 2 (X Y Z):");
//int.TryParse(Console.ReadLine(), out x);
//int.TryParse(Console.ReadLine(), out y);
//int.TryParse(Console.ReadLine(), out z);
//_3DPoint? point2 = new _3DPoint(x, y, z);
//if (point1 == point2)
//{
//    Console.WriteLine("The points are equal.");
//}
//else
//{
//    Console.WriteLine("The points are not equal.");
//}

//Console.WriteLine(point1.ToString());
//Console.WriteLine(point2);

//_3DPoint[] points = new _3DPoint[5];
//for (int i = 0; i < points.Length; i++)
//{
//    Console.WriteLine($"Enter the coordinates for Point {i + 1} (X Y Z):");
//    int.TryParse(Console.ReadLine(), out x);
//    int.TryParse(Console.ReadLine(), out y);
//    int.TryParse(Console.ReadLine(), out z);
//    points[i] = new _3DPoint(x, y, z);
//}
//Array.Sort(points);
//Console.WriteLine("Sorted Points:");
//foreach (var point in points)
//{
//    Console.WriteLine(point);
//}
//point1 = (_3DPoint)point2.Clone();
//Console.WriteLine(point1);

#endregion

#region Second Project
//Console.WriteLine(Maths.Add(4,3));
//Console.WriteLine(Maths.Subtract(4, 3));
//Console.WriteLine(Maths.Multiply(4, 3));
//Console.WriteLine(Maths.Divide(4, 3));

#endregion

#region Third Project
User user = new RegularUser();
user.UserName = "Mohamed Ali";
user.GetDiscount(100, 2); // RegularUser gets a percentage discount

User user1 = new PremiumUser();
user1.UserName = "Ahmed Ali";
user1.GetDiscount(100, 2); // PremiumUser gets a Fixed discount

User user2 = new GuestUser();
user2.UserName = "Osama Ali";
user2.GetDiscount(100, 2); // GuestUser gets no discount


#endregion