using UnityEngine;

namespace Rejection
{
    /// Máu (HP) của Hans, không dùng chữ: bình thủy tinh đựng máu có vạch chia,
    /// mỗi vạch là 1 máu. Mất máu thì mực máu tụt xuống và bình loé đỏ.
    public class BloodJar : MonoBehaviour
    {
        const float Radius = 0.075f, Height = 0.16f, Base = 0.012f;
        static readonly Color Blood = new Color(0.42f, 0.02f, 0.03f);
        static readonly Color Flash = new Color(1f, 0.15f, 0.12f);

        Transform liquid;
        Transform[] ticks = new Transform[0];
        float level = 1, targetLevel = 1, flashUntil;
        int lastHp = -1;

        public static BloodJar Create(Transform parent, Vector3 localPos)
        {
            var go = new GameObject("BloodJar");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var j = go.AddComponent<BloodJar>();
            var glass = new Color(0.32f, 0.36f, 0.35f);
            var metal = new Color(0.4f, 0.38f, 0.34f);
            Placeholder.Shape(PrimitiveType.Cylinder, "Base", go.transform, new Vector3(0, Base / 2, 0), new Vector3(Radius * 2 + 0.01f, Base / 2, Radius * 2 + 0.01f), metal);
            // Thân kính hơi nhỏ hơn cột máu, nên phần đã cạn lộ màu kính tối.
            Placeholder.Shape(PrimitiveType.Cylinder, "Glass", go.transform, new Vector3(0, Base + Height / 2, 0), new Vector3(Radius * 2 - 0.004f, Height / 2, Radius * 2 - 0.004f), glass);
            Placeholder.Shape(PrimitiveType.Cylinder, "Lid", go.transform, new Vector3(0, Base + Height + 0.008f, 0), new Vector3(Radius * 2 + 0.008f, 0.008f, Radius * 2 + 0.008f), metal);
            j.liquid = Placeholder.Shape(PrimitiveType.Cylinder, "Blood", go.transform, Vector3.zero, Vector3.one, Blood).transform;
            j.Apply();
            return j;
        }

        /// Gọi mỗi khi bàn cập nhật. Số vạch theo máu tối đa.
        public void Set(int hp, int maxHp)
        {
            maxHp = Mathf.Max(1, maxHp);
            if (ticks.Length != maxHp - 1) BuildTicks(maxHp);
            targetLevel = Mathf.Clamp01((float)hp / maxHp);
            if (lastHp >= 0 && hp < lastHp) flashUntil = Time.time + 0.6f;
            if (lastHp < 0) level = targetLevel;
            lastHp = hp;
        }

        void BuildTicks(int maxHp)
        {
            foreach (var t in ticks) Destroy(t.gameObject);
            ticks = new Transform[maxHp - 1];
            // Vạch chia đen quấn quanh bình, nằm phía trước (hướng về Hans).
            for (int i = 1; i < maxHp; i++)
            {
                float y = Base + Height * i / maxHp;
                ticks[i - 1] = Placeholder.Shape(PrimitiveType.Cylinder, "Tick", transform, new Vector3(0, y, 0),
                    new Vector3(Radius * 2 + 0.003f, 0.0012f, Radius * 2 + 0.003f), new Color(0.05f, 0.03f, 0.03f)).transform;
            }
        }

        void Update()
        {
            level = Mathf.MoveTowards(level, targetLevel, Time.deltaTime * 0.5f);
            Apply();
        }

        void Apply()
        {
            float h = Mathf.Max(0.002f, Height * level);
            liquid.localScale = new Vector3(Radius * 2, h / 2, Radius * 2);
            liquid.localPosition = new Vector3(0, Base + h / 2, 0);
            float f = Time.time < flashUntil ? Mathf.PingPong(Time.time * 8, 1) : 0;
            Placeholder.SetColor(liquid.gameObject, Color.Lerp(Blood, Flash, f));
        }
    }
}
