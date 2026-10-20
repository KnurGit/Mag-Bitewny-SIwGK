using UnityEngine;
using TMPro;

public class FloatingDamageNumber : MonoBehaviour
{
    private TextMeshPro tmpText;
    private Camera mainCamera;
    private float lifetime = 0.8f;
    private float timer = 0f;
    private Vector3 moveVelocity;
    private Color startColor;

    public static void Spawn(Vector3 worldPos, float damage, bool isBonus)
    {
        GameObject go = new GameObject("DamageNumber");
        // Losowe lekkie przesuniêcie w bok, ¿eby liczby nie nachodzi³y idealnie na siebie
        Vector3 spawnPos = worldPos + new Vector3(Random.Range(-0.25f, 0.25f), 1.2f, Random.Range(-0.25f, 0.25f));
        go.transform.position = spawnPos;

        var damageNum = go.AddComponent<FloatingDamageNumber>();
        damageNum.Initialize(damage, isBonus);
    }

    private void Initialize(float damage, bool isBonus)
    {
        mainCamera = Camera.main;

        tmpText = gameObject.AddComponent<TextMeshPro>();
        tmpText.alignment = TextAlignmentOptions.Center;
        tmpText.sortingOrder = 100;

        // Zaokr¹glamy obra¿enia do ca³oœci (lub 1 miejsca po przecinku, jeœli wolisz)
        int roundedDmg = Mathf.RoundToInt(damage);

        if (isBonus)
        {
            // Bonus / Combo (np. Earth na Wet)
            tmpText.text = $"<b>-{roundedDmg}!</b>";
            tmpText.fontSize = 6.5f;
            startColor = new Color(1f, 0.8f, 0f, 1f); // Z³oty / Pomarañczowy
        }
        else
        {
            // Standardowe obra¿enia
            tmpText.text = $"-{roundedDmg}";
            tmpText.fontSize = 5f;
            startColor = Color.white;
        }

        tmpText.color = startColor;

        // Prêdkoœæ ruchu w górê z lekkim rozrzutem
        moveVelocity = new Vector3(Random.Range(-0.4f, 0.4f), 2.2f, 0f);
    }

    private void LateUpdate()
    {
        // Billboard - zawsze twarz¹ do kamery
        if (mainCamera != null)
        {
            transform.forward = mainCamera.transform.forward;
        }

        // Ruch w górê
        transform.position += moveVelocity * Time.deltaTime;
        moveVelocity.y -= 1.2f * Time.deltaTime; // lekkie spowolnienie unoszenia

        timer += Time.deltaTime;
        float progress = timer / lifetime;

        // P³ynne zanikanie (fade out alfy)
        if (tmpText != null)
        {
            Color c = startColor;
            c.a = Mathf.Lerp(1f, 0f, progress * progress);
            tmpText.color = c;
        }

        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}