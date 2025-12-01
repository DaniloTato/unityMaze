using UnityEngine;
using TMPro;

public class CollectableManager : MonoBehaviour
{
    public static CollectableManager Instance;

    public int totalCollectables;
    public TextMeshProUGUI winText;  // Correct TMP type

    private int collected;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        totalCollectables = FindObjectsOfType<Collectable>().Length;
        winText.gameObject.SetActive(false);
    }

    public void CollectOne()
    {
        collected++;

        if (collected >= totalCollectables)
        {
            Win();
        }
    }

    void Win()
    {
        winText.gameObject.SetActive(true);
        winText.text = "You Win!";
    }
}