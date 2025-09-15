        Post myPost = new Post("", 0, new string[0]);
        myPost.SetPost("Ato post");
        myPost.AddLike();
        myPost.AddLike();
        myPost.AddComment("Super");
        myPost.AddComment("Zur");
        Console.WriteLine(myPost.GetInfo());
    
