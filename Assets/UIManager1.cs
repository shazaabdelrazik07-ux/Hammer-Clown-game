using UnityEngine;
using TMPro;   // if TextMeshPro is used

public class UIManager1 : MonoBehaviour
{
    [SerializeField]
    private ApiManager apiManager;   

    [SerializeField] 
    private Transform content;       

    [SerializeField]
    private GameObject textPrefab;   

    private void Start()
    {
        
        StartCoroutine(apiManager.GetPosts(OnSuccess, OnError));
    }

    private void OnSuccess(ApiManager.Post[] posts)
    {
        foreach (var post in posts)
        {
            GameObject textObj = Instantiate(textPrefab, content);
            TextMeshProUGUI textUI = textObj.GetComponent<TextMeshProUGUI>();
            textUI.text = post.title; 
        }
    }

    private void OnError(string errorMsg)
    {
        Debug.LogError("API Error: " + errorMsg);
    }
}

