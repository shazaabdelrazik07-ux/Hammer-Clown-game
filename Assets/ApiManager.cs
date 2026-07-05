using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using static ApiManager;

public class ApiManager : MonoBehaviour
{
    private const string apiUrl = "https://jsonplaceholder.typicode.com/posts";

    
    [System.Serializable]
    public class Post
    {
        public int userId;
        public int id;
        public string title;
        public string body;
    }

    [System.Serializable]
    public class PostList
    {
        public Post[] posts;
    }

    
    public IEnumerator GetPosts(Action<Post[]> onSuccess, Action<string> onError)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(apiUrl)) //gets request from api
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string json = request.downloadHandler.text;

                
                string wrappedJson = "{\"posts\":" + json + "}";

                PostList postList = JsonUtility.FromJson<PostList>(wrappedJson);

                
                onSuccess?.Invoke(postList.posts);
            }
            else
            {
                
                onError?.Invoke(request.error);
            }
        }
    }
}


