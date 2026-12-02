using UnityEngine;

// Short flash of the sprite when it gets hit: white for enemies, reddish for Aru.
// Needs the HitFlash material (Shader Graph): _FlashAmount 0 = normal sprite, 1 = only the flash color.
// MaterialPropertyBlock changes the values for this one sprite only: no new material on every hit.
public class HitFlash : MonoBehaviour
{
    [SerializeField] Color flashColor = Color.white;
    [SerializeField] float flashTime = 0.1f;   // seconds, scaled time: the flash waits during pause

    SpriteRenderer sr;
    MaterialPropertyBlock block;
    float timer;                               // > 0 - the flash is on

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();
    }

    public void Flash()
    {
        if (!SaveSystem.Current.effectsOn) return;   // "Effects" toggle is off
        timer = flashTime;
        SetFlash(1f);
    }

    void Update()
    {
        if (timer <= 0f) return;
        timer -= Time.deltaTime;
        if (timer <= 0f) SetFlash(0f);         // time is up: normal sprite again
    }

    void SetFlash(float amount)
    {
        sr.GetPropertyBlock(block);            // keep what SpriteRenderer already put there (the sprite texture)
        block.SetFloat("_FlashAmount", amount);
        block.SetColor("_FlashColor", flashColor);
        sr.SetPropertyBlock(block);
    }
}
