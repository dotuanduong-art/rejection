using UnityEngine;

namespace Rejection
{
    /// Model + texture của dinh thự. Editor (MansionArtBuilder) tạo asset này; thiếu field nào thì phần đó giữ khối placeholder.
    public class MansionArt : ScriptableObject
    {
        [Header("Texture (ElevenLabs)")]
        public Texture2D wallpaper, floor, ceiling, door, painting, bookCover, bookPage;
        public AudioClip ambience, sting, swell, doorLocked, doorOpen, bang;
        public AudioClip lullaby, potFall, wallWhisper, earWhisper;
        public AudioClip appleBite, clothTear, paperRustle, pillGulp, fridgeOpen, clockTick, rain, lampPop, shopAmbience;
        public AudioClip[] steps;
        [Header("Ảnh (ElevenLabs)")]
        public Texture2D mirrorFace, memoryPatch1, familyPhoto, porchMemory, groupPhoto;
        [Header("Model CC0 + texture đi kèm")]
        public GameObject chair, couch, fridge, mattress, shelf, vase, desmond;
        public Texture2D chairTex, couchTex, fridgeTex, mattressTex, shelfTex, vaseTex, desmondTex;
        [Header("Kenney Furniture/Food Kit (CC0): furniture giữ màu material, food dùng foodTex")]
        public GameObject[] kenney;
        public Texture2D graveTex;
        public Texture2D foodTex;

        public GameObject Kenney(string n) => kenney == null ? null : System.Array.Find(kenney, k => k != null && k.name == n);
    }
}
