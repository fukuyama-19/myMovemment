using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovemment : MonoBehaviour
{
    float speed = 2f;
    public Animator playerAnim;

    public Transform cam;
    Vector3 offset;

    public Transform[] LootItem;

    bool isMoving = true;
    bool isLootingTheItem = false;
    public Transform[] BlockItem;
    public Rigidbody[] blocItemRigidbody;
    public Transform BlockSpawner;

    public LayerMask ground;

    bool isBlockChance = true;

    void Start () {
        offset = cam.transform.position - this.transform.position;
    }

    void Update () {
        for (int blockVal=0; blockVal<BlockItem.Length; blockVal++) {
            // Block Logic
            Vector3 distanceForTheBlock = BlockItem[blockVal].transform.position - this.transform.position;
            distanceForTheBlock.y = 0;
        
            if (distanceForTheBlock.magnitude < 3) {
                if (Input.GetKeyDown (KeyCode.Q)) {
                    blocItemRigidbody[blockVal].velocity = transform.TransformDirection (Vector3.forward * 1300f * Time.deltaTime);
                    // Press E to dash the Block item
                }
            }
        }
        
        
        // Loot item
        for (int i=0; i<LootItem.Length; i++) {
            Vector3 distance = LootItem[i].transform.position - this.transform.position;    /// Distance for the loot item
            distance.y = 0; 

            if (distance.magnitude < 2f) {
                if (Input.GetKeyDown (KeyCode.E)) {
                    Invoke ("isDestroyLoot", 2f);
                }

                if (Input.GetKeyDown (KeyCode.E)) {
                    playerAnim.SetBool ("PickUp", false);
                    playerAnim.SetBool ("isRun", true);
                    isMoving = false;
                    Invoke ("isEndPickup", 2f);
                }
            }
        }

        // Respawn the Block
        if (Input.GetKeyDown (KeyCode.F) && isBlockChance) {
            for (int h=0; h<BlockItem.Length; h++) {
                BlockItem[0].transform.position = BlockSpawner.transform.position;
                Vector3 posBlock = new Vector3 (BlockSpawner.transform.position.x, BlockSpawner.transform.position.y + 3f, BlockSpawner.transform.position.z);
                BlockItem[1].transform.position = posBlock;
                Invoke ("OnActivateBlockSpawn", 3f);
                isBlockChance = false;
            }
        }

        if (Input.GetKey (KeyCode.Z)) {
            for (int j=0; j<BlockItem.Length; j++) {
                Vector3 rotationBlock = this.transform.position - BlockItem[j].transform.position;
                rotationBlock.y = 0;
                // Distance
                Vector3 distanceRange = BlockItem[j].transform.position - this.transform.position;
                distanceRange.y = 0;
                
                if (distanceRange.magnitude < 5) {
                    BlockItem[j].transform.Translate (rotationBlock * 1f * Time.deltaTime);
                    BlockItem[j].transform.rotation = Quaternion.Euler (0f, 0f, 0f);
                }
            }
            
        }
        
        // Player follow Mouse Position
        cam.transform.position = this.transform.position + offset;
        Ray mousePos = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast (mousePos, out hit, 100f, ground) && Input.GetMouseButton (0) && isMoving) {
            Vector3 rotationPlayer = hit.point;
            rotationPlayer.y = this.transform.position.y;
            Quaternion bc = Quaternion.LookRotation (rotationPlayer - this.transform.position);
            this.transform.rotation = Quaternion.Slerp (this.transform.rotation, bc, 5f * Time.deltaTime);
            this.transform.Translate (Vector3.forward * 2.5f * Time.deltaTime);
            playerAnim.SetBool ("isRun", false);
            Timer.isTimerStart = true;
        } else {
            playerAnim.SetBool ("isRun", true);
        }

        if (Input.GetKeyDown (KeyCode.Space)) {
            this.GetComponent<Rigidbody>().velocity = new Vector3 (0f, 10f, 0f);
        }
    }

    void OnActivateBlockSpawn () {
        isBlockChance = true;
    }

    void isEndPickup () {
        playerAnim.SetBool ("PickUp", true);
        playerAnim.SetBool ("isRun", false);
        isMoving = true;
    }

    void isDestroyLoot () {
        for (int i=0; i<LootItem.Length; i++) {
            Vector3 distance = LootItem[i].transform.position - this.transform.position;    /// Distance for the loot item
            distance.y = 0; 

            if (distance.magnitude < 2f) {
                LootItem[i].transform.position = new Vector3 (1000f, 0, 1000f);
            }
        }
    }
}