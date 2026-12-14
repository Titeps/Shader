using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [SerializeField] Material transitionMaterial;
    [SerializeField] float duration;
    [SerializeField] Texture2D fadeInTexture;
    [SerializeField] Texture2D fadeOutTexture;

    public UnityEvent onFadeInDone;
    public UnityEvent onFadeOutDone;
    float _transition;
    string transitionProperty = "_Transition";
    string textureProperety = "_Texture";
    public float Transition 
    { 
        get{return _transition;} 
        set{
            if(_transition != value)
            {
                _transition = value;
                transitionMaterial.SetFloat(transitionProperty,value);
            }
            
            }
    }

    void Start()
    {
        Transition = 1;
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        transitionMaterial.SetTexture(textureProperety,fadeInTexture);
        while (Transition > 0)
        {
            Transition -= Time.deltaTime /duration;
            yield return true;
        }

        Transition = 0;
        onFadeInDone?.Invoke();
    }

    public void TransitionTo(string sceneName)
    {
        StartCoroutine(FadeOut(sceneName));
    }

    IEnumerator FadeOut(string sceneName)
    {
        transitionMaterial.SetTexture(textureProperety,fadeOutTexture);

        while (Transition < 1)
        {
            Transition += Time.deltaTime /duration;
            yield return true;
        }

        Transition = 1;
        onFadeOutDone?.Invoke();
        SceneManager.LoadScene(sceneName);
    }


}
