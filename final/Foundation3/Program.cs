using System;

class Program
{
    static void Main(string[] args)
    {
        Address lectureAddress = new Address("1777 Cheese Road, New York City, NY");
        Address receptionAddress = new Address("2200 North Scissor Street, San Francisco, CA");
        Address gatheringAddress = new Address("67 Platypus Way, Salt Lake City, UT");


        Lecture lecture = new Lecture(
            "TED Talk",
            "A speech on how dolphins are secretly robots.",
            "3/14/2027",
            "4:30 PM",
            lectureAddress,
            "President Donald Trump",
            5000
        );

        Reception reception = new Reception(
            "Worm Wedding",
            "A wedding party for two worms",
            "9/10/2026",
            "3:00 AM",
            receptionAddress,
            "WormSchlopps@gmail.com"
        );


        OutdoorGathering gathering = new OutdoorGathering(
            "Annual Sock Festival",
            "A yearly celebration of all things socks.",
            "1/1/2028",
            "10:00 AM",
            gatheringAddress,
            "Overcast and stormy"
        );


        Console.WriteLine($"\nStandard Lecture Details:   {lecture.GetStandardDetails()}");
        Console.WriteLine($"Standard Reception Details:   {reception.GetStandardDetails()}");
        Console.WriteLine($"Standard Outdoor Gathering Details:   {gathering.GetStandardDetails()}\n");

        Console.WriteLine($"Full Lecture Details:   {lecture.GetFullDetails()}");
        Console.WriteLine($"Full Reception Details:   {reception.GetFullDetails()}");
        Console.WriteLine($"Full Outdoor Gathering Details:   {gathering.GetFullDetails()}\n");

        Console.WriteLine($"Short Lecture Description:   {lecture.GetShortDescription()}");
        Console.WriteLine($"Short Reception Description:   {reception.GetShortDescription()}");
        Console.WriteLine($"Short Outdoor Gathering Description:   {gathering.GetShortDescription()}\n");
    }
}