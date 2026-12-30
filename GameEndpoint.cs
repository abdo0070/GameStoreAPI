public static class GameEndpoint
{
    public static void CreateGameEndpoints(this WebApplication app)
    {

        var games = new List<Games>()
            {
    new Games{Id=1,Name="GTA",Release=DateTime.Today,Downloads=30},
    new Games{Id=2,Name="FIFA",Release=DateTime.Today,Downloads=15},
        };
        const string GAMEENDPOINT = "/games";
        var gameGroup = app.MapGroup(GAMEENDPOINT);
        // Games get 
        gameGroup.MapGet("/", () =>
        {
            return Results.Ok(games);
        });
        // get single game 
        gameGroup.MapGet("/{id}", (int id) =>
        {
            return games.Find((g) => g.Id == id);
        });
        // create 
        gameGroup.MapPost("/",(CreateGameDto newGame) =>
        {
            games.Add(new Games{Id=games.Count+1,Downloads=newGame.Downloads,Release=newGame.Release});
            return Results.Created();
        });
        // delete

        // update
    }
}