class Post
{
    public string Text;
    public int Likes;
    public string[] Comments;
    public Post(string text, int likes, string[] comments)
    {
        Text = text;
        Likes = likes;
        Comments = comments;
    }
    public void SetPost(string Text)
    {
        this.Text = Text;
    }
    public void AddLike()
    {
        Likes++;
    }
    public void AddComment(string comment)
    {
    var commentsList = new List<string>(Comments);
    commentsList.Add(comment);
    Comments = commentsList.ToArray();
    }
    public string GetInfo()
    {
        return $"text: {Text}\nLikes: {Likes}\nComentaria: {string.Join(", ", Comments)}";
    }
}
