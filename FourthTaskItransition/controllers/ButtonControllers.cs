namespace FourthTaskItransition.controllers
{
    public class ButtonControllers
    {
        public ButtonControllers() { }

        public async Task<string> GetPlayerObject(string? action)
        {
            return action ?? "";
        }
    }
}