using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LandedUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleTextMesh;
    [SerializeField] private TextMeshProUGUI statsTextMesh;
    [SerializeField] private TextMeshProUGUI nextButtonTextMesh;

    [SerializeField] private Button nextButton;

    private Action nextButtonClickAction;

    private void Awake()
    {
        nextButton.onClick.AddListener(() =>
        {
            nextButtonClickAction();
        });

    }

    private void Start()
    {
        Lander.Instance.OnLanded += Lander_OnLanded;
        Hide();
    }

    private void Lander_OnLanded(object sender, Lander.LandingEventArgs e)
    {
        if(e.landingType == Lander.LandingType.Success)
        {
            titleTextMesh.text = "SUCCESFULL LANDING!";
            nextButtonTextMesh.text = "CONTINUE";
            nextButtonClickAction = GameManager.Instance.GoToNextLevel;
        }
        else
        {
            titleTextMesh.text = "<Color=red>CRASHED!</Color>";
            nextButtonTextMesh.text = "RETRY";
            nextButtonClickAction = GameManager.Instance.RetryLevel;
        }

        statsTextMesh.text = Mathf.Round(e.landingSpeed * 2) + "\n" +
            Mathf.Round(e.dotVector * 100) + "\n" + 
            "x" + e.scoreMultiplier + "\n" + 
            (e.landingScore + GameManager.Instance.GetScore());

        Show();
    }

    private void Show()
    {
        gameObject.SetActive(true);
        nextButton.Select();
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
