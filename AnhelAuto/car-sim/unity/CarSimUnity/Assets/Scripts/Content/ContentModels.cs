using System;
using System.Collections.Generic;

namespace CarSim.Content
{
    [Serializable]
    public class BomDto
    {
        public string module_id;
        public List<PartDto> parts;
    }

    [Serializable]
    public class PartDto
    {
        public string id;
        public string name;
    }

    [Serializable]
    public class StepsDto
    {
        public string module_id;
        public List<StepDto> steps;
    }

    [Serializable]
    public class StepDto
    {
        public string id;
        public string part_id;
        public string action;
        public string description;
    }

    [Serializable]
    public class FaultsDto
    {
        public string module_id;
        public List<FaultDto> faults;
    }

    [Serializable]
    public class FaultDto
    {
        public string id;
        public string part_id;
        public string description;
    }
}
