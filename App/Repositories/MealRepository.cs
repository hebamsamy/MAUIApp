using App.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repositories
{
    public class MealRepository
    {
        private static List<Meal> Meals { get; set; }= new List<Meal>
            {
                new Meal { Id = 1, Name = "Spaghetti Bolognese", Description = "Classic Italian pasta dish with rich meat sauce.", Price = 12.99m,  },
                new Meal { Id = 2, Name = "Chicken Caesar Salad", Description = "Crisp romaine lettuce with grilled chicken, croutons, and Caesar dressing.", Price = 10.99m, },
                new Meal { Id = 3, Name = "Margherita Pizza", Description = "Traditional pizza with fresh tomatoes, mozzarella cheese, and basil.", Price = 14.99m,  },
                new Meal { Id = 4, Name = "Beef Tacos", Description = "Soft tortillas filled with seasoned beef, lettuce, cheese, and salsa.", Price = 9.99m,  },
                new Meal { Id = 5, Name = "Vegetable Stir-Fry", Description = "A colorful mix of vegetables sautéed in a savory sauce.", Price = 11.99m,  },

            };
        


        public static List<Meal> GetAll() { 
            return Meals;
        }
        public static Meal Get(int id) { 
            return Meals.FirstOrDefault(m => m.Id == id);
        }
    }
}
