using Zoo.Core.Interfaces;
using Zoo.Core.Models;

namespace Zoo.Core
{
    public class Program
    {
        public static void Main()
        {
            Lion simba = new Lion("simba", 22, 242);
            Lion scar = new Lion("scar", 22, 242);
            Lion mufasa = new Lion("mufasa", 22, 242);

            Elephant dumbo = new Elephant("Dumbo", 22, 242.1);


            Console.WriteLine(simba.Heart.Pump());
            Console.WriteLine(simba.LastVaccinatedDate);
            Console.WriteLine($"Heartbeat of a lion: {simba.GetHeartbeat()}");


            //New cast method

            //Search if the class implements the interface
            AAnimal[] listZoo = new AAnimal[3];
            listZoo[0] = simba;
            listZoo[1] = scar;
            listZoo[2] = new Crocodile("aa0", 1, 2);

            foreach (AAnimal animal in listZoo)
            {
                if (animal is IVaccinable vaccinableAnimal && animal.Age < 80)
                {
                    Console.WriteLine(animal.Name);
                    Console.WriteLine(vaccinableAnimal.LastVaccinatedDate);
                }
            }

            foreach (AAnimal animal in listZoo)
            {
                if (animal.GetType() == typeof(Lion))
                {
                    Console.WriteLine("It's a lion");
                }

                if (animal is Lion lion)
                {
                    lion.MakeSound();
                }
            }

        }

    }
}

