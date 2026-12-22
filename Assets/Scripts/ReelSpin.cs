using System.Collections;
using UnityEngine;

public class ReelSpin : MonoBehaviour
{
    public Transform[] symbols;   // 4 symbols, in order
    public float spacing = 1.5f;  // vertical gap
    float offset;

    void Start() => Place();

    void Place()
    {
        float total = spacing * symbols.Length;
        for (int i = 0; i < symbols.Length; i++)
        {
            float y = Mathf.Repeat(i * spacing - offset + total / 2, total) - total / 2;
            symbols[i].localPosition = new Vector3(0, y, 0);
        }
    }

    public IEnumerator Spin(int result, float duration)
    {
        float total = spacing * symbols.Length;
        float start = offset % total;
        float end = total * 5 + result * spacing; // 5 loops, then stop

        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float ease = 1 - Mathf.Pow(1 - t / duration, 3);
            offset = Mathf.Lerp(start, end, ease);
            Place();
            yield return null;
        }
        offset = end;
        Place();
    }
}