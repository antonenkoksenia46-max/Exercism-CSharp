using System;

public class BankAccount
{
    private readonly object _lock = new object();
    private decimal _balance;
    private bool _isOpen;

    public void Open()
    {
        lock (_lock)
        {
            if (_isOpen)
                throw new InvalidOperationException("Account is already open.");
            _isOpen = true;
            _balance = 0;
        }
    }

    public void Close()
    {
        lock (_lock)
        {
            if (!_isOpen)
                throw new InvalidOperationException("Account is not open.");
            _isOpen = false;
        }
    }

    public decimal Balance
    {
        get
        {
            lock (_lock)
            {
                if (!_isOpen)
                    throw new InvalidOperationException("Account is closed.");
                return _balance;
            }
        }
    }

    // Покласти гроші
    public void Deposit(decimal amount)
    {
        lock (_lock)
        {
            if (!_isOpen)
                throw new InvalidOperationException("Account is closed.");
            if (amount <= 0)
                throw new InvalidOperationException("Deposit must be positive.");
            _balance += amount;
        }
    }

    // Зняти гроші
    public void Withdraw(decimal amount)
    {
        lock (_lock)
        {
            if (!_isOpen)
                throw new InvalidOperationException("Account is closed.");
            if (amount <= 0)
                throw new InvalidOperationException("Withdrawal must be positive.");
            if (amount > _balance)
                throw new InvalidOperationException("Insufficient funds.");
            _balance -= amount;
        }
    }
}