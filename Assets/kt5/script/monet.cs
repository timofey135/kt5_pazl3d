using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Threading.Tasks;

public class Coin : MonoBehaviour
{
    [Header("UI Settings")]
    [SerializeField] private TextMeshProUGUI coinCounterText;   

    [Header("Animation")]
    [SerializeField] private Animator coinAnimator;   
    [SerializeField] private string animationName = "monet_activ"; 

    private static int totalCoins = 0;   // Общий счет монет
    [SerializeField] private int plus_mone;
    private CancellationTokenSource cancellationTokenSource;
    private bool isPlaying = true;

    async void Start()
    {

        cancellationTokenSource = new CancellationTokenSource();
        await PlayAnimationLoop(cancellationTokenSource.Token);

        UpdateCoinCounter();
    }

    async Task PlayAnimationLoop(CancellationToken cancellationToken)
    {
        while (isPlaying && !cancellationToken.IsCancellationRequested)
        {
            if (coinAnimator != null)
            {
                coinAnimator.Play(animationName);
                Debug.Log("Анимация монеты запущена");
            }


            if (coinAnimator != null)
            {
                AnimatorStateInfo stateInfo = coinAnimator.GetCurrentAnimatorStateInfo(0);
                float animationLength = stateInfo.length;

                await Task.Delay((int)(animationLength * 1000));
            }
            else
            {

                await Task.Delay(1000);
            }
        }
    }


    void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            CollectCoin();
        }
    }

    void CollectCoin()
    {

        totalCoins += plus_mone;


        UpdateCoinCounter();


        Debug.Log($"Монета собрана! Всего монет: {totalCoins}");


        Destroy(gameObject);
    }

    void UpdateCoinCounter()
    {
        if (coinCounterText != null)
        {
            coinCounterText.text = totalCoins.ToString();
        }
    }


    public static void ResetCoins()
    {
        totalCoins = 0;
        Debug.Log("Счет монет сброшен");
    }
}