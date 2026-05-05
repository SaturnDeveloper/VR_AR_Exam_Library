using UnityEngine;
using TMPro;
using System.Collections;

public class FadeText : MonoBehaviour
{
    public TextMeshProUGUI text;

    public void ShowText(string t)
    {
        StopAllCoroutines();
        StartCoroutine(Fade(t));
    }

    IEnumerator Fade(string t)
    {
        text.text = t;
        text.alpha = 1;

        yield return new WaitForSeconds(2f);

        while (text.alpha > 0)
        {
            text.alpha -= Time.deltaTime;
            yield return null;
        }
    }
}