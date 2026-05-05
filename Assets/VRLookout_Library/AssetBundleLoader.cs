using UnityEngine;
using System.Collections;
using UnityEngine.Networking;

public class AssetBundleLoader : MonoBehaviour
{
    public string bundleName;

    public IEnumerator LoadBundle()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, bundleName);

        UnityWebRequest www = UnityWebRequestAssetBundle.GetAssetBundle(path);
        yield return www.SendWebRequest();

        AssetBundle bundle = DownloadHandlerAssetBundle.GetContent(www);

        GameObject prefab = bundle.LoadAsset<GameObject>("POIs");
        Instantiate(prefab);
    }
}