using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToggleGate : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Animator anim;                 // assign in Inspector
    [SerializeField] UnityEngine.AI.NavMeshObstacle navObstacle;   // optional, Carve ON
    [Header("Config")]
    [SerializeField] bool startClosed = true;       // initial state

    bool isClosed;

    void Awake()
    {
        if (!anim) anim = GetComponent<Animator>();
        if (!navObstacle) navObstacle = GetComponent<UnityEngine.AI.NavMeshObstacle>();
        isClosed = startClosed;
        Apply(); // put animator in the right state at start
    }

    void OnMouseDown()
    {
        // If you gate interactivity during Running, keep this guard; otherwise remove it.
        // if (GameManager.I && GameManager.I.State == GameState.Running) return;

        Toggle();
    }

    public void Toggle()
    {
        isClosed = !isClosed;
        Apply();
    }

    void Apply()
    {
        if (!anim) return;
        anim.SetBool("Open", !isClosed);            // <-- single source of truth
        if (navObstacle) navObstacle.enabled = isClosed; // block when closed
    }

    // Optional: call these via Animation Events at the END of the clips
    public void OnOpened()  { if (navObstacle) navObstacle.enabled = false; }
    public void OnClosed()  { if (navObstacle) navObstacle.enabled = true;  }
}
