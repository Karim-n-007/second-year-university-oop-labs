using Atm.Application.Abstractions.Persistence;
using Atm.Application.Abstractions.Persistence.Repositories;
using Atm.Application.Authorization;
using Atm.Application.Contracts.Accounts.Operations;
using Atm.Application.Services;
using Atm.Domain.Accounts;
using Atm.Domain.Operations;
using Atm.Domain.Sessions;
using Atm.Domain.ValueObjects;
using Xunit;
using Xunit.Sdk;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests;

public class AtmTests
{
    [Fact]
    public void WithdrawWhenBalanceIsEnoughShouldSaveAccountWithUpdatedBalance()
    {
        var sessionGuid = Guid.NewGuid();
        var sessionKey = new SessionKey(sessionGuid);

        var accountNumber = new AccountNumber("1234");
        var pinCode = new PinCode("1234");
        var initialBalance = new Money(1000m);

        var account = new Account(accountNumber, pinCode, initialBalance);
        var session = new Session(sessionKey, SessionType.User, accountNumber);

        var accountRepository = new FakeAccountRepository(account);
        var sessionRepository = new FakeSessionRepository(session);
        var operationRepository = new FakeOperationRepository();

        var context = new FakePersistenceContext(accountRepository, sessionRepository, operationRepository);
        var clock = new FixedClock(new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero));

        var authorizer = new SessionAuthorizer(context);
        var service = new AccountService(context, clock, authorizer);

        var request = new Withdraw.Request(sessionGuid, 200m);

        Withdraw.Response response = service.Withdraw(request);

        Assert.IsType<Withdraw.Response.Success>(response);

        Assert.Equal(1, accountRepository.UpdateCallCount);

        if (accountRepository.LastUpdatedAccount is null)
            throw new XunitException("Expected account to be saved, but LastUpdatedAccount is null.");

        Account updatedAccount = accountRepository.LastUpdatedAccount;
        Assert.Equal(800m, updatedAccount.Balance.Value);
    }

    [Fact]
    public void WithdrawWhenBalanceIsNotEnoughShouldReturnErrorAndNotSaveAccount()
    {
        var sessionGuid = Guid.NewGuid();
        var sessionKey = new SessionKey(sessionGuid);

        var accountNumber = new AccountNumber("1234");
        var pinCode = new PinCode("1234");
        var initialBalance = new Money(100m);

        var account = new Account(accountNumber, pinCode, initialBalance);
        var session = new Session(sessionKey, SessionType.User, accountNumber);

        var accountRepository = new FakeAccountRepository(account);
        var sessionRepository = new FakeSessionRepository(session);
        var operationRepository = new FakeOperationRepository();

        var context = new FakePersistenceContext(accountRepository, sessionRepository, operationRepository);
        var clock = new FixedClock(new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero));

        var authorizer = new SessionAuthorizer(context);
        var service = new AccountService(context, clock, authorizer);

        var request = new Withdraw.Request(sessionGuid, 200m);

        Withdraw.Response response = service.Withdraw(request);

        Withdraw.Response.Failure failure = Assert.IsType<Withdraw.Response.Failure>(response);

        Assert.False(string.IsNullOrWhiteSpace(failure.Message));
        Assert.Equal(100m, account.Balance.Value);
        Assert.Equal(0, accountRepository.UpdateCallCount);
    }

    [Fact]
    public void DepositShouldSaveAccountWithUpdatedBalance()
    {
        var sessionGuid = Guid.NewGuid();
        var sessionKey = new SessionKey(sessionGuid);

        var accountNumber = new AccountNumber("1234");
        var pinCode = new PinCode("1234");
        var initialBalance = new Money(100m);

        var account = new Account(accountNumber, pinCode, initialBalance);
        var session = new Session(sessionKey, SessionType.User, accountNumber);

        var accountRepository = new FakeAccountRepository(account);
        var sessionRepository = new FakeSessionRepository(session);
        var operationRepository = new FakeOperationRepository();

        var context = new FakePersistenceContext(accountRepository, sessionRepository, operationRepository);
        var clock = new FixedClock(new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero));

        var authorizer = new SessionAuthorizer(context);
        var service = new AccountService(context, clock, authorizer);

        var request = new Deposit.Request(sessionGuid, 50m);

        Deposit.Response response = service.Deposit(request);

        Assert.IsType<Deposit.Response.Success>(response);

        Assert.Equal(1, accountRepository.UpdateCallCount);

        if (accountRepository.LastUpdatedAccount is null)
            throw new XunitException("Expected account to be saved, but LastUpdatedAccount is null.");

        Account updatedAccount = accountRepository.LastUpdatedAccount;
        Assert.Equal(150m, updatedAccount.Balance.Value);
    }

    private sealed class FakePersistenceContext : IPersistenceContext
    {
        public FakePersistenceContext(
            IAccountRepository accounts,
            ISessionRepository sessions,
            IOperationRepository operations)
        {
            Accounts = accounts;
            Sessions = sessions;
            Operations = operations;
        }

        public IAccountRepository Accounts { get; }

        public ISessionRepository Sessions { get; }

        public IOperationRepository Operations { get; }
    }

    private sealed class FakeAccountRepository : IAccountRepository
    {
        private readonly Account _account;

        public FakeAccountRepository(Account account)
        {
            _account = account;
        }

        public int UpdateCallCount { get; private set; }

        public Account? LastUpdatedAccount { get; private set; }

        public Account Add(Account account)
        {
            return account;
        }

        public Account? Find(AccountNumber number)
        {
            if (_account.Number.Value == number.Value)
                return _account;

            return null;
        }

        public void Update(Account account)
        {
            UpdateCallCount++;
            LastUpdatedAccount = account;
        }
    }

    private sealed class FakeSessionRepository : ISessionRepository
    {
        private readonly Session _session;

        public FakeSessionRepository(Session session)
        {
            _session = session;
        }

        public void Add(Session session)
        {
        }

        public Session? Find(SessionKey key)
        {
            if (_session.Key.Value == key.Value)
                return _session;

            return null;
        }
    }

    private sealed class FakeOperationRepository : IOperationRepository
    {
        public int AddCallCount { get; private set; }

        public void Add(OperationRecord operation)
        {
            AddCallCount++;
        }

        public OperationRecord[] GetByAccount(AccountNumber accountNumber)
        {
            return [];
        }
    }

    private sealed class FixedClock : Atm.Application.Abstractions.Time.IClock
    {
        public FixedClock(DateTimeOffset now)
        {
            Now = now;
        }

        public DateTimeOffset Now { get; }
    }
}
