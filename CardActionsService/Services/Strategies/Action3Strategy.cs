namespace CardActionsService.Services.Strategies
{
    public class Action3Strategy(HttpClient httpClient) : ActionStrategyBase(httpClient)
    {
        public override string ActionName => "Action3";
    }
}
