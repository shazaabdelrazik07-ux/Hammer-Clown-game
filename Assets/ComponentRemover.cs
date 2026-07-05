using UnityEngine;
namespace Assets
{
    public  class ComponentRemover : MonoBehaviour
    {
        [SerializeField] GameObject gl;

        [ContextMenu("Remove Comp")]
        private void Remove()
        {
            while (true)
            {
                var c = gl.GetComponent<SphereInteractions>();
                if(c == null)
                    return;
                Destroy(c);

            }
        }
    }
}
