using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatsUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statsTextMesh;
    [SerializeField] private GameObject speedUpArow;
    [SerializeField] private GameObject speedDownArow;
    [SerializeField] private GameObject speedLeftArrow;
    [SerializeField] private GameObject speedRightArrow;
    [SerializeField] private Image fuel;
    private void Update()
    {
        UpdateTextMesh();
    }

    private void UpdateTextMesh()
    {
        speedUpArow.SetActive(Lander.Instance.GetSpeedY() >= 0);
        speedDownArow.SetActive(Lander.Instance.GetSpeedY() < 0);
        speedLeftArrow.SetActive(Lander.Instance.GetSpeedX() < 0);
        speedRightArrow.SetActive(Lander.Instance.GetSpeedX() >= 0);

        fuel.fillAmount = Lander.Instance.GetFuelNormalized();


        statsTextMesh.text = GameManager.Instance.GetLevel() + "\n" + 
                             GameManager.Instance.GetScore() + "\n" +
                             Mathf.RoundToInt(GameManager.Instance.GetTime()) + "\n" +
                             Mathf.Abs(Mathf.RoundToInt(Lander.Instance.GetSpeedX() * 10f)) + "\n" +
                             Mathf.Abs(Mathf.RoundToInt(Lander.Instance.GetSpeedY() * 10f));
    }
}
