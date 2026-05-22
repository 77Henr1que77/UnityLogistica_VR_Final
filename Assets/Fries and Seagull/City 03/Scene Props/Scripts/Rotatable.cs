<<<<<<< HEAD
=======

>>>>>>> d076601277006445bd082c77264b08677cf83e12
# if UNITY_EDITOR
using UnityEditor;
# endif
using Seagull.City_03.Inspector;
using UnityEngine;

namespace Seagull.City_03.SceneProps {
    public enum Axis {
        x, y, z
    }
    
    public class Rotatable : MonoBehaviour {
        [SerializeField] private float startAngle;
        [SerializeField] private float endAngle;
        [SerializeField] private Axis rotationAxis;
        
        [Range(0f, 1f)] public float rotation;
        
        // Start is called before the first frame update
        private void Start() {
<<<<<<< HEAD
            if (startAngle > endAngle) {
                float temp = endAngle;
                endAngle = startAngle;
                startAngle = temp;
            }
=======
            if (startAngle > endAngle) (endAngle, startAngle) = (startAngle, endAngle);
>>>>>>> d076601277006445bd082c77264b08677cf83e12
            updateAngle();
        }

        private float lastRotation = -1;
        private void FixedUpdate() {
            if (lastRotation == -1) {
                lastRotation = rotation;
                return;
            }

            if (lastRotation == rotation) return;
            updateAngle();
            lastRotation = rotation;
        }

        private void OnValidate() {
            updateAngle();
            lastRotation = rotation;
        }

        private void updateAngle() {
            rotation = Mathf.Clamp01(rotation);
            float angle = rotation * (endAngle - startAngle) + startAngle;
<<<<<<< HEAD
            
            Vector3 axis = Vector3.zero;
            switch (rotationAxis) {
                case Axis.x:
                    axis = Vector3.right;
                    break;
                case Axis.y:
                    axis = Vector3.up;
                    break;
                case Axis.z:
                    axis = Vector3.forward;
                    break;
            }
            
=======
            Vector3 axis = rotationAxis switch {
                Axis.x => Vector3.right,
                Axis.y => Vector3.up,
                Axis.z => Vector3.forward,
                _ => Vector3.zero
            };
>>>>>>> d076601277006445bd082c77264b08677cf83e12
            transform.localRotation = Quaternion.AngleAxis(angle, axis);
        }
    }
    
# if UNITY_EDITOR
    [CustomEditor(typeof(Rotatable))]
    public class RotatableEditor : AnInspector { }
# endif
<<<<<<< HEAD
}
=======
}
>>>>>>> d076601277006445bd082c77264b08677cf83e12
