public class CreateGameDto
{
    public string Name {get;set;}
    public int Downloads {get;set;}
    public DateTime Release {get;set;} = DateTime.Now;
};