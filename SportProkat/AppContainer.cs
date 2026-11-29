using SportProkat.Data;
using SportProkat.Models;
using SportProkat.Services;

namespace SportProkat;

public class AppContainer
{
    public AppSettings Settings { get; } = AppSettings.Load();
    public UserSession User { get; } = new();
    public Database Db
    {
        get;
    }
    public Repository Store
    {
        get;
    }
    public AuthService Auth
    {
        get;
    }
    public RentalService Rentals
    {
        get;
    }
    public AccountService Accounts
    {
        get;
    }
    public AppContainer()
    {
        Db = new Database(Settings, User);
        Store = new Repository(Db, User);
        Auth = new AuthService(Db, Settings, User);
        Rentals = new RentalService(Db, User);
        Accounts = new AccountService(Db, User);
    }
}
