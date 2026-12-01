using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header ("References")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private Rigidbody playerRB;

    [Header ("Solid Footsteps")]
    [SerializeField] private AudioClip[] solidFootsteps;
    

    [Header ("Carpet Footsteps")]
    [SerializeField] private AudioClip[] carpetFootsteps;

    [Header ("Footsteps Settings")]
    [SerializeField] private float walkStepDistance;
    [SerializeField] private float runStepDistance;
    [SerializeField] private float runSpeedThreshold;
    [SerializeField] private float minSpeed;

    [Header("Footstep Volume")]
    [SerializeField] private float solidVolume;
    [SerializeField] private float carpetVolume;
    
    [SerializeField] private LayerMask groundMask;

    private Vector3 lastStepPosition;
    private float accumulatedDistance;
    private PlayerMovement playerMovement;

    void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }
    void Start()
    {
        sfxSource = GetComponent<AudioSource>();
        playerRB = GetComponent<Rigidbody>();
        lastStepPosition = new Vector3(transform.localPosition.x, 0f, transform.localPosition.z);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if(GameManager.instance.currentState == GameState.Victory) return;
        Vector3 currentHorizontalPosition = new Vector3(transform.localPosition.x,0f,transform.localPosition.z);
        float movedDelta = Vector3.Distance(currentHorizontalPosition, lastStepPosition);
        lastStepPosition = currentHorizontalPosition;

        Vector3 horizontalVelocity = new Vector3(playerRB.linearVelocity.x,0f,playerRB.linearVelocity.z);
        float speed = horizontalVelocity.magnitude;

        if(speed < minSpeed)
        {
            accumulatedDistance = 0f;
            return;
        }

        accumulatedDistance+= movedDelta;

        float requiredDistance = speed >=  runSpeedThreshold ? runStepDistance : walkStepDistance;

        if(accumulatedDistance >= requiredDistance)
        {
            if(Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 10f, groundMask) && playerMovement.IsGround)
            {

             AudioClip selectedClip =  ObtainFootstepsClip(hit.collider.tag);
             float surfaceVolume = ObtainFootstepsVolume(hit.collider.tag);

             if(selectedClip != null)
                {
            PlayRandomStep(selectedClip,surfaceVolume);
            accumulatedDistance=0f;
                    
                }  
                
            }
        }

    }

    private void PlayRandomStep(AudioClip clip, float surfaceVolume)
    {
        sfxSource.pitch = Random.Range(0.9f,1.4f);
        float volume = Random.Range(0.8f,1.0f)*surfaceVolume;
        sfxSource.PlayOneShot(clip,volume);
    }


    private  AudioClip ObtainFootstepsClip(string groundTag)
    {
        switch (groundTag)
        {
            case "Carpet":
            return ObtainRandomClip(carpetFootsteps);
            default:
            return ObtainRandomClip(solidFootsteps);
        }
    }

    private AudioClip ObtainRandomClip(AudioClip[] clips)
    {
        if(clips == null || clips.Length == 0) return null;
        return clips[Random.Range(0,clips.Length)];
    }

    private float ObtainFootstepsVolume(string groundTag)
    {
        switch (groundTag)
        {
            case "Carpet":
            return carpetVolume;
            default:
            return solidVolume;
        }
    }


}
