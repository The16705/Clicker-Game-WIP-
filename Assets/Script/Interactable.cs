using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private Player player;

    [Header("Particle Effects")]
    [SerializeField] private GameObject workParticle;
    [SerializeField] private GameObject workParticle2;
    [SerializeField] private GameObject watchParticle;
    private Outline outline;

    // Start is called before the first frame update
    void Start()
    {
        outline = GetComponent<Outline>();
        if (outline != null)
            outline.enabled = false; 
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnMouseDown()
{
    List<System.Action> actions = new List<System.Action>();
    List<GameObject> particleEffects = new List<GameObject>();
    List<string> labels = new List<string>();

        if (gameObject.name == "Computer Monitor")
        {

            actions.Add(() => Watch());
            labels.Add("Watch A video");
            

            actions.Add(() => Work());
            labels.Add("Make A Video");
            
        }
    
        if (gameObject.name == "Bed")
        {

            actions.Add(() => Nap());
            labels.Add("Take a Nap");

            actions.Add(() => sleepThrough());
            labels.Add("Skip 1 Day");
    }

    popUpManager.Instance.ShowPopUp(transform.position, actions, labels);
}


    private void Work()
    {
        if (player.Work(20))
            Debug.Log("Player Made A Video ");
            spawnParticle(workParticle, transform.position);
            spawnParticle(workParticle2, transform.position);
         player.DebugStatus();
    }

    private void Nap()
    {
        if (player.Nap(5))
        {
            Debug.Log("Player take a nap, Stamina +5");
            player.DebugStatus();
        }
    }

    private void sleepThrough()
    {
        if (player.sleepThrough(10))
        {
            Debug.Log("Player slept through the day, Stamina +10");
            player.DebugStatus();
        }
    }

    private void Watch()
    {
        if (player.Watch(10))
            Debug.Log("Player Watched A Video ");
            spawnParticle(watchParticle, transform.position);
        player.DebugStatus();
    }
    
    private void OnMouseEnter()
    {
        //ada outline kalau di hover
        if (outline != null)
            outline.enabled = true;
    }

    private void OnMouseExit()
    {
        // kalau ga di hover ga akan keluar outline
        if (outline != null)
            outline.enabled = false;
    }

    private void spawnParticle(GameObject prefab, Vector3 position)
    {
        if(prefab == null) return;

        GameObject particle = Instantiate(prefab, position + Vector3.up * 3.0f, Quaternion.identity);

        ParticleSystem ps = particle.GetComponent<ParticleSystem>();
        if(ps != null)
        {
            Destroy(particle, ps.main.duration + 0.5f);
        }
        else
        {
            Destroy(particle);
        }
    }
    

}
