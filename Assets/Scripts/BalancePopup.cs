using TMPro;
using UnityEngine;

public class BalancePopup : MonoBehaviour
{
    public BetManager betManager;
    public GameObject panel;          // the whole pop-up
    public TMP_InputField amountInput;
    public TMP_Text balanceText;      // the pop-up's BALANCE text
    public int step = 100;

    public void Show()
    {
        amountInput.text = "";
        balanceText.text = "BALANCE: " + betManager.balance;
        panel.SetActive(true);
    }

    int Amount() => int.TryParse(amountInput.text, out int a) ? a : 0;

    public void Increase() => amountInput.text = (Amount() + step).ToString();
    public void Decrease() => amountInput.text = Mathf.Max(Amount() - step, 0).ToString();

    public void Yes()
    {
        if (Amount() <= 0) return;
        betManager.AddBalance(Amount());
        panel.SetActive(false);
    }

    public void No() => panel.SetActive(false);
}