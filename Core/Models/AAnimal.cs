using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Zoo.Core.Models
{
    public abstract class AAnimal
    {
        public static int Id { get; protected set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public DateTime? BirthDate { get; }
        
        //Backing field
        private string _nickname;
        
        public string? NickName
        {
            /*get
            {
                return NickName;
            }*/

            get => NickName;
            //las dos funcionan pero una u otra
            //get => _nickname;

            set
            {
                if(value.Length > 2)
                {
                    NickName = value;
                }
                else
                {
                    throw new ArgumentException("Invalid name, must be greater than 5");
                }
            }
        }
        public static int TotalAnimals { get; private set; } = 0;
        public double Weight { get; protected set; }
        public string Species { get; protected set; }


        protected AAnimal(string name, int age, double weight)
        {
            Name = name;
            Age = age;
            Weight = weight;
        }

        public abstract void MakeSound();

        public void Walk() { }

        public void Swim() { }

        public virtual void Eat(string food) => Console.WriteLine(food);

        public static int GetAnimalNum() => Id;
    }
}
