using FourthTaskItransition.LogicGame;

namespace FourthTaskItransition.controllers
{
    public class ButtonControllers
    {
        public ButtonControllers() { }

        public async Task<string> GetPlayerObject(string? action)
        {
            if (action == "stone")
            {
                return "stone";
            }
            else if (action == "sheath")
            {
                return "sheath";
            }
            else
            {
                return "paper";
            }
        }
    }
}