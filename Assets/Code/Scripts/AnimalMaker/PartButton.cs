using TMPro;
using UnityEngine;

public class PartButton : TextButton
{
    [SerializeField] private GameObject highlight;
    [SerializeField] private TextMeshProUGUI amountText;

    public void SetAmount(int amount)
    {
        amountText.text = amount.ToString();
    }

    public void SetAsSelected()
    {
        highlight.gameObject.SetActive(true);
    }

    public void RemoveSelection()
    {
        highlight.gameObject.SetActive(false);
    }
}
