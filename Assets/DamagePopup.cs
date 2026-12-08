using UnityEngine;
using UnityEngine.UI;

public class DamagePopup : MonoBehaviour
{
    public Text damageText;
    public float moveSpeed = 1.5f;
    public float lifeTime = 0.7f;

    private float timer;
    private Color textColor;

    public void Setup(float damageAmount, bool isCrit)
    {
        if (damageText == null) damageText = GetComponentInChildren<Text>();

        damageText.text = Mathf.RoundToInt(damageAmount).ToString();

        if (isCrit)
        {
            damageText.color = new Color(1f, 0.85f, 0.1f, 1f);
            damageText.fontSize = 36;
            damageText.text += "!";
        }
        else
        {
            damageText.color = Color.white;
            damageText.fontSize = 24;
        }

        textColor = damageText.color;
        timer = lifeTime;
    }

    private void Update()
    {
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        if (damageText != null)
        {
            textColor.a = timer / lifeTime;
            damageText.color = textColor;
        }
    }
}