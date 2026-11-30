namespace CardActionsService.Services.Strategies
{
    public class Action1Strategy(HttpClient httpClient) : ActionStrategyBase(httpClient)
    {
        public override string ActionName => "Action1";        
    }
}
