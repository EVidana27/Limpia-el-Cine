using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerInteraction : MonoBehaviour
{
    [Header ("Components")]
    [SerializeField] private PlayerInput playerInput;
    private InputAction clickAction;

    [Header ("Camera")]
    [SerializeField] private Transform camera;

    [Header ("Raycast")]
    [SerializeField] private float rayDistance;
    private IInteractable target;

    RaycastHit hit;

    [Header("Outline")]
    [SerializeField] private string outlineLayerName = "Outline";
    [SerializeField] private string defaultLayerName = "Interactable";
    
    
    private int outlineLayer;
    private int defaultLayer;
    private int previousLayer;

    private Renderer targetRenderer;


    void Awake()
    {
         playerInput = GetComponent<PlayerInput>();
        clickAction= playerInput.actions["Click"];

        outlineLayer = LayerMask.NameToLayer(outlineLayerName);
        defaultLayer = LayerMask.NameToLayer(defaultLayerName);
    }

    
    // Update is called once per frame
    void Update()
    {
        IInteractable newTarget = null;
        Renderer newTargetRenderer = null;

        if(Physics.Raycast(camera.position,camera.forward, out hit, rayDistance))
        {
            newTarget = hit.collider.gameObject.GetComponentInParent<IInteractable>();
            newTargetRenderer = hit.collider.gameObject.GetComponentInParent<Renderer>();
        } else if(targetRenderer != null && targetRenderer.gameObject.layer == outlineLayer)
        {
            targetRenderer.gameObject.layer = defaultLayer;
            targetRenderer = null; 
        }
            //Debug.Log(newTargetRenderer);

        if(newTarget != target)
        {
            if(targetRenderer != null)
            {
                targetRenderer.gameObject.layer = previousLayer;
                targetRenderer = null;
            }
            target = newTarget;
            
            if(target != null && newTargetRenderer != null)
            {
                targetRenderer = newTargetRenderer;
                previousLayer = targetRenderer.gameObject.layer;
                targetRenderer.gameObject.layer = outlineLayer;
            }
        }

        //Debug.Log(targetRenderer);

        if (clickAction.WasPressedThisFrame() && target != null && GameManager.instance.currentState == GameState.Playing)
        {
            target.Interact();
        }

        
    }

     void OnDrawGizmos()
    {
        Gizmos.DrawRay(camera.position,camera.forward*rayDistance);
    }
}
