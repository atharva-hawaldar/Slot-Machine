using System.Collections;
using UnityEngine;

public class SlotMachine : MonoBehaviour
{
    public ReelSpin[] reels;   // 3 reels
    public Animator handleAnim;
    bool spinning;
    public BetManager betManager;
    public bool IsSpinning => spinning;
    readonly string[] names = { "Seven", "Cherry", "Bell", "BAR" };

    public void SpinAll()
    {
        if (!spinning) StartCoroutine(Run());
    }
        public void HandleAnim()
    {
        Debug.Log("Handle Animation Triggered");
        if(handleAnim!= null)
        {
            handleAnim.SetTrigger("Pull");
        }
    }

    IEnumerator Run()
    {
        spinning = true;
        int[] results = new int[reels.Length];
        Coroutine last = null;

        for (int i = 0; i < reels.Length; i++)
        {
            results[i] = Random.Range(0, names.Length);
            last = StartCoroutine(reels[i].Spin(results[i], 2f + i * 0.5f));
        }
        yield return last;

        CheckWin(results);
        spinning = false;
        betManager.CheckBalance();
    }

    void CheckWin(int[] r)
    {
        if (r[0] == r[1] && r[1] == r[2])
    {
        Debug.Log("WIN! Three " + names[r[0]]);
        betManager.Win(r[0]);
    }
        else
        Debug.Log("Try again");
    }
}



