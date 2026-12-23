using Microsoft.AspNetCore.Mvc;
using FourthTaskItransition.LogicGame;
using System.Runtime.CompilerServices;

namespace FourthTaskItransition.controllers
{
    public class ButtonControllers : Controller
    {
        
        public ButtonControllers()
        {
            
        }

        public async Task<GameObjects> GetPlayerObject(string? action)
        {
            if (action == "stone")
            {
                return GameObjects.Stone;
            }
            else if (action == "sheath")
            {
                return GameObjects.Sheath;
            }
            else 
            {
                return GameObjects.Paper;
            }  
        }
    }
}
