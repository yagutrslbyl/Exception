using ConsoleApp5;

BankAccount acc = new BankAccount("Yaqut", 1000);
acc.Deposit(100);
Console.WriteLine(acc.Withdraw(10));
//acc.Deposit(-19);
//acc.Withdraw(2000);
acc.ShowBalance();
