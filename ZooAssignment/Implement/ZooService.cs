using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Xml.Linq;
using ZooAssignment.Definition;
using ZooAssignment.Models;

namespace ZooAssignment.Implement
{
    public class ZooService : IZooService
    {
        FoodPrices foodPrice = LoadFoodPrice();
        List<AnimalDiet> animalDiet = LoadAnimalDiet();
        public double CalculateCost(string Species, double animalWeight)
        {            
            AnimalDiet dietChoice = animalDiet.First(x => x.Species == Species);
            double foodNeeded = animalWeight * dietChoice.Rate;
            double cost = 0;

            switch (dietChoice.Diet)
            {
                case "meat":
                    cost = foodNeeded * foodPrice.MeatPrice;
                    break;
                case "fruit":
                    cost = foodNeeded * foodPrice.FruitPrice;
                    break;
                case "both":
                    double meatNeeded = foodNeeded * dietChoice.MeatPercentage;
                    double fruitNeeded = foodNeeded * (1 - dietChoice.MeatPercentage);
                    cost = (meatNeeded * foodPrice.MeatPrice) + (fruitNeeded * foodPrice.FruitPrice);
                    break;
            }
            return cost;
        }
        public IEnumerable<FeedingCost> FindAnimalFeedingCost()
        {
            var zooAnimals = LoadAnimalIdentity();

            List<FeedingCost> res = new List<FeedingCost>();

            foreach (var animal in zooAnimals)
            {
                double cost = CalculateCost(animal.Species, animal.WeightKg);
                res.Add(new FeedingCost
                {
                    Species = animal.Species,
                    Name = animal.Name,
                    Weight = animal.WeightKg,
                    Cost = cost
                });
            }
            return res;
        }
        public static List<AnimalDiet> LoadAnimalDiet()
        {
            return File.ReadAllLines("Data/animals.csv")
                .Select(x => x.Split(';'))
                .Where(x => !string.IsNullOrWhiteSpace(x[0]))
                .Select(x => new AnimalDiet
                {
                    Species = x[0],
                    Rate = double.Parse(x[1]),
                    Diet = x[2],
                    MeatPercentage = x.Length > 3 && x[3] != "" ? double.Parse(x[3].Replace("%", "")) / 100 : 1,
                }).ToList();
        }
        public static FoodPrices LoadFoodPrice()
        {
            var lines = File.ReadAllLines("Data/prices.txt")
                .Select(x => x.Split('=')).ToList();

            return new FoodPrices
            {
                MeatPrice = double.Parse(lines.First(x => x[0] == "Meat")[1]),
                FruitPrice = double.Parse(lines.First(x => x[0] == "Fruit")[1]),
            };
        }
        public static List<AnimalIdentity> LoadAnimalIdentity()
        {
            return XDocument.Load("Data/zoo.xml")
                .Descendants()
                .Where(x => x.Attribute("kg") != null)
                .Select(x => new AnimalIdentity
                {
                    Species = x.Name.LocalName,
                    Name = x.Attribute("name").Value,
                    WeightKg = double.Parse(x.Attribute("kg").Value)
                }).ToList();

        }
    }
}
