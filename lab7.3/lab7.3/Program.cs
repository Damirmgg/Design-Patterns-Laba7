using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface IMediator
{
    void Send(string msg, Colleague colleague);
}
public abstract class Colleague
{
    protected IMediator mediator;
    public Colleague(IMediator mediator)
    {
        this.mediator = mediator;
    }
    public abstract void Notify(string msg);
}
public class ChatMediator : IMediator
{
    private List<Colleague> colleagues;
    public ChatMediator()
    {
        colleagues = new List<Colleague>();
    }
    public void AddColleague(Colleague colleague)
    {
        colleagues.Add(colleague);
    }
    public void Send(string msg, Colleague sender)
    {
        foreach(var c in colleagues)
        {
            if(sender != c)
            {
                c.Notify(msg);
            }
        }
    }
}
public class User : Colleague
{
    private string name;
    public User(IMediator mediator, string name) : base(mediator)
    {
        this.name = name;
    }
    public void Send(string msg)
    {
        Console.WriteLine($"{name} is sending message: {msg}");
        mediator.Send(msg, this);
    }
    public override void Notify(string msg)
    {
        Console.WriteLine($"{name} received message: {msg}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        ChatMediator mediator = new ChatMediator();
        User user1 = new User(mediator, "Diana");
        User user2 = new User(mediator, "Bruce");
        User user3 = new User(mediator, "Clark");

        mediator.AddColleague(user1);
        mediator.AddColleague(user2);
        mediator.AddColleague(user3);
        user1.Send("Hello, everyone!");
        user2.Send("Hi, Diana!");
        user3.Send("Hi");
    }
}