using UnityEngine;
using CarSim.Content;

namespace CarSim.ContentSystem
{
    public static class ContentLoader
    {
        public static BomDto LoadBom(string moduleId)
        {
            return LoadJson<BomDto>(moduleId, "bom");
        }

        public static StepsDto LoadDisassemblySteps(string moduleId)
        {
            return LoadJson<StepsDto>(moduleId, "steps_disassembly");
        }

        public static StepsDto LoadAssemblySteps(string moduleId)
        {
            return LoadJson<StepsDto>(moduleId, "steps_assembly");
        }

        public static FaultsDto LoadFaults(string moduleId)
        {
            return LoadJson<FaultsDto>(moduleId, "faults");
        }

        private static T LoadJson<T>(string moduleId, string fileName)
        {
            var path = $"Content/{moduleId}/{fileName}";
            var asset = Resources.Load<TextAsset>(path);
            if (asset == null)
            {
                Debug.LogError($"Missing content at Resources/{path}.json");
                return default;
            }

            return JsonUtility.FromJson<T>(asset.text);
        }
    }
}
