namespace labwork_3
{
	internal class Program
	{
		static void Main(string[] args)
		{
			EntrantRepository repository = new EntrantRepository("entrants.json");
			TournamentManager manager = new TournamentManager(repository);
			TournamentApp app = new TournamentApp(manager);
			app.Run();
		}
	}
}