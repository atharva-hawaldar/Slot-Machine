using TMPro;
using UnityEngine;

public class BetManager : MonoBehaviour
{
    public SlotMachine slotMachine;
    public TMP_Text betText;
    public TMP_Text balanceText;
    public BalancePopup popup;

    public int balance = 1000;
    public int step = 10;
    int bet;
    readonly int[] payout = { 25, 8, 12, 18 }; // 7, Cherry, Bell, BAR

    void Start() => UpdateUI();

    public void Increase()
    {
        if (slotMachine.IsSpinning) return;
        bet = Mathf.Min(bet + step, balance);
        UpdateUI();
    }

    public void Decrease()
    {
        if (slotMachine.IsSpinning) return;
        bet = Mathf.Max(bet - step, 0);
        UpdateUI();
    }

    public void Yes()
    {
        if (!slotMachine.IsSpinning && balance <= 0) { popup.Show(); return; }
        Debug.Log($"YES: bet={bet}, balance={balance}");
        if (slotMachine.IsSpinning || bet == 0 || bet > balance) return;
        balance -= bet;
        UpdateUI();
        slotMachine.SpinAll();
    }

    public void No()
    {
        if (slotMachine.IsSpinning) return;
        bet = 0;
        UpdateUI();
    }

    public void Win(int symbol)
    {
        balance += bet * payout[symbol];
        UpdateUI();
    }

    void UpdateUI()
    {
        betText.text = bet.ToString("00");
        balanceText.text = "BALANCE: " + balance;
    }
    
    public void AddBalance(int amount)
    {
        balance += amount;
        UpdateUI();
    }

    public void CheckBalance()
    {
        bet = Mathf.Min(bet, balance);
        UpdateUI();
        if (balance <= 0) popup.Show();
    }
}