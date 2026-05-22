using System;
using System.Collections.Generic;
using Seagull.City_03.Inspector;
<<<<<<< HEAD
=======

# if UNITY_EDITOR
# endif

>>>>>>> d076601277006445bd082c77264b08677cf83e12
using UnityEngine;

namespace Seagull.City_03.SceneProps {
    [Serializable]
    public class String2Rotatable : KiiValuePair<string, Rotatable> {}
    
    public class RotatableObject : MonoBehaviour {
<<<<<<< HEAD
        public List<String2Rotatable> rotatables = new List<String2Rotatable>();
        private Dictionary<string, Rotatable> rotatableMap = new Dictionary<string, Rotatable>();
=======
        public List<String2Rotatable> rotatables = new();
        private Dictionary<string, Rotatable> rotatableMap = new();
>>>>>>> d076601277006445bd082c77264b08677cf83e12
        
        private void Awake() {
            rotatables.ForEach(rot => rotatableMap[rot.key] = rot.value);
        }

        public void rotate(string id, float rotation01) {
            rotation01 = Mathf.Clamp01(rotation01);
            rotatableMap[id].rotation = rotation01;
        }
        
        public void rotate(float rotation01) {
            rotation01 = Mathf.Clamp01(rotation01);
            foreach (var rot in rotatableMap.Values) 
                rot.rotation = rotation01;
        }
    }
}