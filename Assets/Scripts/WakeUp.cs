using UnityEngine;

public class WakeUp : MonoBehaviour
{
    private Brain myBrain;
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private BoxCollider2D myCollider;
    private GeneralGenetic myGens;

    [SerializeField]
    private LayerMask plantBehaviorMask;
    [SerializeField]
    private LayerMask parasiticPlantBehaviorMask;


    public Brain MyBrain => myBrain;
    public SpriteRenderer Sr => sr;
    public Rigidbody2D Rb => rb;
    public BoxCollider2D MyCollider => myCollider;
    public GeneralGenetic MyGens => myGens;


    public LayerMask PlantBehaviorMask => plantBehaviorMask;
    public LayerMask ParasiticPlantBehaviorMask => parasiticPlantBehaviorMask;

    void Awake()
    {
        currentBehavior = null;

        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (myCollider == null) myCollider = GetComponent<BoxCollider2D>();
    }
    void Start()
    {
        if (myBrain == null) myBrain = new Brain();
        if (myGens == null) myGens = new GeneralGenetic();

        myGens.MyAwake(this);
        myBrain.MyAwake(this);
    }   

    public void clone(WakeUp wake)
    {
        myGens = new GeneralGenetic(wake.myGens);
    }


    // iNspector

    [SerializeReference]
    public Behavior currentBehavior;

    public void SetCurrentBehavior(Behavior b)
    {
        if (currentBehavior == null)
        {
            currentBehavior = b;
        }
    }
}
