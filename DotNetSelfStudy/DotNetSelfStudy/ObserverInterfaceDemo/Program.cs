
using System;
using System.Collections.Generic;

// Observer Interface
interface ISubscriber
{
    void Notify(string videoName);
}

// Subject Interface
interface IChannel
{
    void Subscribe(ISubscriber subscriber);
    void Unsubscribe(ISubscriber subscriber);
    void UploadVideo(string videoName);
}

// Concrete Subject
class YouTubeChannel : IChannel
{
    private List<ISubscriber> subscribers =
        new List<ISubscriber>();

    public void Subscribe(ISubscriber subscriber)
    {
        subscribers.Add(subscriber);
        Console.WriteLine("Subscriber added.");
    }

    public void Unsubscribe(ISubscriber subscriber)
    {
        subscribers.Remove(subscriber);
        Console.WriteLine("Subscriber removed.");
    }

    public void UploadVideo(string videoName)
    {
        Console.WriteLine("\nNew video uploaded: " + videoName);

        foreach (ISubscriber subscriber in subscribers)
        {
            subscriber.Notify(videoName);
        }
    }
}

// Concrete Observer 1
class StudentSubscriber : ISubscriber
{
    public void Notify(string videoName)
    {
        Console.WriteLine(
            "Student received notification: " + videoName);
    }
}

// Concrete Observer 2
class TeacherSubscriber : ISubscriber
{
    public void Notify(string videoName)
    {
        Console.WriteLine(
            "Teacher received notification: " + videoName);
    }
}

class Program
{
    static void Main(string[] args)
    {
        YouTubeChannel channel = new YouTubeChannel();

        StudentSubscriber student = new StudentSubscriber();
        TeacherSubscriber teacher = new TeacherSubscriber();

        // Subscribe
        channel.Subscribe(student);
        channel.Subscribe(teacher);

        // Upload video
        channel.UploadVideo("Learn C# Observer Pattern");

        // Unsubscribe student
        channel.Unsubscribe(student);

        // Upload another video
        channel.UploadVideo("Learn ASP.NET Core MVC");

        Console.ReadLine();
    }
}
