using UnityEngine;
using UnityEngine.UI;

namespace ScrollOfDoom
{
    /// Small looping animations used by the meme formats (CSS keyframes in the web version).
    public class LoopAnim : MonoBehaviour
    {
        public enum Mode { Wiggle, Pan, Pulse, Ticker, Peek, Bob }
        public Mode mode;
        public float period = 1f;
        float t;
        RectTransform rt;
        Graphic g;
        Vector2 basePos;

        void Start()
        {
            rt = (RectTransform)transform;
            g = GetComponent<Graphic>();
            basePos = rt.anchoredPosition;
            t = Random.value * period;
        }

        void Update()
        {
            t += Time.unscaledDeltaTime;
            // ping-pong 0..1 with ease-in-out, like `animation: ... infinite alternate ease-in-out`
            float k = Mathf.PingPong(t / period, 1f);
            float e = k * k * (3 - 2 * k);
            switch (mode)
            {
                case Mode.Wiggle:
                    transform.localScale = Vector3.one * Mathf.Lerp(1.04f, 1.12f, e);
                    transform.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(1.2f, -1.2f, e));
                    break;
                case Mode.Pan:
                    transform.localScale = Vector3.one * Mathf.Lerp(1.05f, 1.18f, e);
                    rt.anchoredPosition = basePos + new Vector2(Mathf.Lerp(-0.02f, 0.02f, e) * rt.rect.width, 0);
                    break;
                case Mode.Pulse:
                    if (g) { var c = g.color; c.a = 0.55f + 0.45f * Mathf.Abs(Mathf.Cos(t / period * Mathf.PI)); g.color = c; }
                    break;
                case Mode.Ticker:
                {
                    var parent = (RectTransform)rt.parent;
                    float w = parent.rect.width, tw = rt.rect.width;
                    float x = w - (t % period) / period * (w + tw);
                    rt.anchoredPosition = new Vector2(x, basePos.y);
                    break;
                }
                case Mode.Peek:
                    rt.anchoredPosition = basePos + new Vector2(Mathf.Lerp(30, 0, e), 0);
                    break;
                case Mode.Bob:
                    rt.anchoredPosition = basePos + new Vector2(0, Mathf.Sin(t / period * Mathf.PI * 2) * 3);
                    break;
            }
        }
    }
}
