// Propósito: Lógica de daño por hambre prolongada (14 días).
using UnityEngine;

public class Survival
{
    private const float STARVATION_LIMIT = 16800f; // 14 días
    private bool hasAchievement = false;
    public AchievementsMod achSystem = new AchievementsMod();

    public void Update(ref float timer, int slot)
    {
        if (slot == -1) return;
        PlayerConditionModule cond = PlayerConditionModule.Get();
        if (cond == null) return;

        bool starving = cond.m_NutritionProteins <= 0f && cond.m_NutritionFat <= 0f && cond.m_NutritionCarbo <= 0f;

        if (starving)
        {
            timer += Time.deltaTime;
            if (timer >= STARVATION_LIMIT) cond.m_HP -= 0.1f * Time.deltaTime;

            if (!hasAchievement && timer >= 48000f)
            {
                if (AchievementsMod.Instance != null)
                    AchievementsMod.Instance.Unlock("STARVE");
                hasAchievement = true;
            }
        }
        else { timer = 0f; }

    }



}
