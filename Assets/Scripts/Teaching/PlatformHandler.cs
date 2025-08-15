using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class PlatformHandler : MonoBehaviour
{
    public Transform snappingPoint;
    public Transform spawnPoint;
    public GameObject stack;
    public GameObject cubePrefab;
    public Drag drag;
    public GameObject treeHeight9, treeHeight4;

    public int stepSize = 1;
    public int currentPositionOfStack = 0;
    int noOfBoxes = 0;
    [Range(1, 9)]
    public int maxLimit = 9;
    public int minLimit = 0;
    GameObject activeCube;
    public float minDistance;
    [Header("Text Fields")]
    public TMP_Text blockCount;
    public bool full = false;
    public NumberSpawner numberSpawner;
    public int i;
    public int startingNum;
    public GameObject treasureBox2, treasureBox1;
    public Material snappedBoxes, instantiatedBoxes;
    [Header("Text Messages")]
    public GameObject TextWindow;
    public Button question;
    public bool empty;
    public bool completed = false;
    //public Image blurbackground;
    // Start is called before the first frame update

    void Start()
    {
        triggerexit = false;
        question.gameObject.SetActive(true);
        //blurbackground.gameObject.SetActive(true);
        StartCoroutine(DisableQuestion());

        IEnumerator DisableQuestion()
        {
            yield return new WaitForSeconds(3f);
            //blurbackground.gameObject.SetActive(false);
            question.gameObject.SetActive(false);
        }


        startingNum = Random.Range(1, 6);
        for (i = 1; i <= startingNum; i++)
        {
            noOfBoxes++;
            GameObject go = Instantiate(cubePrefab, snappingPoint);
            go.name ="Box "+ noOfBoxes.ToString();
            go.GetComponent<ColorSet>().SetColor(snappedBoxes);

            stack.transform.position = new Vector3(transform.position.x, transform.position.y + currentPositionOfStack, transform.position.z);
            blockCount.text = currentPositionOfStack.ToString();

        }
    }

    // Update is called once per frame
    void Update()
    {
       // Debug.Log("triggerexit" + triggerexit);
    }
    /*if cube in trigger 
    snap, stack +1,setparent stack ,instantiate new cube at spawnpoint
     
     */

    /// <summary>
    /// Addition
    /// </summary>
    /// <param name="other"></param>
    private bool triggerexit = false;
    private void OnTriggerEnter(Collider other)
    {
        if (currentPositionOfStack < maxLimit && !full)
            {

                if (other.gameObject.tag == "CubeA")
                {
                    if (!other.gameObject.GetComponent<Drag>().isSnapped)
                    {
                    triggerexit = false;
                        currentPositionOfStack += stepSize;
                        other.gameObject.GetComponent<Drag>().isSnapped = true;
                        //other.gameObject.GetComponent<BoxCollider>().enabled = false;
                    //move up
                    Debug.Log("triggerexit" + triggerexit);
                        //if(!triggerexit)
                            stack.transform.position = new Vector3(transform.position.x, transform.position.y + currentPositionOfStack, transform.position.z);
                        other.gameObject.GetComponent<Rigidbody>().isKinematic = true;
                        other.gameObject.transform.SetParent(stack.transform);
                        other.gameObject.transform.position = snappingPoint.position;
                        //check upper limit
                        //Debug.Log("MAX:" + maxLimit + " CURRENT " + currentPositionOfStack);
                        if (currentPositionOfStack < (maxLimit) && currentPositionOfStack > startingNum)
                        {
                           // Debug.Log("YAHA SE HUA INTANTIATE");

                            GameObject go = Instantiate(cubePrefab, spawnPoint);
                        noOfBoxes++;
                        go.name = "Box "+noOfBoxes.ToString();
                            go.GetComponent<ColorSet>().SetColor(instantiatedBoxes);
                        }
                        Debug.Log("Trigger Snapped");
                        blockCount.text = currentPositionOfStack.ToString();
                        numberSpawner.ActivateNumber(currentPositionOfStack);

                        numberSpawner.color1 = (currentPositionOfStack <= startingNum) ? true : false;



                    }
                }
            if (currentPositionOfStack == maxLimit)
            {
                full = true;
                StartCoroutine(DisplayText("Now Try Grabbing the Treasure",0));
                completed = true;
                empty = false;
                print("Reached Max Limit");
                StartCoroutine(DragEnable());
                treeHeight9.SetActive(false);
                //    subtital1.gameObject.SetActive(true);
                //    treasureBox1.SetActive(false);
            }
            if(currentPositionOfStack == minLimit)
            {
                empty = true;
                completed = false;
                
            }
            if (currentPositionOfStack == 4&&treasureBox2.activeSelf) StartCoroutine(DisplayText("Now Try Grabbing the Treasure", 0));
            if (currentPositionOfStack == 4 && !treasureBox2.activeSelf && !treasureBox1.activeSelf) StartCoroutine(DisplayText("Now remove the Remaining Boxes to get down", 3));


        }

    }

    IEnumerator DragEnable()
    {
        yield return new WaitForSeconds(2f);
        //stack.transform.GetChild(stack.transform.childCount - 1).GetComponent<Drag>().isSnapped = false;
        //stack.transform.GetChild(stack.transform.childCount - 1).GetComponent<BoxCollider>().enabled =true;
        activeCube = stack.transform.GetChild(stack.transform.childCount - 1).gameObject;
        activeCube.GetComponent<Drag>().isSnapped = false;
        activeCube.GetComponent<BoxCollider>().enabled = true;

        print("Enabled for" + activeCube.name);



    }
    

    private void OnTriggerExit(Collider other)
    {
        if(other.tag == "CubeA")
        { 
        triggerexit = true;
            //if(other.gameObject == stack.transform.GetChild(stack.transform.childCount - 1).gameObject)
            
                Debug.Log("Trigger Exit");
                currentPositionOfStack--;
                blockCount.text = currentPositionOfStack.ToString();
                numberSpawner.ActivateNumber(currentPositionOfStack);
                
                stack.transform.position = new Vector3(transform.position.x, currentPositionOfStack, transform.position.z);
                Destroy(other.gameObject, .1f);
                noOfBoxes--;
                //print("enabling drag" + stack.transform.GetChild(stack.transform.childCount - 1).name);
                //print("removing snap" + stack.transform.GetChild(stack.transform.childCount - 1).name);
                stack.transform.GetChild(stack.transform.childCount - 2).gameObject.GetComponent<Drag>().isSnapped = false;
                if (stack.transform.GetChild(stack.transform.childCount - 2).gameObject.GetComponent<BoxCollider>())
                    stack.transform.GetChild(stack.transform.childCount - 2).gameObject.GetComponent<BoxCollider>().enabled = true;

                full = false;
        }
                
        
        
        if (currentPositionOfStack == minLimit && !full)
        {
            Debug.Log("MIN POSITION");
            startingNum = 0;
            Instantiate(cubePrefab, spawnPoint);
            treeHeight9.SetActive(true);
            treasureBox2.SetActive(false);
            treasureBox1.SetActive(true);
            treeHeight4.SetActive(false);
        }
        //Debug.Log(other.name);
    }

    // <- Grab BOX ->
    public void Grab()
    {
        if (currentPositionOfStack == 4 && treasureBox2.activeSelf)
        {

            StartCoroutine(DisplayText("Yay! We Did It",0));
            
            treasureBox2.SetActive(false);
            treeHeight4.SetActive(false);
        }
        else if (currentPositionOfStack == maxLimit && treasureBox1.activeSelf)
        {
            full = true;
            print("Reached Max Limit grab");
            StartCoroutine(DragEnable());
            treeHeight4.SetActive(true);
            treasureBox2.SetActive(true);
            treeHeight9.SetActive(false);
            StartCoroutine(DisplayText("Yay! We Did It! Look! There's Another One Below!",0));
            StartCoroutine(DisplayText("Now remove the boxes to reach the Treasure Below!",4));

            treasureBox1.SetActive(false);
        }
        //else
        //{
        //    cantGrab.gameObject.SetActive(true);
        //    StartCoroutine(DisableText4());
        //}
        //IEnumerator DisableText4()
        //{
        //    yield return new WaitForSeconds(1f);
        //    cantGrab.gameObject.SetActive(false);
        //}

    }
    IEnumerator DisplayText(string message)
    {
        TextWindow.SetActive(true);
        TextWindow.GetComponent<TMP_Text>().text = message;
        yield return new WaitForSeconds(2f);
        
    }
    IEnumerator DisplayText(string message,float delay)
    {
        yield return new WaitForSeconds(delay);
        TextWindow.GetComponent<TMP_Text>().text = message;

    }
}
