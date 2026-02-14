using System.Collections.Generic;

namespace CarSim.Core
{
    public class ModuleState
    {
        private readonly HashSet<string> removedParts = new HashSet<string>();

        public bool IsRemoved(string partId)
        {
            return removedParts.Contains(partId);
        }

        public void MarkRemoved(string partId)
        {
            removedParts.Add(partId);
        }

        public void MarkInstalled(string partId)
        {
            removedParts.Remove(partId);
        }

        public void Reset()
        {
            removedParts.Clear();
        }
    }
}
