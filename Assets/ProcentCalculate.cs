using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProcentCalculate : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform point1;
    [SerializeField] private Transform point2;
    [SerializeField] private Image progressbar;
    [SerializeField] private TextMeshProUGUI progressbarText;
    private float progress = 0;
    private void Update()
    {
        if (player != null && (player.position.x > point1.position.x && player.position.x < point2.position.x))
        {
            progress = (player.position.x - point1.position.x) / (point2.position.x - point1.position.x);
            progressbar.fillAmount = progress;
            progressbarText.text = $"{(int)(progress*100)} %";
        }
    }
}
