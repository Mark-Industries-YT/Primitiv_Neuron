using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace neuron_test2
{
    internal class Neuron
    {
        public decimal LastError { get; private set; }
        public decimal weight = 0.34324m;
        public decimal weight2 = 0.2343m;
        public decimal Smothing = 0.000000001m;
        public decimal InputNeuron(decimal inputNeuron, decimal inputNeuron2)
        {
            return inputNeuron * weight + inputNeuron2 * weight2; 
        }
        public void Train(decimal inputNeuron, decimal inputNeuron2, decimal nuzda)
        {
            decimal actualresult=inputNeuron * weight+inputNeuron2*weight2;
            LastError = nuzda - actualresult;
            var corection=(LastError/actualresult)*Smothing;
            weight += corection*inputNeuron;
            weight2 += corection*inputNeuron2;
        }
    }
}
