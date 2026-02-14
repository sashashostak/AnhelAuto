using UnityEngine;

namespace CarSim.Core
{
    public class PartTag : MonoBehaviour
    {
        [SerializeField] private string partId;

        public string PartId => partId;

        public void SetPartId(string id)
        {
            partId = id;
        }
    }
}
