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
            if (startAngle > endAngle) {
                float temp = endAngle;
                endAngle = startAngle;
                startAngle = temp;
            }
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
            
            transform.localRotation = Quaternion.AngleAxis(angle, axis);
        }
    }
    
# if UNITY_EDITOR
    [CustomEditor(typeof(Rotatable))]
    public class RotatableEditor : AnInspector { }
# endif
}
