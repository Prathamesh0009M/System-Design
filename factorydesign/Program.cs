interface INotification
{
    public void send(string message);
}

class EmailNotification : INotification
{
    public void send(string message)
    {
        Console.WriteLine("Sending Email... " + message);
    }
}

class SMSNotification : INotification
{
    public void send(string message)
    {
        Console.WriteLine("Sending SMS... " + message);
    }
}


interface INotificationFactory
{
    INotification createNotifications();
}

class EmailFactory : INotificationFactory
{
    public INotification createNotifications()
    {
        return new EmailNotification();
    }
}

class SMSFactory : INotificationFactory
{
    public INotification createNotifications()
    {
        return new SMSNotification();
    }
}

class Client
{
    private INotification notifications;

    public Client(INotificationFactory factory)
    {
        notifications = factory.createNotifications();
    }

    public INotification GetNotification()
    {
        return notifications;
    }
}

class App
{
    public static void Main()
    {
        INotificationFactory emailFactory =  new EmailFactory();

        Client emailClient = new Client(emailFactory);

        emailClient.GetNotification().send("Hello from prathamesh");

    }
}






