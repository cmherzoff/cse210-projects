public class Comment
{
    private string _commentText;
    private string _commenterName;

    public Comment(string name, string text)
    {
        _commenterName = name;
        _commentText = text;
    }

    public string GetCommentInfo()
    {
        return $"{_commenterName}: {_commentText}";
    }
}