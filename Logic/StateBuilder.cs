using System.Collections.Generic;
using OOKPLab5.Models;

namespace OOKPLab5.Logic.Subsystems
{
    // Subsystem 2: Constructs the state objects and performs basic structural validation
    public class StateBuilder
    {
        public Dictionary<string, Transfer> Build(string[] senders, string[] receivers, string[] poetries)
        {
            var state = new Dictionary<string, Transfer>();
            for (int i = 0; i < senders.Length; i++)
            {
                state[senders[i]] = new Transfer
                {
                    Sender = senders[i],
                    Receiver = receivers[i],
                    Poetry = poetries[i]
                };
            }
            return state;
        }

        public bool HasSelfTransfer(string[] senders, string[] receivers)
        {
            for (int i = 0; i < senders.Length; i++)
            {
                if (senders[i] == receivers[i]) return true;
            }
            return false;
        }
    }
}