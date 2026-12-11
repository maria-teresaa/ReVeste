using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class nivel_roupeiro : MonoBehaviour
{
    public int level;
    public int currentExp;
    public int expToLevel = 10;
    public float expGrowthMultiplier =1.2f;
    public Slider nvlSlider;
    public TMP_Text currentLevelText;

    private void Start()
    {
        UpdateUI();
    }
    
    public void GainExperience(int amount)
    {
        currentExp += amount;
        if(currentExp>= expToLevel)
        {
            LevelUp();
        }

        UpdateUI();
    }

    public void LevelUp()
    {
        level++;
        currentExp -= expToLevel;
        expToLevel = Mathf.RoundToInt(expToLevel * expGrowthMultiplier);
    }

    public void UpdateUI()
    {
        nvlSlider.maxValue=expToLevel;
        nvlSlider.value = currentExp;
        currentLevelText.text="Nivel: " + level;
    }
}
