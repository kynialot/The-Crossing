using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    [SerializeField] Button OpenHud;
    [SerializeField] GameObject ControlPanel;
    [SerializeField] Button ClosedHud;

    private void Start()
    {
        OpenHud.onClick.AddListener(Open);
        ClosedHud.onClick.AddListener(Closed);

        ControlPanel.SetActive(false);
        OpenHud.gameObject.SetActive(true);
    }

    private void Open()
    {
        OpenHud.gameObject.SetActive(false);
        ControlPanel.SetActive(true);
    }

    private void Closed()
    {
        OpenHud.gameObject.SetActive(true);
        ControlPanel.SetActive(false);
    }
}
