using System.Runtime.CompilerServices;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video("How to Backflip", "Steve", 300);

        Comment comment1 = new Comment("Jared", "I broke my neck.");
        Comment comment2 = new Comment("Michael", "This video is way too short.");
        Comment comment3 = new Comment("FlipperMan3", "your form is terrible bro");
        
        video1.AddComment(comment1);
        video1.AddComment(comment2);
        video1.AddComment(comment3);

        Video video2 = new Video("RANKING EVERY CHEESE", "CHEDDAR-GOBLIN", 7000);

        Comment comment4 = new Comment("forger10", "i agree with the s-tier pepper jack");
        Comment comment5 = new Comment("BOB", "You forgot gouda. rookie mistake");
        Comment comment6 = new Comment("Mr. Beast", "Should we collab, cheese man?");
        
        video2.AddComment(comment4);
        video2.AddComment(comment5);
        video2.AddComment(comment6);

        Video video3 = new Video("Sophisticated Orangutans", "The Nature Noob", 75);

        Comment comment7 = new Comment("SpicySpiff", "yo these red monkey dudes are hilarious");
        Comment comment8 = new Comment("Neil deGrasse Tyson", "Actually, orangutans are much more intelligent then they let on.");
        Comment comment9 = new Comment("larry", "ur moms an oragnutang");
        
        video3.AddComment(comment7);
        video3.AddComment(comment8);
        video3.AddComment(comment9);

        List<Video> videos = new List<Video>();
        {
            videos.Add(video1);
            videos.Add(video2);
            videos.Add(video3);
        }

        foreach (Video video in videos)
        {
            Console.WriteLine();
            Console.WriteLine($"Video title: {video.GetTitle()} | Author: {video.GetAuthor()} | Length: {video.GetLength()} minutes");
            Console.WriteLine($"Comments: {video.CountComments()}");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine(comment.GetCommentInfo());
            }
        }
    }
}