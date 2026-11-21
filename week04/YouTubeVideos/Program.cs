using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create the first video
        Video video1 = new Video("Learn Programming", "Code Academy", 600);

        video1.AddComment(new Comment("Prince", "Great tutorial!"));
        video1.AddComment(new Comment("Alex", "Very useful lesson."));
        video1.AddComment(new Comment("Sarah", "I learned a lot."));

        // Create the second video
        Video video2 = new Video("Introduction to Python", "Programming World", 900);

        video2.AddComment(new Comment("John", "Python is easy to learn."));
        video2.AddComment(new Comment("Mary", "Thanks for this video."));
        video2.AddComment(new Comment("David", "Excellent explanation!"));

        // Create the third video
        Video video3 = new Video("HTML and CSS Tutorial", "Web Developer", 1200);

        video3.AddComment(new Comment("Alice", "This helped me build my first page."));
        video3.AddComment(new Comment("Peter", "Very clear explanation."));
        video3.AddComment(new Comment("James", "I want more tutorials like this."));

        // store videos in a list
        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        // Display videos and comments
        foreach (Video video in videos)
        {
            Console.WriteLine("------------------------------------");
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLength()} seconds");
            Console.WriteLine($"Comments: {video.GetCommentCount()}");

            Console.WriteLine("Comments:");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"- {comment.GetCommenterName()}: {comment.GetText()}");
            }

            Console.WriteLine();
        }
    }
}