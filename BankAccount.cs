namespace Uni_Lesson_3
{
    // Demonstrates encapsulation and abstraction
    public class BankAccount
    {
        // Private fields - data hiding
        private decimal _balance;
        private readonly string _accountNumber;
        private readonly string _ownerName;

        // Public properties
        public string AccountNumber => _accountNumber;
        public string OwnerName => _ownerName;
        
        // Read-only property exposing private field
        public decimal Balance => _balance;

        // Constructor
        public BankAccount(string accountNumber, string ownerName, decimal initialBalance)
        {
            _accountNumber = accountNumber;
            _ownerName = ownerName;
            _balance = initialBalance >= 0 ? initialBalance : 0;
        }

        // Public methods - controlled access to private data
        public bool Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be positive.");
                return false;
            }

            _balance += amount;
            Console.WriteLine($"Deposited: ${amount:F2}. New balance: ${_balance:F2}");
            return true;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be positive.");
                return false;
            }

            if (amount > _balance)
            {
                Console.WriteLine("Insufficient funds.");
                return false;
            }

            _balance -= amount;
            Console.WriteLine($"Withdrawn: ${amount:F2}. New balance: ${_balance:F2}");
            return true;
        }

        public void DisplayAccountInfo()
        {
            Console.WriteLine($"\nAccount: {AccountNumber}");
            Console.WriteLine($"Owner: {OwnerName}");
            Console.WriteLine($"Balance: ${Balance:F2}");
        }
    }

    // Derived class - demonstrates inheritance
    public class SavingsAccount : BankAccount
    {
        public decimal InterestRate { get; set; }

        public SavingsAccount(string accountNumber, string ownerName, decimal initialBalance, decimal interestRate)
            : base(accountNumber, ownerName, initialBalance)
        {
            InterestRate = interestRate;
        }

        public void ApplyInterest()
        {
            decimal interest = Balance * InterestRate;
            Deposit(interest);
            Console.WriteLine($"Interest applied at {InterestRate:P2} rate.");
        }
    }
}