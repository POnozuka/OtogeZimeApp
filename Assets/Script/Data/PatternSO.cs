using System.Collections.Generic;
using UnityEngine;

namespace TFP
{
    [CreateAssetMenu(menuName = "Pattern/PatternSO")]
    public class PatternSO : ScriptableObject
    {
        public float offsetTime;
        public List<ObjectSpawnDef> objects;
    }
}
