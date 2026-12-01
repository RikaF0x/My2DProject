using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class StartScript : MonoBehaviour
{
    [FormerlySerializedAs("startButton")] [SerializeField] private Button mybtn;
    [SerializeField] private int gameSceneIndex;
    
    private void Awake()
    {
        mybtn.onClick.AddListener(onclicked);
    }

    private void onclicked()
    {
        SceneManager.LoadScene(gameSceneIndex);
    }
}
