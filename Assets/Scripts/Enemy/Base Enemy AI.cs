using Pathfinding;
using UnityEngine;

public class BaseEnemyAI : BaseEnemy
{
  
    [Header("Target")]
    public Transform player;
    public Transform guard;

    [Header("Calculations")]
    public  float chaseDistance=5f;
    public float susDuration=3f;
    public float lastSawPlayerTimer = 0;

    [Header("Movement")]
    public float speed = 5;
    public bool isFacingRight = false;

    [Header("PathFinding")]
    public float wayPointTreshold = 0.5f;       //pathfinder のnotesize を見て入れた
    public float pathUpdateInterval = 0.5f;     //何秒ごとにupdateするのか？0.5がoptical

    [Header("Reference")]
    Seeker seeker;
   
    protected Rigidbody2D rb;
    protected Path path;
    bool isChasing;                             //追いかけないとガードするため
    protected int currentWayPoint = 0;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected new void Start()
    {   
        base.Start();                           //baseEnemy のStart()のため
       
        seeker = GetComponent<Seeker>();
       
        rb = GetComponent<Rigidbody2D>();
        player =GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();

        InvokeRepeating(nameof(UpdatePath), 0, pathUpdateInterval);
    }

   


    void Update()
    {
        if (enemyRenderer.enabled==true)  //trueのときだけ下にある処理が動く
        {
            float distanceToPlayer = Vector3.Distance(player.position, transform.position); //playerとenemyの間の距離を調べる
            if (distanceToPlayer < chaseDistance)     //決まってる距離範囲に入ったら追いかける
            {
                isChasing = true;
                lastSawPlayerTimer = 0;
            }
            else if (isChasing)                         //範囲の外にplayerが出るとカウントして　追いかけるのをやめてガードポイントに戻る
            {
                lastSawPlayerTimer += Time.deltaTime;
                if (lastSawPlayerTimer > susDuration)
                {
                    isChasing = false;
                }
            }
        }
        else 
        { 
            isChasing = false;
        }
        
       
    }

    public void FixedUpdate()      //physic steps
    {
        if (path == null) return;   //pathがないならこのmethod から出る
        Vector2 wayPoint = path.vectorPath[currentWayPoint];　 //pathがあればcurrentWayPointどおり行く
        Vector2 direction = wayPoint - rb.position;          //行先から現在いる位置を引く

        Move(direction);

        AdvanceWayPoint();
    }

    
    public virtual void Move(Vector2 direction)         //parent method なので　virtual入れないと
    {

    }

    public void UpdatePath()
    {
        Vector2 target;

        if (isChasing)
        {
            target = player.position;
        }
        else
        {
            target = guard.position;
        }
        seeker.StartPath(transform.position,target,OnPathComplete);  //ウェブから参考    (startPos,endPos,callback)   //endPosが２つあってー＞player.position? guard.position?
    }

    public void OnPathComplete(Path p)                              //ウェブから参考
    {
        if(p.error)
        {
            Debug.Log("cannot find the player's pos");
        }
        else
        {
            path = p;
            currentWayPoint = 0;
        }
    }
    public void AdvanceWayPoint()
    {
        if (Vector2.Distance(transform.position, path.vectorPath[currentWayPoint])<wayPointTreshold)
        {
            currentWayPoint = Mathf.Min(currentWayPoint + 1, path.vectorPath.Count - 1);　//path.vectorPath.Countというのは間にあるnodeの数
        }
    }

    private void OnDrawGizmos()                 //追いかける範囲を見たくて
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere (transform.position , chaseDistance);
    }
}
