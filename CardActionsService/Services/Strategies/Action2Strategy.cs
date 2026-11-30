namespace CardActionsService.Services.Strategies
{
    public class Action2Strategy(HttpClient httpClient) : ActionStrategyBase(httpClient)
    {
        public override string ActionName => "Action2";
    }
}
