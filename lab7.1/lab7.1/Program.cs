using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface ICommand
{
    void Execute();
    void Undo();
}
public class Light
{
    public void On()
    {
        Console.WriteLine("The light is on");
    }
    public void Off()
    {
        Console.WriteLine("The light is off");
    }
}
public class LightOnCommand : ICommand
{
    Light light;
    public LightOnCommand(Light l)
    {
        light = l;
    }
    public void Execute()
    {
        light.On();
    }
    public void Undo()
    {
        light.Off();
    }
}
public class LightOffCommand : ICommand
{
    Light light;
    public LightOffCommand(Light l)
    {
        light = l;
    }
    public void Execute()
    {
        light.Off();
    }
    public void Undo()
    {
        light.On();
    }
}
public class TV
{
    public void On()
    {
        Console.WriteLine("The TV is on");
    }
    public void Off()
    {
        Console.WriteLine("The TV is off");
    }
}
public class TVOnCommand : ICommand
{
    TV tv;
    public TVOnCommand(TV t)
    {
        tv = t;
    }
    public void Execute()
    {
        tv.On();
    }
    public void Undo()
    {
        tv.Off();
    }
}
public class TVOffCommand : ICommand
{
    TV tv;
    public TVOffCommand(TV t)
    {
        tv = t;
    }
    public void Execute()
    {
        tv.Off();
    }
    public void Undo()
    {
        tv.On();
    }
}
public class Pult
{
    ICommand oncommand;
    ICommand offcommand;
    public void SetCommand(ICommand on, ICommand off)
    {
        oncommand = on;
        offcommand = off;
    }
    public void PressOnButton()
    {
        oncommand.Execute();
    }
    public void PressOffButton()
    {
        offcommand.Execute();
    }
    public void PressUndoButton()
    {
        oncommand.Undo();
    }
}
class Program
{
    static void Main(string[] args)
    {
        TV tv = new TV();
        Light light = new Light();
        ICommand lighton = new LightOnCommand(light);
        ICommand lightoff = new LightOffCommand(light);

        ICommand tvon = new TVOnCommand(tv);
        ICommand tvoff = new TVOffCommand(tv);

        Pult pult = new Pult();
        pult.SetCommand(lighton, lightoff);
        pult.PressOnButton();
        pult.PressOffButton();
        pult.PressUndoButton();
        pult.SetCommand(tvon, tvoff);
        pult.PressOnButton();
        pult.PressUndoButton();
    }
}