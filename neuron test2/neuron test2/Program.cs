using neuron_test2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace neuron_test2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Neuron neuron = new Neuron();

            int i = 0;
            do
            {
                i++;
                //neuron.Train(60m, 150m, 1m);
                //neuron.Train(50m, 170m, 1m);
                //neuron.Train(55m, 160m, 1m);
                //neuron.Train(60m, 150m, 1m);
                //neuron.Train(45m, 164m, 1m);
                //neuron.Train(55m, 157m, 1m);
                neuron.Train(90m, 200m, 0.1m);
                neuron.Train(70m, 190m, 0.1m);
                //neuron.Train(84m, 180m, 0m);


                if (i % 1000000 == 0)
                {
                    Console.WriteLine($"{i}---{neuron.LastError}");
                }
            }
            while (i<10000000);

            decimal a = 90;
            decimal b = 200;

            bool check=false;
            if(neuron.InputNeuron(a, b)>1.2m|| neuron.InputNeuron(a, b)<0.9m)
            {
                check = true;
            }

            Console.WriteLine(check);
        }
    }
}
//neuron.LastError > neuron.Smothing || neuron.LastError < -neuron.Smothing