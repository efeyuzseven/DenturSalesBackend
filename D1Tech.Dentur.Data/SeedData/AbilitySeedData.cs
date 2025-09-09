
using D1Tech.Dentur.Entities.Concretes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace D1Tech.Dentur.Data.SeedData
{
    public class AbilitySeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider, AppDbContext context)
        {
            string[] abilities = {

                //Rezarvasyon
                "Rezarvasyon.YeniEkle",
         
             
                
            };
            foreach (var ability in abilities)
            {
                if (!await context.Abilities.AnyAsync(a => a.Name == ability))
                {
                    await CreateAbility(context, ability);
                }
            }
            await context.SaveChangesAsync();
        }
        private static async Task CreateAbility(AppDbContext context, string name)
        {
            var ability = new Ability { Name = name, Description = $"{name} yetkisi" };
            await context.Abilities.AddAsync(ability);
        }
    }
}