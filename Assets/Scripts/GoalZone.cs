using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalZone : MonoBehaviour
{
    [SerializeField] int botsRequired = 1; int botsArrived = 0;
    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<Character>(out var c)) return;
        if (GameManager.I.State != GameState.Running) return;
        botsArrived++;
        if (botsArrived >= botsRequired)
        {
            var feedback = FindObjectOfType<WinFeedback>();
            if (feedback) feedback.ShowWin(transform.position);

            GameManager.I?.Win();
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
