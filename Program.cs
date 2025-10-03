// Car car1 = new Car("Brand1", "Model1");
// Car car2 = new Car("Brand2", "Model2");

// car1.Drive();
// car2.Drive();

// Circle circle = new Circle(12);
// circle.Area();

// Rectangle rectangle = new Rectangle(5, 10);
// rectangle.Area();

//TASK3
// System.Console.WriteLine("Enter a number: ");

// try
// {
//     int input = int.Parse(Console.ReadLine());
// }
// catch(FormatException ex)
// {

//     System.Console.WriteLine("Invalid input,please enter a number!");
// }

//Task4
// void GetOrderStatus(OrderStatus orderStatus)
// {
//     switch (orderStatus)
//     {
//         case OrderStatus.Pending:
//             System.Console.WriteLine("Status Pending.");
//             break;
//         case OrderStatus.Delivered:
//             System.Console.WriteLine("Status Delivered.");
//             break;
//         case OrderStatus.Processing:
//             System.Console.WriteLine("Status Processing.");
//             break;
//         case OrderStatus.Shipped:
//             System.Console.WriteLine("Status Shipped.");
//             break;
//         default:
//             System.Console.WriteLine("asdf");
//             break;
//     }
// }

// GetOrderStatus(OrderStatus.Pending);

//Task5
BankAccount bankAccount = new BankAccount(12, 1000, AccountType.Savings);
bankAccount.Withdraw(200);
BankAccount bankAccount1 = new BankAccount(13, 1200, AccountType.Checking);
bankAccount1.Withdraw(150);